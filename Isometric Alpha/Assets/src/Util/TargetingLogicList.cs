using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

//targets are passed in rather than read from action.selector, so damage previews can supply clones
public delegate Catalog<IActionUnit> TargetingLogic(CombatAction action, List<Stats> targets);

public static class TargetingLogicList
{
    public readonly static TargetingLogic modifyHealth = (action, targets) =>
    {
        action.actionCatalog.Add(targets.Select(t => new ChangeHealth(t,
                                                        CombatActionUtil.calculateDamage(action, t, out bool criticalDamage),
                                                        criticalDamage,
                                                        action.healsTarget)).Cast<IActionUnit>().ToList());
        return action.actionCatalog;
    };

    public readonly static TargetingLogic damageFromPushback = (action, targets) =>
    {

        action.actionCatalog.Add(action.actionCatalog.get<MoveCombatant>().Select(m => new ChangeHealth(
                                                                                                                m.target,
                                                                                                                (int) (CombatActionUtil.calculateDamage(action, m.target, out bool criticalDamage) * (1.0f + (m.rowDifference * Constants.thirtyPercentPerSquareMoved))),
                                                                                                                criticalDamage,
                                                                                                                action.healsTarget)).Cast<IActionUnit>().ToList());

        return action.actionCatalog;
    };

    public readonly static TargetingLogic applyTraitToAllDamaged = (action, targets) =>
    {
        action.actionCatalog.Add(action.actionCatalog.get<ChangeHealth>().Select(m => new ApplyTrait( m.target,
                                                                                                            action.appliedTrait)).Cast<IActionUnit>().ToList());

        return action.actionCatalog;
    };

    #region Building Blocks

    //heals never crit, and heal whether or not the action itself is flagged as healing
    public readonly static TargetingLogic healTargets = (action, targets) =>
    {
        foreach(Stats target in targets)
        {
            action.actionCatalog.Add(new ChangeHealth(target,
                                                     CombatActionUtil.calculateDamage(action, target, out bool criticalDamage),
                                                     criticalDamage,
                                                     healing: true));
        }

        return action.actionCatalog;
    };

    //runs whenTrue or whenFalse depending on the condition, which is how one action switches between modes,
    //such as a charge-up that buffs until it's charged and then attacks
    public static TargetingLogic branch(TargetingCondition condition, List<TargetingLogic> whenTrue, List<TargetingLogic> whenFalse)
    {
        return (action, targets) =>
        {
            List<TargetingLogic> logics = condition(action, targets) ? whenTrue : whenFalse;

            foreach(TargetingLogic logic in logics ?? new List<TargetingLogic>())
            {
                logic(action, targets);
            }

            return action.actionCatalog;
        };
    }

    public static TargetingCondition actorHasTrait(Trait trait)
    {
        return (action, targets) => action.actorStats != null && action.actorStats.hasTrait(trait);
    }

    //the actor is the only one left alive on its side of the grid
    public readonly static TargetingCondition actorIsLastOnSide = (action, targets) =>
    {
        Stats actor = action.actorStats;

        if(actor == null)
        {
            return false;
        }

        //shouldTargetEnemy is true for an actor on the allied side
        List<Stats> side = actor.shouldTargetEnemy ? CombatGrid.getAllAliveAllyCombatants() : CombatGrid.getAllAliveEnemyCombatants();

        return side.Count <= 1;
    };

    public readonly static TargetingCondition isOddTurn = (action, targets) => CombatStateManager.turnNumber % 2 == 1;

    public readonly static TargetingCondition anyLivingTarget = (action, targets) => targets.Any(t => t != null && t.isAlive);

    //unlike applyTraitToAllDamaged, these take the trait to apply rather than using the action's
    public static TargetingLogic applyTraitToTargets(Trait trait)
    {
        return (action, targets) =>
        {
            foreach(Stats target in targets.Where(t => t != null))
            {
                action.actionCatalog.Add(new ApplyTrait(target, withApplier(trait, action.actorStats)));
            }

            return action.actionCatalog;
        };
    }

    public static TargetingLogic applyTraitToActor(Trait trait)
    {
        return (action, targets) =>
        {
            if(action.actorStats != null)
            {
                action.actionCatalog.Add(new ApplyTrait(action.actorStats, withApplier(trait, action.actorStats)));
            }

            return action.actionCatalog;
        };
    }

