using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

//something an action does when it's queued, undone when it's unqueued.
//The action is passed in, so one unit can serve every action that uses it
public interface IQueuingUnit
{
    //costs come first, and PushBack and MoveToChosenCell have to work out their moves before GeneratePlaceholder reads them
    public readonly static Type[] executionOrder =  {
                                                        typeof(ChargeActionCost),
                                                        typeof(ChargeItemUse),
                                                        typeof(SetActorWeaponAppearance),
                                                        typeof(Reposition),
                                                        typeof(PushBack),
                                                        typeof(GeneratePlaceholder)
                                                    };

    public void onQueue(CombatAction action);
    public void onUnqueue(CombatAction action);
}

//shows a see-through copy of each combatant the action will move, at the spot it will move to.
//Keeps no state of its own: the moves are in the action's catalog, and each move finds its placeholder on the grid
public class GeneratePlaceholder : IQueuingUnit
{
    public void onQueue(CombatAction action)
    {
        foreach(MoveCombatant move in action.actionCatalog.get<MoveCombatant>())
        {
            move.generatePlaceholder(action);
        }

        if(action.targetsOnlyAllySection)
        {
            CombatActionManager.getInstance().promptLaterCombatActionsToFindNewTarget();
        }
    }

    //releases every placeholder onQueue made or shared for this action; one is only destroyed once no other queued action shows it.
    //Runs before PushBack.onUnqueue clears the catalog, so the moves are still there to find them by
    public void onUnqueue(CombatAction action)
    {
        foreach(MoveCombatant move in action.actionCatalog.get<MoveCombatant>())
        {
            move.releasePlaceholder(action);
        }

        CombatActionManager.getInstance().promptLaterCombatActionsToReturnToPreviousTarget();
    }

}

public class PushBack : IQueuingUnit
{
    public void onQueue(CombatAction action)
    {
        foreach(Stats target in action.selector.getAllTargets().Select(c => c.stats))
        {
            if(target.isImmobile)
            {
                action.actionCatalog.Add(new MoveCombatant(target, target.positions));
            } else
            {
                action.actionCatalog.Add(TargetingUtil.push(target));
            }
        }
    }

    //the moves only held while the action was queued, so unqueuing throws them away
    public void onUnqueue(CombatAction action)
    {
        action.actionCatalog.clear();
    }
}

public class Reposition : IQueuingUnit
{
    public void onQueue(CombatAction action)
    {
        GridCoords[] startCoords = action.firstAction.selector.getAllSelectorCoords();
        GridCoords[] endCoords = action.selector.getAllSelectorCoords();

        for(int i = 0; i < startCoords.Length && i < endCoords.Length; i++)
        {
            if(CombatGrid.tryGetCombatantAt(startCoords[i], out Combatant target))
            {
                if(!target.stats.isImmobile)
                {
                    action.actionCatalog.Add(new MoveCombatant(target.stats, new List<GridCoords>() { endCoords[i] } ));
                }
            }
        }
    }

    //the moves only held while the action was queued, so unqueuing throws them away
    public void onUnqueue(CombatAction action)
    {
        action.actionCatalog.clear();
    }
}

//the actor pays the action's costs when it's queued, and gets them back if it's unqueued
public class ChargeActionCost : IQueuingUnit
{
    public void onQueue(CombatAction action)
    {
        if(action.hasActionCost)
        {
            action.actorStats.payActionCost(action);
        }
    }

    public void onUnqueue(CombatAction action)
    {
        if(action.hasActionCost)
        {
            action.actorStats.refundActionCost(action);
        }
    }
}

//the player uses up one of the action's source item when it's queued, and gets it back if it's unqueued.
//Items with infinite uses cost nothing, so there's nothing to take or give back
public class ChargeItemUse : IQueuingUnit
{
    public void onQueue(CombatAction action)
    {
        Item item = action.sourceItem;

        if(costsItemUse(item))
        {
            Inventory.removeItem(item, 1);
        }
    }

    public void onUnqueue(CombatAction action)
    {
        Item item = action.sourceItem;

        if(costsItemUse(item))
        {
            Item refund = item.clone();
            refund.setQuantity(1);

            Inventory.addItem(refund);
        }
    }

    private static bool costsItemUse(Item item)
    {
        return item != null && !item.infiniteUses();
    }
}

//the actor takes on the look of the action's source item when it's queued, and goes back to its previous look if it's unqueued.
//Only allies carry a weapon appearance, so an enemy's action does nothing.
//Clones of an action share this unit, so each queued action's previous look is kept against that action rather than on the unit.
//The table holds its actions weakly, so an action that's resolved and never unqueued doesn't keep its entry alive
public class SetActorWeaponAppearance : IQueuingUnit
{
    private readonly ConditionalWeakTable<CombatAction, StrongBox<WeaponAppearanceType>> previousAppearances =
        new ConditionalWeakTable<CombatAction, StrongBox<WeaponAppearanceType>>();

    public void onQueue(CombatAction action)
    {
        if(!(action.actorStats is AllyStats actor) || !(action.sourceItem is EquippableItem item))
        {
            return;
        }

        previousAppearances.Remove(action);
        previousAppearances.Add(action, new StrongBox<WeaponAppearanceType>(actor.weaponAppearanceType));

        actor.weaponAppearanceType = item.weaponAppearanceType;
    }

    public void onUnqueue(CombatAction action)
    {
        if(!(action.actorStats is AllyStats actor) || !previousAppearances.TryGetValue(action, out StrongBox<WeaponAppearanceType> previous))
        {
            return;
        }

        actor.weaponAppearanceType = previous.Value;
        previousAppearances.Remove(action);
    }
}
