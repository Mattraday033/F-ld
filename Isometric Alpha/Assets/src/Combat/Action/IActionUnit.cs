using System;
using System.Collections.Generic;
using System.Linq;

public interface IActionUnit
{

    //a unit type missing from this list is never performed.
    //Revive comes before ChangeHealth so heals land on a living target, removals come before ApplyTrait so a purge
    //never strips a trait the same action applies, kills and clears come before spawns so the cells are free,
    //and requeues come last so a repeat only happens once everything else has worked
    public readonly static Type[] executionOrder =  {
                                                        typeof(MoveCombatant),
                                                        typeof(SwapCombatants),
                                                        typeof(ReviveCombatant),
                                                        typeof(RemoveTraits),
                                                        typeof(ChangeHealth),
                                                        typeof(KillCombatant),
                                                        typeof(EvolveCombatant),
                                                        typeof(ClearFromGrid),
                                                        typeof(SpawnCombatant),
                                                        typeof(CreateGroundEffect),
                                                        typeof(ApplyTrait),
                                                        typeof(RequeueAction)
                                                    };

    //Stats rather than Combatant, so units also work on preview clones, which have no Combatant
    public Stats target
    {
        get;
    }

    public List<IAnimationUnit> perform();

    public void repeal();
}

public static class ActionUnitUtil
{
    //puts a see-through copy of the target on the grid where the move will take it, recording the action that wants it.
    //A move that leaves the target where it is gets none, since the copy would sit on top of the target
    public static void generatePlaceholder(this MoveCombatant move, CombatAction action)
    {
        if(move.newPositions[0].Equals(move.originalPositions[0]))
        {
            return;
        }

        //another queued action already shows this target going here, so this action shares that placeholder
        Combatant existing = move.findPlaceholder();

        if(existing != null)
        {
            existing.placeholderActions.Add(action);
            return;
        }

        //only empty cells, so a placeholder never takes a real combatant's place on the grid
        List<GridCoords> emptyCells = move.newPositions.Where(cell => !CombatGrid.combatantExistsAtCoords(cell)).ToList();

        //with no cell to stand on, the placeholder couldn't be found on the grid to be removed again, so it isn't made at all
        if(emptyCells.Count == 0)
        {
            return;
        }

        Stats placeholder = move.queuedTarget.clone();

        placeholder.positions = move.newPositions.Select(p => p.clone()).ToList();
        placeholder.addTrait(TraitList.repositioningInvulnerability);
        placeholder.addTrait(TraitList.untargetable);

        //linked before its GameObject spawns, so anything that sets up during the spawn already sees it as a placeholder.
        //Hovers, selectors, previews and action units find the original through this link
        RepositionChainLookup.link(move.queuedTarget, placeholder);

        RepositionPlaceholderGenerator.generatePlaceholderObject(placeholder, placeholder.positions[0]);

        foreach(GridCoords cell in emptyCells)
        {
            CombatGrid.setCombatantAtCoords(cell, placeholder);
        }

        placeholder.getCombatant().placeholderActions.Add(action);
    }

    //for an unqueued action: it stops depending on the placeholder, which is only removed once no queued action still shows it
    public static void releasePlaceholder(this MoveCombatant move, CombatAction action)
    {
        Combatant placeholder = move.findPlaceholder();

        if(placeholder == null)
        {
            return;
        }

        //by reference, since CombatAction.Equals matches any action with the same name and actor, such as a follow up
        placeholder.placeholderActions.RemoveAll(a => ReferenceEquals(a, action));

        if(placeholder.placeholderActions.Count > 0)
        {
            return;
        }

        Stats placeholderStats = placeholder.stats;

        move.removePlaceholder();

        //unqueued rather than performed, so nothing will look for the original through it again
        RepositionChainLookup.unlink(placeholderStats);
    }