    public static TargetingLogic removeTraitFromActor(Trait trait)
    {
        return (action, targets) =>
        {
            if(action.actorStats != null)
            {
                action.actionCatalog.Add(new RemoveTraits(action.actorStats, trait));
            }

            return action.actionCatalog;
        };
    }

    #endregion

    #region Trait Removal

    //removeAll takes every trait of the type, otherwise up to count of them from each target
    public static TargetingLogic purge(TraitType traitType, int count = RemoveTraits.removeAll)
    {
        return (action, targets) =>
        {
            foreach(Stats target in targets.Where(t => t != null))
            {
                action.actionCatalog.Add(new RemoveTraits(target, traitType, count));
            }

            return action.actionCatalog;
        };
    }

    //a target holding a Charge trait is always crit and gets the countered trait; any other target is never crit and gets nothing.
    //Whether it had a Charge trait is read before the purge runs, so purging Charge traits doesn't hide them
    public static TargetingLogic interrupt(TraitType purgeType, Trait countered, int count = RemoveTraits.removeAll)
    {
        return (action, targets) =>
        {
            foreach(Stats target in targets.Where(t => t != null))
            {
                bool hadCharge = target.hasTraitOfType(TraitType.Charge);

                if(purgeType != TraitType.NoType)
                {
                    action.actionCatalog.Add(new RemoveTraits(target, purgeType, count));
                }

                action.actionCatalog.Add(new ChangeHealth(target,
                                                     CombatActionUtil.calculateDamage(action, target, out bool criticalDamage),
                                                     criticalDamage,
                                                     healing: false));

                if(hadCharge && countered != null)
                {
                    action.actionCatalog.Add(new ApplyTrait(target, withApplier(countered, action.actorStats)));
                }
            }

            return action.actionCatalog;
        };
    }

    #endregion

    #region Damage Variants

    //the actor takes a share of the action's own damage formula, with no armour, crit or bonuses.
    //List it before the logic that hits the targets, so the actor is hurt first
    public static TargetingLogic backlash(double multiplier)
    {
        return (action, targets) =>
        {
            Stats actor = action.actorStats;

            if(actor != null)
            {
                int backlashDamage = (int) (DamageCalculator.calculateFormula(action.getDamageFormula(), actor) * multiplier);

                action.actionCatalog.Add(new ChangeHealth(actor,
                                                        CombatActionUtil.calculateDamage(action, actor, out bool criticalDamage),
                                                        criticalDamage,
                                                        healing: false));
            }

            return action.actionCatalog;
        };
    }

    //the actor hits itself instead, multiplied, for when the action has nothing to hit
    public static TargetingLogic punishMiss(int multiplier)
    {
        return (action, targets) =>
        {
            Stats actor = action.actorStats;

            if(actor != null)
            {
                int selfDamage = CombatActionUtil.calculateDamage(action, actor, out bool criticalDamage);

                if(selfDamage > 0)
                {                
                    action.actionCatalog.Add(new ChangeHealth(actor,
                                                                selfDamage,
                                                                criticalDamage,
                                                                healing: false));
                }
            }

            return action.actionCatalog;
        };
    }

    //each trait on the target that isn't mandatory (targeting, minion/master and the like) adds a percentage of the damage.
    //With no percentage, the damage is multiplied by the number of traits instead
    public static TargetingLogic traitScaledDamage(double extraPercentagePerTrait)
    {
        return (action, targets) =>
        {
            foreach(Stats target in targets.Where(t => t != null))
            {
                int damage = CombatActionUtil.calculateDamage(action, target, out bool criticalDamage);

                if(damage < 0)
                {
                    continue;
                }

                int eligibleTraits = target.traitContainer.Cast<Trait>().Count(t => t != null && !t.isMandatoryTrait());

                if(extraPercentagePerTrait > 0.0)
                {
                    damage = (int) (damage * (1.0 + extraPercentagePerTrait * eligibleTraits));
                } else
                {
                    damage *= eligibleTraits;
                }

                action.actionCatalog.Add(new ChangeHealth(target,
                                                            damage,
                                                            criticalDamage,
                                                            healing: false));
            }

            return action.actionCatalog;
        };
    }

