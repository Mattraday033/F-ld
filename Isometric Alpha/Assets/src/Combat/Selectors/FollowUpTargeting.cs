using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

//Tracks which follow up the player is choosing a location for.
//Only active between the first action of a linked list being queued and the last one's location being chosen.
//Compares by reference, since CombatAction.Equals matches any action with the same name and actor
public static class FollowUpTargeting
{
    //always a follow up, so it always has a previous action. Null when no follow up is being targeted
    public static CombatAction currentAction { get; private set; }

    public static bool isActive => currentAction != null;

    //the actions in the list whose locations have already been chosen, starting with the first
    public static IEnumerable<CombatAction> previousPicks => isActive ?
                                                                currentAction.firstAction.actionChain.TakeWhile(a => !ReferenceEquals(a, currentAction)) :
                                                                Enumerable.Empty<CombatAction>();

    //whether action is the one a location is being chosen for, or one that comes after it in the list
    public static bool isAwaitingLocation(CombatAction action)
    {
        return isActive && currentAction.actionChain.Any(a => ReferenceEquals(a, action));
    }

    //whether action is the first of the list being targeted, the only one of them that's in an action queue
    public static bool isTargetingChainOf(CombatAction action)
    {
        return isActive && ReferenceEquals(currentAction.firstAction, action);
    }

    //ends the targeting when queuedAction is the last of its list
    public static void moveToNext(CombatAction queuedAction)
    {
        currentAction = queuedAction.followUpAction;

        if(currentAction != null && 
            !currentAction.requiresTargeting)
        {
            moveToNext(currentAction);
        }
    }

    //ends the targeting when that leads back to the first action, which is targeted through the ability menu
    public static void moveToPrevious()
    {
        CombatAction previous = currentAction?.previousAction;

        currentAction = previous?.previousAction != null ? previous : null;
    }

    [RuntimeInitializeOnLoadMethod]
    public static void clear()
    {
        currentAction = null;
    }
}
