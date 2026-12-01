using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public enum SurpriseState   { 
                                EnemySurprised, 
                                NoOneSurprised, 
                                PlayerSurprised 
                            }
                            
public enum WhoseTurn   {
                            Start = 1, 
                            Player = 2, 
                            Resolving = 3, 
                            Won = 4, 
                            Lost = 5,
                            TickDown = 6
                        }

public interface INeedsUpdateOnStateChange
{
	public void updateOnStateChange();
}

public class CombatStateManager : MonoBehaviour
{
    private const float fastForwardTimeScale = 4f;
    private const float doubleResolvingTurnTimeScale = 2f;
    private const float resolvingTurnTimeScale = 1.2f;
    private const float normalTimeScale = 1f;

	public static int deadMonsterCount = 0;

	public Transform combatBackgroundGrid;

    public static bool hasReturnCell = false;
    public static Vector3Int returnCell;

	public static List<GridCoords> allQueuedSummonLocations = new List<GridCoords>();

	public static bool inCombat = false;

	//which turn it is, or N+1 where N is the amount of WhoseTurn.Resolving the combat has passed through
	public static int turnNumber = 1;

	public SelectorManager selectorManager;

    #region UnityEvents

	public readonly static UnityEvent OnNewTurn = new UnityEvent();
    public readonly static UnityEvent OnTurnChangeToPlayer = new UnityEvent();
    public readonly static UnityEvent OnTurnChangeToResolving = new UnityEvent();
    public readonly static UnityEvent OnTurnChangeToWon = new UnityEvent();
    public readonly static UnityEvent OnTurnChangeToLost = new UnityEvent();

    public readonly static UnityEvent OnActivityChangeToWaiting = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeToChoosingActor = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeToChoosingAbility = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeToChoosingLocation = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeToChoosingTertiary = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeToRepositioning = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeToTutorial = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeToRetreating = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeToInEscapeMenu = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeToFinished = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeToResolveTurnWarning = new UnityEvent();


    public readonly static UnityEvent OnActivityChangeFromInEscapeMenu = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeFromTutorial = new UnityEvent();
    public readonly static UnityEvent OnActivityChangeFromResolveTurnWarning = new UnityEvent();

    // These carry the activity being moved to, so listeners can treat the
    // ChoosingLocation <-> ChoosingTertiary hand off differently from a real exit.
    public readonly static UnityEvent<CurrentActivity> OnActivityChangeFromChoosingLocation = new UnityEvent<CurrentActivity>();
    public readonly static UnityEvent<CurrentActivity> OnActivityChangeFromChoosingTertiary = new UnityEvent<CurrentActivity>();


    public readonly static UnityEvent OnCurrentActivityChange = new UnityEvent();

	public readonly static UnityEvent OnCombatStart = new UnityEvent();
	public readonly static UnityEvent OnCombatEnd = new UnityEvent();

	public readonly static UnityEvent AfterCombatantsSpawn = new UnityEvent();

    #endregion

	public CombatActionManager combatActionManager;

    public WinCondition currentWinCon;

	public static SurpriseState whoIsSurprised;
	public static WhoseTurn whoseTurn;

    public static string currentDefeatKey = "";

    public Transform creatureParent;
    public Grid creatureGrid;

	public Ticker ticker;

	public static string locationBeforeCombat;

	public static CombatStateManager instance;

	public GameOverPopUpButton gameOverPopUpButton;
    private BinaryPanelPopUpButton binaryPanelPopUpButton;

	private static bool resolvingTurnDuringTutorial;

    [RuntimeInitializeOnLoadMethod]
    private static void initializeCombatStateManager()
    {
        instance = null;
        resolvingTurnDuringTutorial = false;
        locationBeforeCombat = null;
        whoseTurn = WhoseTurn.Start;
        whoIsSurprised = SurpriseState.NoOneSurprised;
        turnNumber = 1;
        currentDefeatKey = "";
        inCombat = false;
        deadMonsterCount = 0;
        hasReturnCell = false;
        returnCell = new Vector3Int();
        allQueuedSummonLocations = new List<GridCoords>();
        retreatedFromIndex = -1;

        TransitionManager.BeforeTransition.AddListener(resetRetreatedFromIndex);
        LoadSaveFile.OnLoadResetData.AddListener(resetRetreatedFromIndex);
        LoadSaveFile.OnLoadResetData.AddListener(resetCombat);
    }