    //uses overridingFormula in place of the action's own formula while any living combatant stands right next to the actor.
    //Only the action's own formula is swapped; stat boosts and bonus damage still apply
    public static TargetingLogic squadDamage(string overridingFormula)
    {
        return (action, targets) =>
        {
            Stats actor = action.actorStats;
            // int baseAdjustment = 0;

            // if(actor != null && hasOrthogonalNeighbour(actor))
            // {
            //     baseAdjustment = DamageCalculator.calculateFormula(overridingFormula, actor) -
            //                      DamageCalculator.calculateFormula(action.getDamageFormula(), actor);
            // }

            targets = targets.Where(t => t != null).ToList();

            foreach(Stats target in targets)
            {
                action.actionCatalog.Add(new ChangeHealth(target,
                                                            CombatActionUtil.calculateDamage(action, target, out bool criticalDamage),
                                                            criticalDamage,
                                                            healing: false));
            }

            return action.actionCatalog;
        };
    }

    #endregion

    #region Healing and Revival

    //brings each dead ally back, then heals it. The actor and anything that can't be brought back are skipped
    public readonly static TargetingLogic revive = (action, targets) =>
    {
        Stats actor = action.actorStats;

        foreach(Stats target in targets)
        {
            if(target == null || !target.isDead || target.notResurrectable || target.Equals(actor))
            {
                continue;
            }

            action.actionCatalog.Add(new ReviveCombatant(target));

                action.actionCatalog.Add(new ChangeHealth(target,
                                                            CombatActionUtil.calculateDamage(action, target, out bool criticalDamage),
                                                            criticalDamage,
                                                            healing: true));
        }

        return action.actionCatalog;
    };

    //gives each target a copy of the actor's current Stance. Does nothing if the actor has none
    public readonly static TargetingLogic applyActorStance = (action, targets) =>
    {
        Trait stance = action.actorStats?.getTraitOfType(TraitType.Stance);

        if(stance == null)
        {
            return action.actionCatalog;
        }

        foreach(Stats target in targets.Where(t => t != null))
        {
            action.actionCatalog.Add(new ApplyTrait(target, withApplier(stance, action.actorStats)));
        }

        return action.actionCatalog;
    };

    #endregion

    #region Actor Effects

    public readonly static TargetingLogic killActor = (action, targets) =>
    {
        if(action.actorStats != null)
        {
            action.actionCatalog.Add(new KillCombatant(action.actorStats));
        }

        return action.actionCatalog;
    };

    //puts a link on the actor that ties it to every target
    public static TargetingLogic establishLink(LinkTrait linkTrait)
    {
        return (action, targets) =>
        {
            if(action.actorStats == null || linkTrait == null)
            {
                return action.actionCatalog;
            }

            LinkTrait link = (LinkTrait) withApplier(linkTrait, action.actorStats);
            link.setLinkedTargets(targets.Where(t => t != null).ToList());

            action.actionCatalog.Add(new ApplyTrait(action.actorStats, link));

            return action.actionCatalog;
        };
    }

    #endregion

    #region Movement

    //the actor trades places with the first single-tile target, both take the action's trait, and the actor is healed
    public readonly static TargetingLogic swapWithTarget = (action, targets) =>
    {
        Stats actor = action.actorStats;

        if(actor == null || actor.isMultiTile)
        {
            return action.actionCatalog;
        }

        Stats target = targets.FirstOrDefault(t => t != null && !t.isMultiTile && !t.Equals(actor));

        if(target == null)
        {
            return action.actionCatalog;
        }

        action.actionCatalog.Add(new SwapCombatants(actor, target));

        Trait trait = action.appliedTrait;

        if(trait != null)
        {
            action.actionCatalog.Add(new ApplyTrait(actor, trait));
            action.actionCatalog.Add(new ApplyTrait(target, trait));
        }

        action.actionCatalog.Add(new ChangeHealth(target,
                                                    CombatActionUtil.calculateDamage(action, target, out bool criticalDamage),
                                                    criticalDamage,
                                                    healing: false));

        return action.actionCatalog;
    };

    #endregion

    #region Multiple Areas

