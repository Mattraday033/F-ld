using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

//something an action does when it's queued, undone when it's unqueued.
//The action is passed in, so one unit can serve every action that uses it
public interface IQueuingUnit
{
    //costs come first, and PushBack and MoveToChosenCell have to work out their moves before GeneratePlaceholder reads them
    public readonly static Type[] executionOrder =  {
                                                        typeof(ChargeActionCost),
                                                        typeof(ChargeItemUse),
                                                        typeof(PushBack),
                                                        typeof(MoveToChosenCell),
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
        foreach(MoveCombatant move in action.actionCatalog[typeof(MoveCombatant)])
        {
            move.generatePlaceholder(action);
        }

        if(action.targetsAllySection)
        {
            CombatActionManager.getInstance().promptLaterCombatActionsToFindNewTarget();
        }
    }

    //releases every placeholder onQueue made or shared for this action; one is only destroyed once no other queued action shows it.
    //Runs before PushBack.onUnqueue clears the catalog, so the moves are still there to find them by
    public void onUnqueue(CombatAction action)
    {
        foreach(MoveCombatant move in action.actionCatalog[typeof(MoveCombatant)])
        {
            move.releasePlaceholder(action);
        }

        CombatActionManager.getInstance().promptLaterCombatActionsToReturnToPreviousTarget();
    }

}

//works out, when the action is queued, where each target under its selector will be pushed, and adds those moves to the
//action's catalog so later units can read them. Immobile targets get a move to the spot they're already on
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

public enum MoverSource { Actor, SecondaryCoords }
public enum DestinationSource { PrimarySelector, TertiarySelector }

//works out, when the action is queued, the move to a cell the player picked, and adds it to the action's catalog so
//GeneratePlaceholder can show it. An immobile mover gets a move to the spot it's already on.
//Reads the action's secondary coords and tertiary selector, so the action has to store what the player chose for them
public class MoveToChosenCell : IQueuingUnit
{
    private readonly MoverSource moverSource;
    private readonly DestinationSource destinationSource;

    public MoveToChosenCell(MoverSource moverSource, DestinationSource destinationSource)
    {
        this.moverSource = moverSource;
        this.destinationSource = destinationSource;
    }

    public void onQueue(CombatAction action)
    {
        Stats mover = getMover(action);

        if(mover == null)
        {
            return;
        }

        if(mover.isImmobile)
        {
            action.actionCatalog.Add(new MoveCombatant(mover, mover.positions));
            return;
        }

        GridCoords destination = getDestination(action);

        if(destination.Equals(GridCoords.getDefaultCoords()))
        {
            return;
        }

        action.actionCatalog.Add(new MoveCombatant(mover, new List<GridCoords>() { destination }));
    }

    //the move only held while the action was queued, so unqueuing throws it away
    public void onUnqueue(CombatAction action)
    {
        action.actionCatalog.clear();
    }

    private Stats getMover(CombatAction action)
    {
        switch(moverSource)
        {
            case MoverSource.Actor:
                return action.actorStats;
            case MoverSource.SecondaryCoords:
                return CombatGrid.tryGetCombatantAt(action.getSecondaryCoords(), out Combatant combatant) ? combatant.stats : null;
            default:
                return null;
        }
    }

    private GridCoords getDestination(CombatAction action)
    {
        switch(destinationSource)
        {
            case DestinationSource.PrimarySelector:
                return action.selector?.getCoords() ?? GridCoords.getDefaultCoords();
            case DestinationSource.TertiarySelector:
                return action.getTertiarySelector()?.getCoords() ?? GridCoords.getDefaultCoords();
            default:
                return GridCoords.getDefaultCoords();
        }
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
