using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CombatActionManager : MonoBehaviour
{
    public const float standardWaitBetweenCombatActions = .35f;

    private static bool _SkipWaitBetweenCombatActions;
    public static bool skipWaitBetweenCombatActions
    {
        get
        {
            return _SkipWaitBetweenCombatActions;
        }
        set
        {
            _SkipWaitBetweenCombatActions = value;
        }
    }

	public static CombatActionManager instance; 
	
	public EnemyCombatActionManager enemyCombatActionManager;
	public PlayerCombatActionManager playerCombatActionManager;	
	public SummonsCombatActionManager summonedCombatActionManager;

    public static List<CombatAction> critCombatActionQueue = new List<CombatAction>();
    public static List<CombatAction> onDeathCombatActionQueue = new List<CombatAction>();
	public static List<CombatAction> lockedInCombatActionQueue = new List<CombatAction>();

    //the follow up of the action that just resolved. It goes before anything in the queues
    private static CombatAction pendingFollowUp;

	public static Coroutine currentWait;

	public static Stats currentActor;

	public static CombatActionManager getInstance()
	{
		return instance;
	}
	
    //targets defaults to everything under the action's selector; damage previews pass in preview clones instead
    public static void runCombatAction(CombatAction action, List<Stats> targets = null)
    {
        if(action == null)
        {
            return;
        }

        //the action units work on Stats, so the Combatants under the selector hand theirs over
        targets ??= action.selector.getAllTargets().Select(c => c.stats).ToList();

        CombatActionState actionState = CombatActionState.NoAction;
        List<IActionUnit> actionUnits = new List<IActionUnit>();
        List<IAnimationUnit> animationUnits = new List<IAnimationUnit>();
        int unitIndex = 0;

        try
        {
            actionState = CombatActionState.Calculation;

            foreach(ActivationLogic logic in action.activationLogics)
            {
                logic(action);
            }

            foreach(TargetingLogic logic in action.targetingLogics)
            {
                logic.Invoke(action, targets);
            }

            actionState = CombatActionState.Application;

            actionUnits = action.actionCatalog.GetValuesInOrder(IActionUnit.executionOrder);

            //logic like push can pull in real neighbours, which a preview must never touch
            if(action.inPreviewMode)
            {
                actionUnits = actionUnits.Where(u => u.target.inPreviewMode).ToList();
            }

            for(unitIndex = 0; unitIndex < actionUnits.Count; unitIndex++)
            {
                action.animationCatalog.Add(actionUnits[unitIndex].perform());
            }

            if(action.inPreviewMode)
            {
                return;
            }

            actionState = CombatActionState.Animation;

            animationUnits = action.animationCatalog.GetValuesInOrder(IAnimationUnit.executionOrder);

            for(unitIndex = 0; unitIndex < animationUnits.Count; unitIndex++)
            {
                animationUnits[unitIndex].perform();
            }

        } catch(Exception e)
        {
            Debug.LogException(e);
            try
            {
                switch(actionState)
                {
                    case CombatActionState.Calculation:
                        return;
                    case CombatActionState.Application:

                        for(unitIndex = Math.Min(unitIndex, actionUnits.Count - 1); unitIndex >= 0; unitIndex--)
                        {
                            actionUnits[unitIndex].repeal();
                        }

                        return;
                    case CombatActionState.Animation:

                        for(unitIndex = Math.Min(unitIndex, animationUnits.Count - 1); unitIndex >= 0; unitIndex--)
                        {
                            animationUnits[unitIndex].halt();
                        }

                        return;
                    default:
                        return;
                }
            }
            catch
            {
                
                Debug.LogError("Failure in the Exception Handler");
                Debug.LogException(e);
            }

        } finally
        {
            action.actionCatalog.clear();
            action.animationCatalog.clear();
            action.resetSelector();
        }
    }

	public CombatAction determineNextCombatAction()
	{		
		CombatAction nextCombatAction = null;
		
		checkOnDeathCombatActionsForAliveActors();
		
		if(critCombatActionQueue.Count > 0)
		{
			nextCombatAction = removeNextCombatActionFromQueue(critCombatActionQueue);
        } else if(onDeathCombatActionQueue.Count > 0)
		{
			nextCombatAction = removeNextCombatActionFromQueue(onDeathCombatActionQueue);
		} else if(CombatStateManager.whoseTurn == WhoseTurn.Resolving)
		{
			List<CombatAction> actions = getCombatActionOrder();
			
			if(actions.Count == 0)
			{
				return null;
			}
			
			nextCombatAction = removeNextCombatActionFromQueue(actions);
		} else
        {
            return null;
        }

        if(nextCombatAction.hasAssignedActor(out currentActor))
        {
		    return nextCombatAction;
        } else
        {
            return null;
        }
	}

	public void resolveACombatAction()
	{
        if(pendingFollowUp != null)
        {
            CombatAction followUp = pendingFollowUp;
            pendingFollowUp = followUp.followUpAction;

            resolveFollowUp(followUp);
            return;
        }

		CombatAction actionBeingResolved = determineNextCombatAction();

		if(actionBeingResolved == null)
		{
			CombatStateManager.getInstance().endResolvingPhase();
			return; //if determineNextCombatAction() returns null then that means both action queues are empty. 
		}
		
		if(actionBeingResolved.hasAssignedActor(out Stats actor) && !actor.isStunned)
		{
			runCombatAction(actionBeingResolved);
			actionBeingResolved.setCooldownToMax();

            pendingFollowUp = actionBeingResolved.followUpAction;

            deleteActorIfDead(actor);
		}

		currentWait = StartCoroutine(waitOnCombatAction());
	}

    //once its parent has run nothing stops a follow up, even its actor being stunned or killed. The cooldown is its parent's
    private void resolveFollowUp(CombatAction followUp)
    {
        followUp.hasAssignedActor(out currentActor);

        runCombatAction(followUp);
        deleteActorIfDead(currentActor);

        currentWait = StartCoroutine(waitOnCombatAction());
    }

    //runs an action and its follow ups during the player's turn, without them ever being in a queue.
    //onFinished is given the actor once the last of their animations has ended
    public void performImmediately(CombatAction firstAction, Action<Stats> onFinished)
    {
        StartCoroutine(performChain(firstAction, onFinished));
    }

    private IEnumerator performChain(CombatAction firstAction, Action<Stats> onFinished)
    {
        firstAction.hasAssignedActor(out Stats actor);

        //the cooldown belongs to the first action, as it does when a chain is resolved from the queue
        firstAction.setCooldownToMax();

        foreach(CombatAction action in firstAction.actionChain)
        {
            runCombatAction(action);

            yield return waitOnAnimations();

            if(action.followUpAction != null)
            {
                yield return new WaitForSeconds(getWaitBetweenCombatActions());
            }
        }

        deleteActorIfDead(actor);

        CombatUI.populateCombatActionPanels();

        onFinished?.Invoke(actor);
    }

    //left until the actor's last follow up has run, since they need the actor too
    private static void deleteActorIfDead(Stats actor)
    {
        if(pendingFollowUp != null || actor == null)
        {
            return;
        }

        if(Helpers.hasQuality<Trait>(actor.traitContainer, t => t.deleteIfDead()))
        {
            CombatGrid.deleteDeadOnDeathEffectActors();
        }
    }

    public static void wipePendingFollowUp()
    {
        pendingFollowUp = null;
    }

    //waits until an action's animations have ended and all of its results have been shown
    private static IEnumerator waitOnAnimations()
    {
        do{
            yield return null;

            //not every bundle has an animation left to release it: a single frame attack never reaches its effect index,
            //and a cell hit more than once by an action has more bundles than the attack advances
            if(!AnimationTracker.getInstance().hasOngoingAnimations() && DamageResultsAnimationQueue.hasBundles)
            {
                DamageResultsAnimationQueue.advance();

                yield return new WaitForSeconds(HeartBeatManager.mediumBeatLengthSeconds);
            }
        }while(AnimationTracker.getInstance().hasOngoingAnimations() || DamageResultsAnimationQueue.hasBundles);

        AnimationTracker.runPendingFinishedCheck();
    }

	public IEnumerator waitOnCombatAction()
	{
        yield return waitOnAnimations();

        currentWait = null;

        float timeElapsed = 0;

        while(timeElapsed < getWaitBetweenCombatActions())
        {
            yield return null;

            timeElapsed += Time.deltaTime;
        }

		CombatUI.populateCombatActionPanels();
		
		if(CombatStateManager.whoseTurn == WhoseTurn.Resolving || 
            CombatStateManager.whoseTurn == WhoseTurn.TickDown)
		{
			resolveACombatAction();
		}
    }

    public static float getWaitBetweenCombatActions()
    {
        if(skipWaitBetweenCombatActions)
        {
            return 0f;
        }

        return standardWaitBetweenCombatActions;
    }
	
	public void decideAndShowEnemyCombatActions(bool populateCombatActionPanels = true)
	{
		if(!CombatStateManager.isPlayerSurpriseRound()) 
		{
			enemyCombatActionManager.decideEnemyCombatActions();
		}
		
		if(populateCombatActionPanels)
		{
			CombatUI.populateCombatActionPanels();
		}
	}
	
	public void decideAndShowSummonedCombatActions()
	{
		decideAndShowSummonedCombatActions(true);
	}
	
	public void decideAndShowSummonedCombatActions(bool populateCombatActionPanels)
	{
		summonedCombatActionManager.updateSummonedCombatActions();
		
		if(populateCombatActionPanels)
		{
			CombatUI.populateCombatActionPanels();
		}
	}
	
	public void checkOnDeathCombatActionsForAliveActors()
	{
		for(int actionIndex = onDeathCombatActionQueue.Count-1; actionIndex >= 0; actionIndex--)
		{
			if(!onDeathCombatActionQueue[actionIndex].hasAssignedActor(out Stats actor) || actor.isAlive)
			{
				onDeathCombatActionQueue.RemoveAt(actionIndex);
			}
		}
	}
	
	public static bool actorAlreadyHasCombatAction(GridCoords coords)
	{
		List<CombatAction> actions = getCombatActionOrder();
		
		foreach(CombatAction action in actions)
		{
			if(action.actorCoords.Equals(coords))
			{
				return true;
			}
		}
		
		return false;
	}
	
	// eventually will need to track alive party members as well probably
	public static bool finishedChoosingPartyMemberCombatActions()
	{
		return getNumberOfCurrentPartyCombatActions() >= PartyStats.getPartyMemberCombatActionSlots() || 
				getNumberOfCurrentPartyCombatActions() >= CombatGrid.getAllAliveNonsummonedAllies().Count;
	}
	
	public void promptLaterCombatActionsToFindNewTarget()
	{
		if (!CombatGrid.allyHasMandatoryTarget(out Stats mandatoryTargetAlly))
		{
			return;
		}

		//the player's queue can be empty here, as actions that don't require an action are never added to it
		for (int index = Math.Max(0, PlayerCombatActionManager.playerCombatActionQueue.Count - 1); index < EnemyCombatActionManager.enemyCombatActionQueue.Count; index++)
		{
			findNewTarget(EnemyCombatActionManager.enemyCombatActionQueue[index]);
		}

        for (int index = 0; index < EnemyCombatActionManager.slowedEnemyCombatActionQueue.Count; index++)
        {
            findNewTarget(EnemyCombatActionManager.slowedEnemyCombatActionQueue[index]);
        }
    }

	private void findNewTarget(CombatAction action)
	{
		if (action == null || action.targetsOnlyEmptySpace)
		{
			return;
		}

		// EnemyStats enemyActor = (EnemyStats)CombatGrid.combatantExistsAtCoords(action.actorCoords);
		// action.addPreviousTarget(action.getTargetCoords());
		//action.setTargetCoords(action.getTargetSelector().getCoords());
		action.selector.setToLocation(action.selector.getCoords());
	}
	
	public void promptLaterCombatActionsToReturnToPreviousTarget()
	{
		for (int index = Math.Max(0, PlayerCombatActionManager.playerCombatActionQueue.Count - 1); index < EnemyCombatActionManager.enemyCombatActionQueue.Count; index++)
		{
			setActionToPreviousTarget(EnemyCombatActionManager.enemyCombatActionQueue[index]);
		}

		for (int index = 0; index < EnemyCombatActionManager.slowedEnemyCombatActionQueue.Count; index++)
		{
			setActionToPreviousTarget(EnemyCombatActionManager.slowedEnemyCombatActionQueue[index]);
		}
	}

	private void setActionToPreviousTarget(CombatAction action)
	{
		if (action == null || action.previousTargets.Count <= 0)
		{
			return;
		}

		//action.setTargetCoords(action.getPreviousTarget());
		action.selector.setToLocation(action.getPreviousTarget());
	}
	
	public static List<CombatAction> getCombatActionOrder()
	{
		if (lockedInCombatActionQueue.Count > 0)
		{
			return lockedInCombatActionQueue;
		}
		else
		{
			return createCombatActionOrder();
		}
	}	
	
	public static List<CombatAction> createCombatActionOrder()
	{
		List<CombatAction> actionOrder = new List<CombatAction>();
		
		DeadCombatantManager.getInstance().removeDeadCombatantCombatActions(PlayerCombatActionManager.playerCombatActionQueue);
        DeadCombatantManager.getInstance().removeDeadCombatantCombatActions(PlayerCombatActionManager.slowedPlayerCombatActionQueue);
		DeadCombatantManager.getInstance().removeDeadCombatantCombatActions(EnemyCombatActionManager.enemyCombatActionQueue);
        DeadCombatantManager.getInstance().removeDeadCombatantCombatActions(EnemyCombatActionManager.slowedEnemyCombatActionQueue);

        for (int actionIndex = 0; actionIndex < PlayerCombatActionManager.playerCombatActionQueue.Count || actionIndex < EnemyCombatActionManager.enemyCombatActionQueue.Count; actionIndex++)  
		{  
			if(actionIndex < PlayerCombatActionManager.playerCombatActionQueue.Count)
			{
				actionOrder.Add(PlayerCombatActionManager.playerCombatActionQueue[actionIndex]);
			}
			if(actionIndex < EnemyCombatActionManager.enemyCombatActionQueue.Count)
			{
				actionOrder.Add(EnemyCombatActionManager.enemyCombatActionQueue[actionIndex]);
			}
		}
		
		foreach(CombatAction action in SummonsCombatActionManager.alliedSummonsCombatActionQueue)
		{
			actionOrder.Add(action);
		}
		
		foreach(CombatAction action in SummonsCombatActionManager.enemySummonsCombatActionQueue)
		{
			actionOrder.Add(action);
		}

        foreach (CombatAction action in PlayerCombatActionManager.slowedPlayerCombatActionQueue)
        {
            actionOrder.Add(action);
        }

        foreach (CombatAction action in EnemyCombatActionManager.slowedEnemyCombatActionQueue)
        {
            actionOrder.Add(action);
        }

        return actionOrder;
	}
	
	public static void addOnDeathCombatAction(CombatAction action)
	{
		if(onDeathCombatActionQueueHasCombatActionAtCoords(action.actorCoords))
		{
			return;
		}
		
		onDeathCombatActionQueue.Add(action);
	}

    public static void addCritCombatAction(CombatAction action)
    {
        critCombatActionQueue.Add(action);
    }

    public static void lockInCombatActionOrder()
	{
		lockedInCombatActionQueue = createCombatActionOrder();
		wipeAllCombatActions();
	}

	public static void wipeAllCombatActions()
	{
		PlayerCombatActionManager.playerCombatActionQueue = new List<CombatAction>();
        PlayerCombatActionManager.slowedPlayerCombatActionQueue = new List<CombatAction>();

        PlayerCombatActionManager.orderOfActorsAddedToQueue = new List<Stats>();

		EnemyCombatActionManager.enemyCombatActionQueue = new List<CombatAction>();
        EnemyCombatActionManager.slowedEnemyCombatActionQueue = new List<CombatAction>();
        
        SummonsCombatActionManager.alliedSummonsCombatActionQueue = new List<CombatAction>();
		SummonsCombatActionManager.enemySummonsCombatActionQueue = new List<CombatAction>();
	}

	public static void wipeLockedInCombatActionQueue()
	{
		lockedInCombatActionQueue = new List<CombatAction>();

        wipePendingFollowUp();
	}
	
	private static int getNumberOfCurrentPartyCombatActions()
	{
		int numberOfPartyCombatActions = 0;

		List<CombatAction> actions = getCombatActionOrder();

		foreach (CombatAction action in actions)
		{
			if (action.hasAssignedActor(out Stats actor) &&
				actor.costsPartyCombatActions)
			{
				numberOfPartyCombatActions++;
			}
		}

		return numberOfPartyCombatActions;
	}
	
	private static CombatAction removeNextCombatActionFromQueue(List<CombatAction> actionQueue)
	{
        CombatAction nextCombatAction = actionQueue[0];
        actionQueue.RemoveAt(0);

		return nextCombatAction;
    }

	private static bool onDeathCombatActionQueueHasCombatActionAtCoords(GridCoords coords)
	{
		foreach(CombatAction action in onDeathCombatActionQueue)
		{
			if(action.actorCoords.Equals(coords))
			{
				return true;
			}
		}
		
		return false;
	}

    private static void useWaitBetweenCombatActions()
    {
        skipWaitBetweenCombatActions = false;
    }

	private void Awake()
	{
		if(instance != null)
		{
			Debug.LogError("Found more than one CombatActionManager in the scene.");
		}
		
		instance = this;
        CombatStateManager.OnNewTurn.AddListener(useWaitBetweenCombatActions);
        CombatStateManager.OnCombatEnd.AddListener(useWaitBetweenCombatActions);
	}
	
}