    //hits everything under the action's second selector, the same way modifyHealth hits the first.
    //A combatant under both selectors is hit twice
    public readonly static TargetingLogic strikeTertiaryArea = (action, targets) =>
    {
        Selector tertiarySelector = action.getTertiarySelector();

        if(tertiarySelector == null)
        {
            return action.actionCatalog;
        }

        foreach(Stats target in tertiarySelector.getAllTargets().Select(c => c.stats))
        {
            action.actionCatalog.Add(new ChangeHealth(target,
                                                        CombatActionUtil.calculateDamage(action, target, out bool criticalDamage),
                                                        criticalDamage,
                                                        healing: false));
        }

        return action.actionCatalog;
    };

    #endregion

    #region Spawning

    public readonly static TargetingLogic evolveTargets = (action, targets) =>
    {
        foreach(Stats target in targets.Where(t => t != null))
        {
            action.actionCatalog.Add(new EvolveCombatant(target));
        }

        return action.actionCatalog;
    };

    //summoned and minion targets are killed outright, and each one that isn't large is replaced by a Branded Conscript
    //in a random empty enemy cell. The conscript only appears if the hostage actually died
    public readonly static TargetingLogic takeHostage = (action, targets) =>
    {
        foreach(Stats target in targets.Where(t => t != null && t.isAlive && (t.isSummon || t.isMinion)))
        {
            action.actionCatalog.Add(new ChangeHealth(target, 
                                                        target.currentHealth * 3,
                                                        crit: true,
                                                        healing: false));

            //a spawn never runs in a preview, so there's no point picking a cell for one
            if(target.isLarge || action.inPreviewMode)
            {
                continue;
            }

            GridCoords[] emptyCells = CombatGrid.getAllEmptySpacesInEnemyZone();
            Stats conscript = EnemyStatsList.getEnemyStats(MonsterNameList.brandedConscript)?.clone();

            if(emptyCells.Length == 0 || conscript == null)
            {
                continue;
            }

            GridCoords cell = emptyCells[UnityEngine.Random.Range(0, emptyCells.Length)];

            action.actionCatalog.Add(new SpawnCombatant(conscript, new List<GridCoords>() { cell }, onlyIfDead: target));
        }

        return action.actionCatalog;
    };

    //picks one of the combos at random and spawns its members into the selector's cells in order.
    //An occupied cell skips the member that would have gone there. With clearCasterCorpse, the dead caster is taken off the
    //grid first, so its own cells count as free
    public static TargetingLogic summon(string[][] combos, bool clearCasterCorpse = false)
    {
        return (action, targets) =>
        {
            if(combos == null || combos.Length == 0 || action.selector == null || action.inPreviewMode)
            {
                return action.actionCatalog;
            }

            Stats actor = action.actorStats;
            string[] combo = combos[UnityEngine.Random.Range(0, combos.Length)];

            if(clearCasterCorpse && actor != null)
            {
                action.actionCatalog.Add(new ClearFromGrid(actor));
            }

            int comboIndex = 0;

            foreach(GridCoords cell in action.selector.getAllSelectorCoords())
            {
                if(comboIndex >= combo.Length)
                {
                    break;
                }

                bool occupied = CombatGrid.tryGetCombatantAt(cell, out Combatant occupant) &&
                                !(clearCasterCorpse && ReferenceEquals(occupant.stats, actor));

                string creatureKey = combo[comboIndex];
                comboIndex++;

                if(occupied)
                {
                    continue;
                }

                Stats creature = EnemyStatsList.getEnemyStats(creatureKey)?.clone();

                if(creature != null)
                {
                    action.actionCatalog.Add(new SpawnCombatant(creature, new List<GridCoords>() { cell }));
                }
            }

            return action.actionCatalog;
        };
    }

    public static TargetingLogic createGroundEffect(GroundEffect template)
    {
        return (action, targets) =>
        {
            if(template == null || action.selector == null || action.inPreviewMode)
            {
                return action.actionCatalog;
            }

            foreach(GridCoords cell in action.selector.getAllSelectorCoords())
            {
                action.actionCatalog.Add(new CreateGroundEffect(action.actorStats, template, cell));
            }

            return action.actionCatalog;
        };
    }

    #endregion

    #region Repetition

    //the action resolves totalResolutions times in a row, counting this one.
    //Must sit directly in the action's targetingLogics, not inside a branch, since each repeat finds and replaces itself there
    public static TargetingLogic repeat(int totalResolutions)
    {
        return repeatRemaining(totalResolutions - 1);
    }