    //the placeholder of the move's target standing on one of the move's destination cells, or null if there isn't one
    private static Combatant findPlaceholder(this MoveCombatant move)
    {
        foreach(GridCoords cell in move.newPositions)
        {
            if(CombatGrid.tryGetCombatantAt(cell, out Combatant combatant) &&
                combatant.isPlaceholder &&
                combatant.stats.uniqueName.Equals(move.queuedTarget.uniqueName))
            {
                return combatant;
            }
        }

        return null;
    }

    //takes the placeholder generatePlaceholder made for this move off the grid and destroys it.
    //It's found on the move's destination cells by being a placeholder of the move's target, so nothing happens if there isn't one
    public static void removePlaceholder(this MoveCombatant move)
    {
        Stats placeholder = null;

        foreach(GridCoords cell in move.newPositions)
        {
            if(CombatGrid.tryGetCombatantAt(cell, out Combatant combatant) &&
                combatant.isPlaceholder &&
                combatant.stats.uniqueName.Equals(move.queuedTarget.uniqueName))
            {
                placeholder = combatant.stats;
                CombatGrid.removeCombatantAtCoords(cell);
            }
        }

        if(placeholder == null)
        {
            return;
        }

        //stays linked, so units queued against this placeholder can still find the original
        RepositionChainLookup.markRemoved(placeholder);

        destroyCombatants(placeholder);
    }

    //destroys every GameObject drawing these Stats
    public static void destroyCombatants(Stats stats)
    {
        //copied, since each Combatant takes itself out of the list as it's destroyed
        foreach(Combatant combatant in stats.combatants.ToList())
        {
            if(combatant != null)
            {
                UnityEngine.Object.Destroy(combatant.gameObject);
            }
        }
    }
}

public enum TraitApplicationState { NotApplied, Applied, Resisted }
public class ApplyTrait : IActionUnit
{
    //the Stats this unit was made for, which may be a placeholder standing in for a combatant
    private readonly Stats queuedTarget;
    //the combatant the placeholder stands for, or queuedTarget itself when it isn't in a reposition chain
    public Stats target => RepositionChainLookup.getOriginal(queuedTarget);
    private Trait trait;

    private int healthBeforeTrait = 0;
    private TraitContainer traitContainerSnapshot;
    private TraitApplicationState traitApplicationState = TraitApplicationState.NotApplied;

    public ApplyTrait(Stats target, Trait trait)
    {
        this.queuedTarget = target;
        this.trait = trait?.clone();
    }

    public List<IAnimationUnit> perform()
    {
        if(trait == null)
        {
            return new List<IAnimationUnit>();
        }

        traitContainerSnapshot = target.traitContainer.clone(target);

        healthBeforeTrait = target.currentHealth;

        if(checkForResistance())
        {
            traitApplicationState = TraitApplicationState.Resisted;

            return new List<IAnimationUnit>() { new CreateMessage(target.getCombatant(), Constants.resist) };
        } else
        {
            target.addTrait(trait);

            traitApplicationState = TraitApplicationState.Applied;

            return new List<IAnimationUnit>();
        }
    }

    //true means resisted, false means failed to resist
    private bool checkForResistance()
    {
        if(!trait.isDebuff())
        {
            return false;
        }

        switch(trait.traitType)
        {
            case TraitType.Wound:
                return target.rollAgainstWoundResistance();
            case TraitType.Mental:
                return target.rollAgainstMentalResistance();
            default:
                return false;
        }
    }

    public void repeal()
    {
        switch(traitApplicationState)
        {
            case TraitApplicationState.Applied:
                target.currentHealth = healthBeforeTrait;
                target.traitContainer = traitContainerSnapshot;
                return;
            default:
                return;
        }
    }
}

public class ChangeHealth : IActionUnit
{

    //the Stats this unit was made for, which may be a placeholder standing in for a combatant
    private readonly Stats queuedTarget;
    //the combatant the placeholder stands for, or queuedTarget itself when it isn't in a reposition chain
    public Stats target => RepositionChainLookup.getOriginal(queuedTarget);
    private bool crit;
    private bool healing;
    private int damage;

    private int originalHealth = -1;

