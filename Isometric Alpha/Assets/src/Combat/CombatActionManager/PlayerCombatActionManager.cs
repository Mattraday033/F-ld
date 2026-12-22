using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCombatActionManager : MonoBehaviour
{	
	public static List<CombatAction> playerCombatActionQueue = new List<CombatAction>();
	public static List<CombatAction> slowedPlayerCombatActionQueue = new List<CombatAction>();
	public static List<Stats> orderOfActorsAddedToQueue = new List<Stats>();

	public CombatStateManager combatStateManager;

	public bool activated = false;

	private static PlayerCombatActionManager instance;

	public static PlayerCombatActionManager getInstance()
	{
		return instance;
	}
    [RuntimeInitializeOnLoadMethod]
    private static void instantiatePlayerCombatActionManager()
    {
        playerCombatActionQueue = new List<CombatAction>();
	    slowedPlayerCombatActionQueue = new List<CombatAction>();
	    orderOfActorsAddedToQueue = new List<Stats>();

        instance = null;
    }

    private void Awake()
    {
        if(instance != null)
		{
			Debug.LogError("Duplicate instances of PlayerCombatActionManager exist erroneously.");
		}

		instance = this;
    }

    //false if there was nobody at the actor's selector to queue the action for
	public static bool queueCombatAction(Selector actorSelector, Selector targetSelector, CombatAction action)
	{
        if(!CombatGrid.tryGetCombatantAt(actorSelector.getCoords(), out Combatant actor))
        {
            return false;
        }

		action.actorStats = actor.stats;
		// action.selector = targetSelector.clone();
		
        if(action.actorIsSlowed)
        {
            slowedPlayerCombatActionQueue.Add(action);
        } else
        {
            playerCombatActionQueue.Add(action);
        }
		
        orderOfActorsAddedToQueue.Add(action.actorStats);

        finishQueuing(action);

        return true;
	}

    //for the first action of a chain that doesn't require an action. It pays its costs and moves on to its follow ups as if
    //queued, but is never added to a queue, so it takes no place in the action order and uses up no party action.
    //False if there was nobody at the actor's selector to perform it
    public static bool prepareImmediateAction(Selector actorSelector, CombatAction action)
    {
        if(!CombatGrid.tryGetCombatantAt(actorSelector.getCoords(), out Combatant actor))
        {
            return false;
        }

        action.actorStats = actor.stats;

        finishQueuing(action);

        return true;
    }

    //a follow up is kept by the action before it, so it isn't added to a queue. Its actor was set along with that action's,
    //and isn't set again here because that would clear the selectors of its own follow ups
    public static void queueFollowUpAction(Selector targetSelector, CombatAction followUp)
    {
        // followUp.selector = targetSelector.clone();

        finishQueuing(followUp);
    }

    private static void finishQueuing(CombatAction action)
    {
        //moved on first, since the action order leaves out an action whose follow ups are still being targeted
        FollowUpTargeting.moveToNext(action);

        updateActionOrderIfLast();

        action.performAllQueuingUnits();

        CombatUI.checkAndSetResolveTurnButtonInteractability();
    }

    //only the last action of a linked list that needs a location updates the action order when it's queued. Follow ups that
    //need no targeting are skipped by FollowUpTargeting.moveToNext and never queued themselves, so the targeting having
    //ended is what marks the list as done, not the action having no follow up
    private static void updateActionOrderIfLast()
    {
        if(!FollowUpTargeting.isActive)
        {
            CombatUI.populateCombatActionPanels();
        }
    }

    public static bool playerHasActionsInQueue()
    {
        return playerCombatActionQueue.Count > 0 || slowedPlayerCombatActionQueue.Count > 0 || 
            orderOfActorsAddedToQueue.Count > 0;
    }

	public static void removeLastCombatActionFromPlayerCombatActionQueue()
	{
		if (!playerHasActionsInQueue())
		{
			return;
		}

        Stats actorToRemoveFromQueue = orderOfActorsAddedToQueue[orderOfActorsAddedToQueue.Count-1];
        orderOfActorsAddedToQueue.RemoveAt(orderOfActorsAddedToQueue.Count-1);

        List<CombatAction> currentActionQueue;

        if(actorToRemoveFromQueue.isSlowed)
        {
            currentActionQueue = slowedPlayerCombatActionQueue;
        } else
        {
            currentActionQueue = playerCombatActionQueue;
        }

        try
        {
            CombatAction actionToBeRemoved = currentActionQueue[currentActionQueue.Count - 1];

            unqueueWithFollowUps(actionToBeRemoved);

            currentActionQueue.RemoveAt(currentActionQueue.Count - 1);

            if (PlayerStateManager.currentActivity == CurrentActivity.Finished)
            {
                PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingActor);
            }

            CombatUI.populateCombatActionPanels();

            CombatUI.checkAndSetResolveTurnButtonInteractability();
            
            SelectorManager.createPressEPrompt();
        } catch(Exception e)
        {
            Debug.LogError("Exception found");
        }
	}

    //last to first, so each action is undone before the ones queued ahead of it. Follow ups with no location yet were never
    //queued, so there's nothing of theirs to undo
    private static void unqueueWithFollowUps(CombatAction action)
    {
        for(CombatAction current = action.lastAction; current != null; current = current.previousAction)
        {
            if(!FollowUpTargeting.isAwaitingLocation(current))
            {
                current.performAllUnqueuingUnits();
            }
        }
    }

    //takes back a single follow up, leaving the actions before it queued
    public static void unqueueFollowUpAction(CombatAction followUp)
    {
        followUp.performAllUnqueuingUnits();

        CombatUI.populateCombatActionPanels();
    }

	public static void removeAllPlayerActions()
	{
		for(int index = orderOfActorsAddedToQueue.Count-1; index >= 0 && orderOfActorsAddedToQueue.Count > 0; index--)
		{
			removeLastCombatActionFromPlayerCombatActionQueue();
		}

        playerCombatActionQueue = new List<CombatAction>();
	    slowedPlayerCombatActionQueue = new List<CombatAction>();
	    orderOfActorsAddedToQueue = new List<Stats>();

        FollowUpTargeting.clear();
	}

    public static bool actorHasActionsInQueue(Stats actor)
    {
        if(actor == null)
        {
            return false;
        }

        List<CombatAction> actions = new List<CombatAction>();
        actions.AddRange(playerCombatActionQueue);
        actions.AddRange(slowedPlayerCombatActionQueue);

        foreach(CombatAction action in actions)
        {
            if(action != null && action.hasAssignedActor(out Stats assignedActor) && 
                assignedActor.Equals(actor))
            {
                return true;
            }
        }

        return false;
    }
}