    //the action resolves once for each non-summoned ally, counting this one
    public readonly static TargetingLogic repeatPerCompanion = (action, targets) =>
    {
        requeue(action, repeatPerCompanion, CombatGrid.getAllNonsummonedAllyCombatants().Count - 1);

        return action.actionCatalog;
    };

    private static TargetingLogic repeatRemaining(int remaining)
    {
        //a variable rather than a local function: each conversion of a local function makes a new delegate,
        //and requeue has to find this exact instance in the clone's list
        TargetingLogic logic = null;

        logic = (action, targets) =>
        {
            requeue(action, logic, remaining);

            return action.actionCatalog;
        };

        return logic;
    }

    //queues a clone of the action to resolve next, carrying one fewer repeat in place of self.
    //Keeping the count in the clone's logic means CombatAction needs no counter of its own
    private static void requeue(CombatAction action, TargetingLogic self, int remaining)
    {
        if(remaining <= 0 || action.inPreviewMode)
        {
            return;
        }

        CombatAction next = action.clone();
        int index = next.targetingLogics.IndexOf(self);

        if(index < 0)
        {
            return;
        }

        next.targetingLogics[index] = repeatRemaining(remaining - 1);

        action.actionCatalog.Add(new RequeueAction(action.actorStats, next));
    }

    #endregion

    #region Volley

    //every volley summon on the actor's side that isn't stunned fires at a random cell under the selector.
    //Whatever living combatant stands there takes the action's damage and every distinct trait the volleyers' own actions apply
    public readonly static TargetingLogic volley = (action, targets) =>
    {
        Stats actor = action.actorStats;

        if(actor == null || action.selector == null || action.inPreviewMode)
        {
            return action.actionCatalog;
        }

        //shouldTargetEnemy is true for an actor on the allied side
        List<Stats> summons = actor.shouldTargetEnemy ? CombatGrid.getAllAliveSummonedAllies() : CombatGrid.getAllAliveSummonedEnemies();
        List<Stats> volleyers = summons.Where(s => s.isPartOfVolley && !s.isStunned).ToList();

        List<Trait> volleyTraits = volleyers.OfType<EnemyStats>()
                                            .Select(v => v.combatAction?.appliedTrait)
                                            .Where(t => t != null)
                                            .GroupBy(t => t.uniqueName)
                                            .Select(group => group.First())
                                            .ToList();

        GridCoords[] cells = action.selector.getAllSelectorCoords();

        if(cells.Length == 0)
        {
            return action.actionCatalog;
        }

        foreach(Stats volleyer in volleyers)
        {
            GridCoords cell = cells[UnityEngine.Random.Range(0, cells.Length)];

            if(!CombatGrid.tryGetCombatantAt(cell, out Combatant occupant) || occupant.isPlaceholder || occupant.stats.isDead)
            {
                continue;
            }

            Stats target = occupant.stats;

            action.actionCatalog.Add(new ChangeHealth(target, 
                                                        CombatActionUtil.calculateDamage(action, target, out bool criticalDamage),
                                                        crit: true,
                                                        healing: false));

            foreach(Trait trait in volleyTraits)
            {
                action.actionCatalog.Add(new ApplyTrait(target, trait));
            }
        }

        return action.actionCatalog;
    };

    #endregion

    #region Helpers

    //a copy of the trait credited to the actor, the same as CombatAction.appliedTrait does for the action's own trait
    private static Trait withApplier(Trait trait, Stats actor)
    {
        Trait clone = trait.clone();
        clone.traitApplier = actor;

        return clone;
    }

    //a living combatant directly above, below, left or right of any of the actor's cells, on the actor's own side of the grid
    private static bool hasOrthogonalNeighbour(Stats actor)
    {
        GridCoords[] orthogonal = { GridCoords.incrementNorth, GridCoords.incrementEast, GridCoords.incrementSouth, GridCoords.incrementWest };

        foreach(GridCoords cell in actor.positions)
        {
            bool actorOnAlliedSide = CombatGrid.positionIsOnAlliedSide(cell);

            foreach(GridCoords step in orthogonal)
            {
                GridCoords neighbour = GridCoords.sum(cell, step);

                if(CombatGrid.tryGetCombatantAt(neighbour, out Combatant occupant) &&
                    !occupant.isPlaceholder &&
                    !ReferenceEquals(occupant.stats, actor) &&
                    occupant.stats.isAlive &&
                    CombatGrid.positionIsOnAlliedSide(neighbour) == actorOnAlliedSide)
                {
                    return true;
                }
            }
        }

        return false;
    }