    public ChangeHealth(Stats target, int damage, bool crit, bool healing)
    {
        this.queuedTarget = target;
        this.damage = damage;
        this.crit = crit;
        this.healing = healing;
    }

    public List<IAnimationUnit> perform()
    {
        //a placeholder the lookup can't trace back to a combatant can't take damage
        if(target == null ||
            RepositionChainLookup.isPlaceholder(target))
        {
            return new List<IAnimationUnit>();
        }

        originalHealth = target.currentHealth;

        target.modifyCurrentHealth(damage, healing, false);

        Combatant combatant = target.getCombatant();

        List<IAnimationUnit> output = new List<IAnimationUnit>()   {
                                                    new CreateMessage(combatant, damage.ToString(), crit, healing)
                                                };

        if(target.isDead)
        {
            output.Add(new StartAnimation(combatant, CharacterAnimationType.Death));
        } else
        {
            output.Add(new StartAnimation(combatant, CharacterAnimationType.Wounded));
        }

        return output;
    }

    public void repeal()
    {
        if(originalHealth >= 0)
        {
            target.currentHealth = originalHealth;
        }
    }
}

public class MoveCombatant : IActionUnit
{
    //the Stats this move was queued against, which may be a placeholder standing in for a combatant.
    //Placeholders for this move are made from and found by it
    public Stats queuedTarget { get; }
    //the combatant that actually moves: the one queuedTarget stands for, or queuedTarget itself when it isn't in a reposition chain
    public Stats target => RepositionChainLookup.getOriginal(queuedTarget);
    public List<GridCoords> newPositions { get; }
    //where queuedTarget stood when queued. For a placeholder, that's where its combatant will be once the earlier move has run
    public List<GridCoords> originalPositions { get; }

    public int rowDifference => Math.Abs(newPositions[0].row - originalPositions[0].row);
    public int colDifference => Math.Abs(newPositions[0].col - originalPositions[0].col);

    public MoveCombatant(Stats target, List<GridCoords> newPositions)
    {
        this.queuedTarget = target;
        this.newPositions = newPositions;
        this.originalPositions = target.positions;
    }

    public List<IAnimationUnit> perform()
    {
        //moveTo edits the real CombatGrid, so a preview clone must never move
        if(!target.inPreviewMode && !newPositions[0].Equals(originalPositions[0]))
        {
            //the placeholder stands where the target is going, so it's cleared off first
            this.removePlaceholder();

            target.moveTo(newPositions);
        }

        return new List<IAnimationUnit>();
    }

    public void repeal()
    {
        if(!target.inPreviewMode)
        {
            target.moveTo(originalPositions);
        }
    }
}

//takes traits off the target: every trait of a type, the first few of a type, or one specific trait
public class RemoveTraits : IActionUnit
{
    public const int removeAll = -1;

    //the Stats this unit was made for, which may be a placeholder standing in for a combatant
    private readonly Stats queuedTarget;
    //the combatant the placeholder stands for, or queuedTarget itself when it isn't in a reposition chain
    public Stats target => RepositionChainLookup.getOriginal(queuedTarget);

    private readonly TraitType traitType;
    private readonly Trait specificTrait;
    private readonly int count;

    private TraitContainer traitContainerSnapshot;

    //removeAll takes every trait of the type, otherwise up to count of them
    public RemoveTraits(Stats target, TraitType traitType, int count = removeAll)
    {
        this.queuedTarget = target;
        this.traitType = traitType;
        this.count = count;
    }

    public RemoveTraits(Stats target, Trait specificTrait)
    {
        this.queuedTarget = target;
        this.specificTrait = specificTrait;
    }

    public List<IAnimationUnit> perform()
    {
        if(target == null)
        {
            return new List<IAnimationUnit>();
        }

        traitContainerSnapshot = target.traitContainer.clone(target);

        if(specificTrait != null)
        {
            target.removeTrait(specificTrait);
        } else if(count < 0)
        {
            target.removeAllTraitsOfType(traitType);
        } else
        {
            for(int removed = 0; removed < count; removed++)
            {
                target.removeFirstTraitOfType(traitType);
            }
        }

        return new List<IAnimationUnit>();
    }