	private void Awake()
	{
		if (instance != null)
		{
			Debug.LogError("Found more than one CombatStateManager in the scene.");
		}

		instance = this;
        announceCombatIsStarted();
	}

	// Start is called before the first frame update
	void Start()
	{
		updateTurnState(WhoseTurn.Start);

		CombatGrid.cleanCombatGrid();
		CombatActionManager.wipeLockedInCombatActionQueue();
		CombatActionManager.wipeAllCombatActions();

        CreatureSpawner.spawnFormation();
        CreatureSpawner.spawnEnemyPackInfo();
        CreatureSpawner.spawnAllyPackInfo();
        
        AfterCombatantsSpawn.Invoke();

        foreach (BeforeCombatAction beforeCombatAction in State.enemyPackInfo.beforeCombatActions)
        {
            beforeCombatAction();
        }

        EquippedPassiveTraitManager.ApplyAllEquippedPassiveTraits.Invoke();

        AudioManager.endAmbience();

		ticker = Ticker.getInstance();

		if (RevealManager.currentlyRevealed)
		{
			RevealManager.toggleReveal();
		}

		SelectorManager.currentSelector = SelectorFactory.playerCursor;
        CombatHoverTileManager.createCombatTileHoverGrid();
		instantiateBackground();

		// selectorManager.instantiateAllSelectors();

        if(State.enemyPackInfo.alwaysSurprised)
        {
            whoIsSurprised = SurpriseState.EnemySurprised;
        }

		switch (whoIsSurprised)
		{
			case SurpriseState.EnemySurprised:
				updateTurnState(WhoseTurn.Player);
				PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingActor);
				break;
			case SurpriseState.NoOneSurprised:
				updateTurnState(WhoseTurn.Player);
				PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingActor);
				combatActionManager.decideAndShowEnemyCombatActions();
				combatActionManager.decideAndShowSummonedCombatActions();
				break;
			case SurpriseState.PlayerSurprised:
				combatActionManager.decideAndShowEnemyCombatActions();
				StartCoroutine(waitOneFrameToStartEnemyCombatActions());
				break;
		}

		gameOverPopUpButton = new GameOverPopUpButton();
        binaryPanelPopUpButton = new BinaryPanelPopUpButton();

        currentWinCon = State.enemyPackInfo.winCon;

        OnNewTurn.AddListener(checkWinConditionOnNewTurn);

		CombatUI.setCurrentActivityText(PlayerStateManager.currentActivity);
        OnNewTurn.Invoke();

		// CombatHoverManager.instantiateCombatHovers();

        StartCoroutine(prewarmHoverUIOnceItsParentExists());

		if (getCombatTutorialKey() != null)
		{
			if (getCombatTutorialKey().Equals(TutorialSequenceList.combatTutorialSeenFlag))
			{
				TutorialSequence.startTutorialSequence(TutorialSequenceList.getCombatTutorialSequence());
			}
			else
			{
				TutorialSequence.startTutorialSequence(TutorialSequenceList.getTutorialSequence(getCombatTutorialKey()));
			}
		}
		else
		{
			StartCoroutine(waitOneFrameThenSpawnHoverUI());
		}
	}

    private static void announceCombatIsStarted()
    {
        inCombat = true;

        //ChoosingActor is what combat reads until Start sets the first real activity, and leaving Walking here
        //also switches the overworld's input set off for the fight
        PlayerStateManager.setActivityWithoutEvents(CurrentActivity.ChoosingActor);

        OnCombatStart.Invoke();
    }

    private static void announceCombatFinished()
    {
        inCombat = false;
        OnCombatEnd.Invoke();
    }

    public static void setReturnCell(Vector3Int newReturnCell)
    {
        hasReturnCell = true;
        returnCell = newReturnCell;
    }

    public static Vector3Int useReturnCell()
    {
        hasReturnCell = false;
        return returnCell;
    }

	public static CombatStateManager getInstance()
	{
		return instance;
	}

    private const int framesToWaitForHoverUIParent = 10;

    //the hover panel's parent belongs to the Combat UI scene, which can finish loading a frame or two after this one. Until
    //it does, the declared parent may still be the overworld's, which the panel must not be built under
    private IEnumerator prewarmHoverUIOnceItsParentExists()
    {
        for(int frame = 0; frame < framesToWaitForHoverUIParent; frame++)
        {
            Transform popUpParent = PopUpScreenBlockerManager.getPopUpParent();

            if(popUpParent != null && popUpParent.GetComponent<CombatHoverParentDeclarer>() != null)
            {
                SelectorManager.prewarmHoverUI();
                yield break;
            }

            yield return null;
        }
    }

	private IEnumerator waitOneFrameThenSpawnHoverUI()
	{
		yield return null;
		yield return null;
		yield return null;

		GameObject playerCombatSprite = PartyManager.getPlayerStats().getCombatSprite();

		if(playerCombatSprite != null)
		{
			GameObjectUtil.updateGameObjectPosition(playerCombatSprite);
		}

		SelectorManager.displayCurrentHoverUI();
	}

	public void updateAllObjectsAfterStateChange()
	{
		/*
		foreach(INeedsUpdateOnStateChange managerToUpdate in listOfObjectToUpdate)
		{
			managerToUpdate.updateOnStateChange();
		}
		*/
	}

	public static bool shouldMoveToFinished()
	{
		if (CombatActionManager.finishedChoosingPartyMemberCombatActions() &&
            PlayerStateManager.currentActivity != CurrentActivity.Waiting &&
            PlayerStateManager.currentActivity != CurrentActivity.Finished)
		{
			return true;
		}
		else
		{
			return false;
		}
	}

	private void instantiateBackground()
	{
		Instantiate(AreaList.getCurrentCombatBackgroundObject(), combatBackgroundGrid);
	}

	public static void skipCombatTutorial()
	{
		if (AbilityMenuManager.getInstance() != null)
		{
			AbilityMenuManager.getInstance().disableAbilityButtonCanvas();
		}

		PopUpScreenBlockerManager.destroyPopUpScreenBlocker();

		SelectorManager.displayCurrentHoverUI();

		DamagePreviewManager.wipeAllDamagePreviews();

		TutorialSequence.endCurrentTutorialSequence();

		if (whoseTurn != WhoseTurn.Player)
		{
			resolveTurn();
		}
		else
		{
			PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingActor);
			updateTurnState(WhoseTurn.Player);
		}
	}

	//updates turn state internally and sets UI to reflect that
	public static void updateTurnState(WhoseTurn wT)
	{
        if (whoseTurn == WhoseTurn.Won || 
            whoseTurn == WhoseTurn.Lost)
        {
            return;
        } else if (whoseTurn == WhoseTurn.Resolving && wT == WhoseTurn.Player &&
			getInstance() != null && getInstance().ticker != null)
		{
            whoseTurn = WhoseTurn.TickDown;
			bool onDeathEffectsBeingHandled = getInstance().ticker.tickDownEverything();
			SelectorManager.displayCurrentHoverUI();

            if(whoseTurn == WhoseTurn.Won || onDeathEffectsBeingHandled)
            {
                return;
            }
		}

		whoseTurn = wT;

        switch(wT)
        {
            case WhoseTurn.Start:
                Time.timeScale = normalTimeScale;
                break;
            case WhoseTurn.Player:
                Time.timeScale = normalTimeScale;
                OnTurnChangeToPlayer.Invoke();
                break;
            case WhoseTurn.Resolving:
                nonFastForwardTimeScale = getResolveTurnTimeScale();
                Time.timeScale = nonFastForwardTimeScale;
                OnTurnChangeToResolving.Invoke();
                break;
            case WhoseTurn.Won:
                Time.timeScale = normalTimeScale;
                OnTurnChangeToWon.Invoke();
                break;
            case WhoseTurn.Lost:
                AudioManager.playDefeatMusic();
                Time.timeScale = normalTimeScale;
                OnTurnChangeToLost.Invoke();
                break;
            default:
                Debug.LogError("Unknown WhoseTurn State: " + wT.ToString());
                break;
        }

		CombatUI.setTurnInfoText(whoseTurn);
		getInstance().updateAllObjectsAfterStateChange();

		if (whoseTurn == WhoseTurn.Lost)
		{
			getInstance().currentWinCon.performLossBehaviour();
		}
        
        SelectorManager.declareSelectors();
	}

    private static float getResolveTurnTimeScale()
    {
        int fastAnimationSpeedIndex = 1;
        int veryFastAnimationSpeedIndex = 2;

        SettingOption[] settingOptions = GameplaySettingsList.combatAnimationSpeed.settingOptions;

        if(settingOptions[fastAnimationSpeedIndex].set)
        {
            return doubleResolvingTurnTimeScale;
        }

        if(settingOptions[veryFastAnimationSpeedIndex].set)
        {
            return fastForwardTimeScale;
        }

        return resolvingTurnTimeScale;
    }

	public static void resolveTurn(bool skipNoActionCheck = false)
	{
		if (PlayerStateManager.currentActivity == CurrentActivity.InTutorialSequence)
		{
			resolvingTurnDuringTutorial = true;
		} else if(!skipNoActionCheck && 
                !PlayerCombatActionManager.playerHasActionsInQueue() && 
                PlayerStateManager.currentActivity != CurrentActivity.ResolveActionWarning && 
                whoseTurn != WhoseTurn.Start)
        {
            spawnResolveTurnWarning();
            if(PlayerStateManager.currentActivity == CurrentActivity.ResolveActionWarning)
            {
                return;
            }
        }

		updateTurnState(WhoseTurn.Resolving);
		CombatActionManager.lockInCombatActionOrder();
		SelectorManager.deactivateCombatantInfoUIHoverPanel();
		PlayerStateManager.setCurrentActivity(CurrentActivity.Waiting);
        instance.StartCoroutine(waitBeforeFirstResolve());
	}

    private static void spawnResolveTurnWarning()
    {
        if(instance != null)
        {
            instance.binaryPanelPopUpButton.spawnPopUp(new ResolveTurnWithNoActions());
            PlayerStateManager.setCurrentActivity(CurrentActivity.ResolveActionWarning);
        }
    }

    private static IEnumerator waitBeforeFirstResolve()
    {
        float timeElapsed = 0;

        while (timeElapsed < CombatActionManager.standardWaitBetweenCombatActions)
        {
            yield return null;

            timeElapsed += Time.deltaTime;
        }

        CombatActionManager.getInstance().resolveACombatAction();
    }

    public void endResolvingPhase()
    {
        //every queued action has run, so no unit will look for an original through a placeholder again
        RepositionChainLookup.clear();

        updateTurnState(WhoseTurn.Player);

        //the tick down can end the combat, in which case there's no new turn to start
        if(whoseTurn == WhoseTurn.TickDown || whoseTurn == WhoseTurn.Won || whoseTurn == WhoseTurn.Lost)
        {
            return;
        }

        turnNumber++;
        resetAllQueuedSummonLocations();
        combatActionManager.decideAndShowEnemyCombatActions();
        combatActionManager.decideAndShowSummonedCombatActions();
        CombatUI.setCombatActionCounterPanelsToDefault();

        if (resolvingTurnDuringTutorial)
        {
            PlayerStateManager.setCurrentActivity(CurrentActivity.InTutorialSequence);
            resolvingTurnDuringTutorial = false;
            TutorialSequence.spawnCurrentTutorialPopUp();
        }
        else
        {
            PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingActor);
        }

        OnNewTurn.Invoke();
    }

	public static bool canResolveTurn()
	{
		if (PlayerStateManager.currentActivity == CurrentActivity.ChoosingActor || PlayerStateManager.currentActivity == CurrentActivity.Finished)
		{
			return true;
		}
		else
		{
			return false;
		}
	}

	//The combat half of PlayerStateManager.setCurrentActivity, which owns the activity itself. These fire before
	//the new activity is assigned, so a listener still reads the activity being left.
	public static void fireActivityChangeFromEvents(CurrentActivity oldActivity, CurrentActivity newActivity)
	{
        switch (oldActivity)
        {
            case CurrentActivity.Waiting:
                break;
            case CurrentActivity.ChoosingActor:
                break;
            case CurrentActivity.ChoosingAbility:
                break;
            case CurrentActivity.ChoosingLocation:
                OnActivityChangeFromChoosingLocation.Invoke(newActivity);
                break;
            case CurrentActivity.ChoosingTertiary:
                OnActivityChangeFromChoosingTertiary.Invoke(newActivity);
                break;
            case CurrentActivity.InTutorialSequence:
                OnActivityChangeFromTutorial.Invoke();
                break;
            case CurrentActivity.Retreating:
                break;
            case CurrentActivity.InEscapeMenu:
                OnActivityChangeFromInEscapeMenu.Invoke();
                break;
            case CurrentActivity.Finished:
                break;
            case CurrentActivity.ResolveActionWarning:
                OnActivityChangeFromResolveTurnWarning.Invoke();
                break;
            default:
                Debug.LogError("Unknown CurrentActivity State: " + oldActivity.ToString());
                break;
        }
	}

	//These fire after the new activity is assigned.
	public static void fireActivityChangeToEvents(CurrentActivity newActivity)
	{
        switch(newActivity)
        {
            case CurrentActivity.Waiting:
                OnActivityChangeToWaiting.Invoke();
                break;
            case CurrentActivity.ChoosingActor:
                OnActivityChangeToChoosingActor.Invoke();
                break;
            case CurrentActivity.ChoosingAbility:
                OnActivityChangeToChoosingAbility.Invoke();
                break;
            case CurrentActivity.ChoosingLocation:
                OnActivityChangeToChoosingLocation.Invoke();
                break;
            case CurrentActivity.ChoosingTertiary:
                OnActivityChangeToChoosingTertiary.Invoke();
                break;
            case CurrentActivity.InTutorialSequence:
                OnActivityChangeToTutorial.Invoke();
                break;
            case CurrentActivity.Retreating:
                OnActivityChangeToRetreating.Invoke();
                break;
            case CurrentActivity.InEscapeMenu:
                OnActivityChangeToInEscapeMenu.Invoke();
                break;
            case CurrentActivity.Finished:
                OnActivityChangeToFinished.Invoke();
                break;
            case CurrentActivity.ResolveActionWarning:
                OnActivityChangeToResolveTurnWarning.Invoke();
                break;
            default:
                Debug.LogError("Unknown CurrentActivity State: " + newActivity.ToString());
                break;
        }

		if (!stateAllowsDamagePreviews())
		{
			DamagePreviewManager.wipeAllDamagePreviews();
		}

		// Debug.LogError("PlayerStateManager.currentActivity = " + PlayerStateManager.currentActivity.ToString());

		CombatUI.checkAndSetResolveTurnButtonInteractability();

		RetreatUIManager.setRetreatButtonInteractibility();

		if (newActivity == CurrentActivity.ChoosingActor)
		{
			SelectorManager.createPressEPrompt();
			CurrentActionHoverPanelManager.removeCurrentPrimaryDescribable();	
		}
		else
		{
			SelectorManager.destroyPressEPrompt();
		}

		getInstance().updateAllObjectsAfterStateChange();
		CombatUI.setCurrentActivityText(newActivity);
        SelectorManager.declareSelectors();
        OnCurrentActivityChange.Invoke();
	}

	public void checkForWinOrLossStates()
	{
        if(whoseTurn == WhoseTurn.Start || whoseTurn == WhoseTurn.Won || whoseTurn == WhoseTurn.Lost)
        {
            return;
        }

		if (PartyManager.getPlayerStats().currentHealth <= 0)
		{
			updateTurnState(WhoseTurn.Lost);
		}
		else if (currentWinCon.playerHasWon())
		{
			setToWonState();
		}
	}

	private void checkWinConditionOnNewTurn()
	{
        if(whoseTurn == WhoseTurn.Won || whoseTurn == WhoseTurn.Lost)
        {
            return;
        }

		if (currentWinCon != null && currentWinCon.playerHasWon())
		{
			setToWonState();
		}
	}

	public void setToWonState()
	{
        //the win behaviour spawns the results pop up, so it must only run once
        if(whoseTurn == WhoseTurn.Won)
        {
            return;
        }

		CombatUI.populateCombatActionPanels();
		updateTurnState(WhoseTurn.Won);

        if (State.enemyPackInfo.getXPDrops() > 0)
        {
            PartyManager.addXP(State.enemyPackInfo.getXPDrops());
        }

		currentWinCon.performWinBehaviour();
	}

	public static void resetCombat()
	{
        //every save load runs this too, overworld ones included, and those must keep their own activity
        bool wasInCombat = inCombat;

		resetAllQueuedSummonLocations();

		CombatActionManager.lockedInCombatActionQueue = new List<CombatAction>();
		CombatActionManager.onDeathCombatActionQueue = new List<CombatAction>();
		CombatActionManager.critCombatActionQueue = new List<CombatAction>();

		CombatActionManager.wipePendingFollowUp();
		FollowUpTargeting.clear();

		PlayerCombatActionManager.playerCombatActionQueue = new List<CombatAction>();
		EnemyCombatActionManager.enemyCombatActionQueue = new List<CombatAction>();
		EnemyCombatActionManager.slowedEnemyCombatActionQueue = new List<CombatAction>();
		CombatActionManager.lockedInCombatActionQueue = new List<CombatAction>();

		EnvironmentalCombatActionManager.deleteAllEnvironmentalCombatActions();

		EquippedPassiveTraitManager.removeAllTraits();

		OnNewTurn.RemoveAllListeners();

		deadMonsterCount = 0;

		turnNumber = 1;

		PartyManager.resetAllPartyMemberCooldowns();

        whoseTurn = WhoseTurn.Start;

		AnimationTracker.flushAnimations();

		State.enteredCombatFromDialogue = false;
		State.allyPackInfo = null;

        if(LocationNameList.slaveShackSix.Equals(AreaManager.locationName))
        {
            CunningManager.resetCunningsRemaining();
        }

		StepCountScriptManager.reset();
        inCombat = false;

        //Walking is what the overworld expects to come back to, as it was left before the fight. This skips the
        //overworld's events, whose listeners would run against a scene that is still the combat one.
        if (wasInCombat)
        {
            PlayerStateManager.setActivityWithoutEvents(CurrentActivity.Walking);
        }

        if (State.enemyPackInfo != null)
        {
            foreach (AfterCombatAction afterCombatAction in State.enemyPackInfo.afterCombatActions)
            {
                afterCombatAction();
            }
        }
	}

    public static int retreatedFromIndex = -1;

    public static void resetRetreatedFromIndex()
    {
        retreatedFromIndex = -1;
    }

	public static void returnToOverworld(bool defeatedEnemy)
	{
        if (defeatedEnemy)
        {
            resetRetreatedFromIndex();
        }

		if (!State.enteredCombatFromDialogue && defeatedEnemy)
		{
			MonsterDefeatKeysList.setDefeatKey(currentDefeatKey, defeatedEnemy);
		}

		if (!(State.enemyPackInfo is null) && defeatedEnemy)
		{
			State.enemyPackInfo.markBossAsKilled();

			if (State.enemyPackInfo.dialogueUponSceneLoadKey != null && State.enemyPackInfo.dialogueUponSceneLoadKey.Length > 0)
			{
				State.dialogueUponSceneLoadKey = State.enemyPackInfo.dialogueUponSceneLoadKey;
			}

			if (State.enemyPackInfo.getQuestScript() != null)
			{
				State.enemyPackInfo.getQuestScript().runScript();

				NotificationManager.skipNextNotificationSpawn();

			}
			else if (State.enemyPackInfo.getQuestName() != null && State.enemyPackInfo.getQuestName().Length > 0)
			{
				QuestList.activateQuestStep(State.enemyPackInfo.getQuestName(), State.enemyPackInfo.getQuestStep());
			}

            if(!MonsterNameList.packNameNeverAddsHostility(State.enemyPackInfo))
            {
                AreaList.addHostility();
            }
		}

        if (defeatedEnemy)
        {
			State.formation.applyRegeneration();
        }

		resetCombat();

        announceCombatFinished();

        MovementManager.initializeMovementManager();

        TransitionManager.ChangeAreaMusic.Invoke(AreaManager.locationName);

        SceneChange.changeSceneToOverworld();
	}

	public static bool isPlayerSurpriseRound()
	{
		if (whoIsSurprised == SurpriseState.EnemySurprised &&
			turnNumber <= PartyStats.getPartySurpriseRounds())
		{
			return true;
		}
		else
		{
			return false;
		}
	}

	public static bool isEnemySurpriseRound()
	{
		if (turnNumber <= 1 &&
			whoIsSurprised == SurpriseState.PlayerSurprised)
		{
			return true;
		}
		else
		{
			return false;
		}
	}

	public IEnumerator waitOneFrameToStartEnemyCombatActions()
	{
		yield return null;

		if (PlayerStateManager.currentActivity == CurrentActivity.InTutorialSequence)
		{
			yield break;
		}

		CombatUI.setResolveTurnButtonInteractable(false);

		while(FadeToBlackManager.isMidScreenFade())
		{
			yield return null;
		}

		yield return new WaitForSeconds(0.1f);

		updateTurnState(WhoseTurn.Resolving);
		CombatActionManager.lockInCombatActionOrder();
		SelectorManager.deactivateCombatantInfoUIHoverPanel();
		PlayerStateManager.setCurrentActivity(CurrentActivity.Waiting);
		CombatActionManager.getInstance().resolveACombatAction();
	}

	public static bool snappingToTargetDuringReposition()
	{
		return (PlayerStateManager.currentActivity != CurrentActivity.Repositioning && PlayerStateManager.currentActivity != CurrentActivity.ChoosingTertiary) ||
               (PlayerStateManager.currentActivity == CurrentActivity.Repositioning && RepositionManager.currentRepositionActivity == CurrentRepositionActivity.ChoosingRepositionTarget);
	}

	public static bool choosingRepositionTarget()
	{
		return PlayerStateManager.currentActivity == CurrentActivity.Repositioning && 
                RepositionManager.currentRepositionActivity == CurrentRepositionActivity.ChoosingRepositionTarget;
	}

	public static bool findingEmptySpaceForReposition()
	{
		return PlayerStateManager.currentActivity == CurrentActivity.Repositioning && 
                RepositionManager.currentRepositionActivity == CurrentRepositionActivity.ChoosingNewLocation;
	}

	private static void resetAllQueuedSummonLocations()
	{
		allQueuedSummonLocations = new List<GridCoords>();
	}

	private string getCombatTutorialKey()
	{

		if (!TutorialFlags.getFlag(TutorialSequenceList.combatTutorialSeenFlag))
		{
			return TutorialSequenceList.combatTutorialSeenFlag;
		}

		if (!TutorialFlags.getFlag(TutorialSequenceList.winConUITutorialSeenFlag) && 
            currentWinCon != null && currentWinCon.showWinConTutorial())
		{
			return TutorialSequenceList.winConUITutorialSequenceKey;
		}

		EnemyPackInfo packInfo = State.enemyPackInfo;

		if (!(State.enemyPackInfo is null) && State.enemyPackInfo.tutorialSequenceKey != null && State.enemyPackInfo.tutorialSequenceKey.Length > 0)
		{
			return State.enemyPackInfo.tutorialSequenceKey;
		}

		return null;
	}

    public static bool stateAllowsDamagePreviews()
    {
        return PlayerStateManager.currentActivity == CurrentActivity.ChoosingLocation || PlayerStateManager.currentActivity == CurrentActivity.ChoosingTertiary;
    }

    public static Transform getCreatureParent()
    {
        return instance.creatureParent;
    }
    
    public static Grid getCreatureGrid()
    {
        return instance.creatureGrid;
    }

    private static float nonFastForwardTimeScale = normalTimeScale;

    //set by PlayerInputList's fast forward action while its key is held
    public static bool fastForwardKeyHeld = false;

    public static void setTimeScale()
    {
        switch(whoseTurn)
        {
            case WhoseTurn.Start:
            case WhoseTurn.Player:
            case WhoseTurn.Won:
            case WhoseTurn.Lost:
                Time.timeScale = normalTimeScale;
                break;
            case WhoseTurn.Resolving:
                if(PlayerStateManager.currentActivity == CurrentActivity.Waiting && fastForwardKeyHeld)
                {
                    Time.timeScale = fastForwardTimeScale;
                } else
                {
                    Time.timeScale = nonFastForwardTimeScale;
                }
                break;
        }
    }
}