    #endregion
}

//decides which branch a TargetingLogicList.branch runs
public delegate bool TargetingCondition(CombatAction action, List<Stats> targets);


public static class TargetingUtil
{
    public static List<IActionUnit> push(Stats stats)
    {
        bool alliedSide = CombatGrid.positionIsOnAlliedSide(stats.positions[0]);
        int direction = alliedSide ? 1 : -1;
        int backRow = alliedSide ? CombatGrid.allyRowLowerBounds : CombatGrid.enemyRowUpperBounds;

        bool notPastBackRow(int row) => alliedSide ? row <= backRow : row >= backRow;

        int freeRowsBehind(GridCoords cell)
        {
            int freeRows = 0;

            for(int row = cell.row + direction; notPastBackRow(row); row += direction)
            {
                if(CombatGrid.tryGetCombatantAt(row, cell.col, out Combatant occupant) && !occupant.stats.Equals(stats))
                {
                    break;
                }

                freeRows++;
            }

            return freeRows;
        }

        //a side is four rows deep, so nothing can be pushed further than three
        int maxDistance = CombatGrid.allyRowLowerBounds - CombatGrid.allyRowUpperBounds;
        int distance = Math.Min(maxDistance, stats.positions.Min(freeRowsBehind));

        List<GridCoords> newPositions = stats.positions.Select(p => new GridCoords(p.row + direction * distance, p.col)).ToList();

        List<IActionUnit> collisionTargets = new List<IActionUnit>() { new MoveCombatant(stats, newPositions) };

        //the face farthest from the dividing line is the shape's row closest to the back row
        int farthestRow = alliedSide ? newPositions.Max(p => p.row) : newPositions.Min(p => p.row);

        //combatants touching that face stay where they are, but are still added so they take collision damage.
        //Placeholders aren't combatants, so there's nothing to collide with
        foreach(GridCoords cell in newPositions.Where(p => p.row == farthestRow))
        {
            if(CombatGrid.tryGetCombatantAt(cell.row + direction, cell.col, out Combatant occupant) &&
               !occupant.isPlaceholder &&
               !occupant.stats.Equals(stats) &&
               !collisionTargets.Any(m => m.target.Equals(occupant.stats)))
            {
                collisionTargets.Add(new MoveCombatant(occupant.stats, occupant.stats.positions));
            }
        }

        return collisionTargets;
    }
}

public class Catalog<T>
{
    private Dictionary<Type, List<T>> catalog = new Dictionary<Type, List<T>>();

    public Catalog()
    {
    }

    //starts filled with the given items, which also copies another catalog when given its Values
    public Catalog(IEnumerable<T> items)
    {
        Add(items.ToList());
    }

    //every item, a type's items together, in the order each type was first added
    public IEnumerable<T> Values => catalog.Values.SelectMany(list => list);

    public void Add(T t)
    {
        Add(new List<T>(){t});
    }

    public void Add(IEnumerable<T> list)
    {
        foreach(T t in list)
        {
            Type type = t.GetType();

            if(!catalog.ContainsKey(type))
            {
                catalog[type] = new List<T>();
            }

            catalog[type].Add(t);
        }
    }


    //swaps in new lists rather than emptying the old ones, so a list already handed out keeps what it held
    public void clear()
    {
        foreach(Type type in catalog.Keys.ToList())
        {
            catalog[type] = new List<T>();
        }
    }

    public List<T> GetValuesInOrder(Type[] typeOrder)
    {
        List<T> values = new List<T>();

        foreach(Type type in typeOrder)
        {
            if(catalog.TryGetValue(type, out List<T> list))
            {
                values.AddRange(list);
            }
        }

        return values;
    }

//action.actionCatalog[typeof(ChangeHealth)].Cast<ChangeHealth>()

    //a copy, so adding to or removing from it doesn't change the catalog
    public List<TKey> get<TKey>() where TKey : T
    {
        return this[typeof(TKey)].Cast<TKey>().ToList();
    }

    private List<T> this[Type type]
    {
        get
        {
            if(!catalog.ContainsKey(type))
            {
                catalog[type] = new List<T>();
            }

            return catalog[type];
        }
    }
}