    public void repeal()
    {
        if(traitContainerSnapshot != null)
        {
            target.traitContainer = traitContainerSnapshot;
        }
    }
}

//drops the target to 0 health without going through damage, so nothing that reacts to damage fires
//(Predation, linked targets, traits removed by damage) and no damage modifier can keep it alive.
//The dead sprite is left to DeadCombatantManager, as for any other death
public class KillCombatant : IActionUnit
{
    //the Stats this unit was made for, which may be a placeholder standing in for a combatant
    private readonly Stats queuedTarget;
    //the combatant the placeholder stands for, or queuedTarget itself when it isn't in a reposition chain
    public Stats target => RepositionChainLookup.getOriginal(queuedTarget);

    private int originalHealth = -1;

    public KillCombatant(Stats target)
    {
        this.queuedTarget = target;
    }

    public List<IAnimationUnit> perform()
    {
        if(target == null || target.isDead)
        {
            return new List<IAnimationUnit>();
        }

        originalHealth = target.currentHealth;

        target.currentHealth = 0;
        target.updateHealthBar();
        Stats.OnHealthChange.Invoke();

        Combatant combatant = target.getCombatant();

        if(combatant == null)
        {
            return new List<IAnimationUnit>();
        }

        return new List<IAnimationUnit>() { new StartAnimation(combatant, CharacterAnimationType.Death) };
    }

    public void repeal()
    {
        if(originalHealth < 0)
        {
            return;
        }

        target.currentHealth = originalHealth;
        target.updateHealthBar();
    }
}

//turns the target into its evolved form through Stats.evolve, the only way in, since the evolved type is private to
//EvolutionaryEnemyStats. evolve() kills the target, which takes it off the grid, then spawns the evolved form on its cells
public class EvolveCombatant : IActionUnit
{
    //the Stats this unit was made for, which may be a placeholder standing in for a combatant
    private readonly Stats queuedTarget;
    //the combatant the placeholder stands for, or queuedTarget itself when it isn't in a reposition chain
    public Stats target => RepositionChainLookup.getOriginal(queuedTarget);

    private int originalHealth = -1;
    private List<GridCoords> originalPositions;
    private Stats evolvedForm;

    public EvolveCombatant(Stats target)
    {
        this.queuedTarget = target;
    }

    public List<IAnimationUnit> perform()
    {
        if(target == null || target.inPreviewMode || target.positions.Count == 0)
        {
            return new List<IAnimationUnit>();
        }

        originalHealth = target.currentHealth;
        originalPositions = target.positions.Select(p => p.clone()).ToList();

        target.evolve();

        if(CombatGrid.tryGetCombatantAt(originalPositions[0], out Combatant occupant) &&
            !ReferenceEquals(occupant.stats, target))
        {
            evolvedForm = occupant.stats;
        }

        return new List<IAnimationUnit>();
    }

    //puts the target's data back on the grid. Its GameObjects may already be gone if dying removed it from combat
    public void repeal()
    {
        if(originalPositions == null)
        {
            return;
        }

        if(evolvedForm != null)
        {
            evolvedForm.removeFromGrid();
            ActionUnitUtil.destroyCombatants(evolvedForm);
        }

        target.currentHealth = originalHealth;
        target.positions = originalPositions;
        target.bringBackFromDeath();
        CombatGrid.addCombatantToGrid(target);
        target.updateHealthBar();
    }
}

//brings a dead target back. The heal itself is a ChangeHealth that runs after this, as revival restores no health
public class ReviveCombatant : IActionUnit
{
    //the Stats this unit was made for, which may be a placeholder standing in for a combatant
    private readonly Stats queuedTarget;
    //the combatant the placeholder stands for, or queuedTarget itself when it isn't in a reposition chain
    public Stats target => RepositionChainLookup.getOriginal(queuedTarget);

    private bool revived = false;

    public ReviveCombatant(Stats target)
    {
        this.queuedTarget = target;
    }

    public List<IAnimationUnit> perform()
    {
        //a preview clone would still change the dead monster count, which is shared
        if(target == null || target.inPreviewMode || !target.isDead || target.notResurrectable)
        {
            return new List<IAnimationUnit>();
        }

        target.bringBackFromDeath();
        revived = true;

        ZoneOfInfluenceManager zoneOfInfluenceManager = ZoneOfInfluenceManager.getInstance();

        if(zoneOfInfluenceManager != null)
        {
            zoneOfInfluenceManager.applyAllZOITraits();
        }

        return new List<IAnimationUnit>();
    }

    public void repeal()
    {
        if(!revived)
        {
            return;
        }

        target.currentHealth = 0;
        target.updateHealthBar();
        target.setToDeadSprite();
    }
}

//puts a new combatant on the grid. It's its own target, and never a preview clone, so previews never spawn anything
public class SpawnCombatant : IActionUnit
{
    private readonly Stats toSpawn;
    public Stats target => toSpawn;

    private readonly List<GridCoords> cells;
    //when set, the spawn only happens if this combatant is dead by the time the unit runs
    private readonly Stats onlyIfDead;

    private bool spawned = false;

    public SpawnCombatant(Stats toSpawn, List<GridCoords> cells, Stats onlyIfDead = null)
    {
        this.toSpawn = toSpawn;
        this.cells = cells;
        this.onlyIfDead = onlyIfDead;
    }

    public List<IAnimationUnit> perform()
    {
        if(toSpawn == null || toSpawn.inPreviewMode || cells == null || cells.Count == 0)
        {
            return new List<IAnimationUnit>();
        }

        if(onlyIfDead != null && RepositionChainLookup.getOriginal(onlyIfDead).isAlive)
        {
            return new List<IAnimationUnit>();
        }

        CreatureSpawner.spawn(toSpawn, cells);

        //the spawner gives up quietly on an occupied cell, so check the spawn actually landed
        spawned = CombatGrid.tryGetCombatantAt(cells[0], out Combatant occupant) && ReferenceEquals(occupant.stats, toSpawn);

        return new List<IAnimationUnit>();
    }

    public void repeal()
    {
        if(!spawned)
        {
            return;
        }

        toSpawn.removeFromGrid();
        ActionUnitUtil.destroyCombatants(toSpawn);
    }
}

//takes the target off the grid without killing it, such as a corpse that has to make room for a spawn
public class ClearFromGrid : IActionUnit
{
    private readonly Stats queuedTarget;
    public Stats target => RepositionChainLookup.getOriginal(queuedTarget);

    private List<GridCoords> clearedCells = new List<GridCoords>();

    public ClearFromGrid(Stats target)
    {
        this.queuedTarget = target;
    }

    public List<IAnimationUnit> perform()
    {
        if(target == null || target.inPreviewMode)
        {
            return new List<IAnimationUnit>();
        }

        //only the cells it still holds, so the repeal never puts it over someone who moved in later
        clearedCells = target.positions.Where(cell => CombatGrid.tryGetCombatantAt(cell, out Combatant occupant) &&
                                                       ReferenceEquals(occupant.stats, target))
                                       .Select(cell => cell.clone())
                                       .ToList();

        target.removeFromGrid();

        return new List<IAnimationUnit>();
    }

    public void repeal()
    {
        foreach(GridCoords cell in clearedCells)
        {
            CombatGrid.setCombatantAtCoords(cell, target);
        }
    }
}

//two combatants trade places. Two MoveCombatants can't do this: moveTo clears cells by position, so the second mover
//would wipe the first one, who has just moved into its old cell, off the grid
public class SwapCombatants : IActionUnit
{
    private readonly Stats queuedFirst;
    private readonly Stats queuedSecond;

    private Stats first => RepositionChainLookup.getOriginal(queuedFirst);
    private Stats second => RepositionChainLookup.getOriginal(queuedSecond);

    public Stats target => first;

    private List<GridCoords> firstOriginalPositions;
    private List<GridCoords> secondOriginalPositions;

    public SwapCombatants(Stats first, Stats second)
    {
        this.queuedFirst = first;
        this.queuedSecond = second;
    }

    public List<IAnimationUnit> perform()
    {
        //moveTo edits the real CombatGrid, so a preview clone must never move
        if(first == null || second == null || ReferenceEquals(first, second) || first.inPreviewMode || second.inPreviewMode)
        {
            return new List<IAnimationUnit>();
        }

        firstOriginalPositions = first.positions.Select(p => p.clone()).ToList();
        secondOriginalPositions = second.positions.Select(p => p.clone()).ToList();

        place(secondOriginalPositions, firstOriginalPositions);

        return new List<IAnimationUnit>();
    }

    public void repeal()
    {
        if(firstOriginalPositions == null)
        {
            return;
        }

        place(firstOriginalPositions, secondOriginalPositions);
    }

    //both come off the grid, and lose their positions so moveTo has nothing left to clear, before either is placed
    private void place(List<GridCoords> firstCells, List<GridCoords> secondCells)
    {
        CombatGrid.removeCombatantFromGrid(first);
        CombatGrid.removeCombatantFromGrid(second);

        first.positions = new List<GridCoords>();
        second.positions = new List<GridCoords>();

        first.moveTo(firstCells.Select(p => p.clone()).ToList());
        second.moveTo(secondCells.Select(p => p.clone()).ToList());
    }
}

//leaves a ground effect on a cell, which deals its first tick of damage straight away.
//The actor is the target, since there's no combatant to act on and the preview filter needs one
public class CreateGroundEffect : IActionUnit
{
    private readonly Stats actor;
    public Stats target => actor;

    private readonly GroundEffect template;
    private readonly GridCoords cell;

    private bool created = false;
    private Stats occupant;
    private int occupantHealth = -1;

    public CreateGroundEffect(Stats actor, GroundEffect template, GridCoords cell)
    {
        this.actor = actor;
        this.template = template;
        this.cell = cell;
    }

    public List<IAnimationUnit> perform()
    {
        if(template == null || GroundEffectManager.getInstance() == null)
        {
            return new List<IAnimationUnit>();
        }

        if(CombatGrid.tryGetCombatantAt(cell, out Combatant combatant))
        {
            occupant = combatant.stats;
            occupantHealth = occupant.currentHealth;
        }

        GroundEffectManager.createNewGroundEffect(template, cell);
        created = true;

        return new List<IAnimationUnit>();
    }

    //an effect this one replaced isn't brought back: creating the new one destroyed the old one's indicator
    public void repeal()
    {
        if(!created)
        {
            return;
        }

        GroundEffectManager.removeGroundEffect(cell);

        if(occupant != null)
        {
            occupant.currentHealth = occupantHealth;
            occupant.updateHealthBar();
        }
    }
}

//puts an action back at the front of the queue so it resolves again straight after this one.
//The actor is the target, since the queue isn't a combatant and the preview filter needs one
public class RequeueAction : IActionUnit
{
    private readonly Stats actor;
    public Stats target => actor;

    private readonly CombatAction next;
    private bool queued = false;

    public RequeueAction(Stats actor, CombatAction next)
    {
        this.actor = actor;
        this.next = next;
    }

    public List<IAnimationUnit> perform()
    {
        if(next == null)
        {
            return new List<IAnimationUnit>();
        }

        CombatActionManager.lockedInCombatActionQueue.Insert(0, next);
        queued = true;

        return new List<IAnimationUnit>();
    }

    public void repeal()
    {
        if(queued)
        {
            //by reference, since CombatAction.Equals matches any action with the same name and actor
            CombatActionManager.lockedInCombatActionQueue.RemoveAll(a => ReferenceEquals(a, next));
        }
    }
}
