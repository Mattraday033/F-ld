using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class SelectorManager : MonoBehaviour 
{
    public readonly static string[] selectableAllyTagCriteria = new string[]{ LayerAndTagManager.playerTag };
	public readonly static string[] allyTagCriteria = new string[]{LayerAndTagManager.playerTag,
                                                                    LayerAndTagManager.npcTag};

	public readonly static string[] enemyTagCriteria = new string[]{LayerAndTagManager.playerTag,
                                                                    LayerAndTagManager.enemyTag,
                                                                    LayerAndTagManager.npcTag};

	public readonly static string[] allyAndEnemyTagCriteria = new string[]{LayerAndTagManager.playerTag,
                                                                            LayerAndTagManager.enemyTag,
                                                                            LayerAndTagManager.npcTag,
                                                                            LayerAndTagManager.placeHolderTag};

    public readonly static UnityEvent<List<Selector>> SelectorMoved = new UnityEvent<List<Selector>>();

	private GameObject pressEPrompt;

	public Transform selectorParent;

	public PlayerCombatActionManager playerCombatActionManager;

    private const int heartBeatsToWait = 6;
	public static int heartBeatCount = 0;

	public static bool isMoving = false;

	public static Selector currentSelector;
	public static AbilityMenuManager currentAbilityManager;

	public HoverPanelPopUpButton hoverPanelPopUpButton;

	private static SelectorManager instance;

	private void Awake()
	{
        instantiateSelectorManager();

		instance = this;
		hoverPanelPopUpButton = new HoverPanelPopUpButton();
	}

    private void OnEnable()
    {
        CombatStateManager.OnTurnChangeToResolving.AddListener(setFirstSelectorVisibility);
        CombatStateManager.OnTurnChangeToPlayer.AddListener(setFirstSelectorVisibility);

        CombatStateManager.OnActivityChangeToChoosingActor.AddListener(declareSelectors);
        CombatStateManager.OnActivityChangeToChoosingAbility.AddListener(declareSelectors);
        CombatStateManager.OnActivityChangeToChoosingLocation.AddListener(declareSelectors);
        CombatStateManager.OnActivityChangeToChoosingTertiary.AddListener(declareSelectors);

        CombatStateManager.OnActivityChangeToFinished.AddListener(declareSelectors);

        CombatStateManager.OnTurnChangeToWon.AddListener(declareSelectors);
        CombatStateManager.OnTurnChangeToWon.AddListener(destroyPressEPrompt);

        HeartBeatManager.FastHeartBeat.AddListener(moveCurrentSelector);

        CombatUIModule.OnHideCombatUI.AddListener(hideCurrentHoverUI);

        CombatStateManager.AfterCombatantsSpawn.AddListener(movePlayerCursorToPlayerCharacter);

        CombatActionOrderRow.OnPointerEnterCombatActionOrderRow.AddListener(hidePressEPrompt);
        CombatActionOrderRow.OnPointerExitCombatActionOrderRow.AddListener(showPressEPrompt);

        CombatStateManager.OnActivityChangeToChoosingActor.AddListener(resetCurrentSelector);
    }

    private void OnDestroy()
    {
        CombatStateManager.OnTurnChangeToResolving.RemoveListener(setFirstSelectorVisibility);
        CombatStateManager.OnTurnChangeToPlayer.RemoveListener(setFirstSelectorVisibility);

        CombatStateManager.OnActivityChangeToChoosingActor.RemoveListener(declareSelectors);
        CombatStateManager.OnActivityChangeToChoosingAbility.RemoveListener(declareSelectors);
        CombatStateManager.OnActivityChangeToChoosingLocation.RemoveListener(declareSelectors);
        CombatStateManager.OnActivityChangeToChoosingTertiary.RemoveListener(declareSelectors);

        CombatStateManager.OnActivityChangeToFinished.RemoveListener(declareSelectors);

        CombatStateManager.OnTurnChangeToWon.RemoveListener(declareSelectors);
        CombatStateManager.OnTurnChangeToWon.RemoveListener(destroyPressEPrompt);

        HeartBeatManager.FastHeartBeat.RemoveListener(moveCurrentSelector);

        CombatUIModule.OnHideCombatUI.RemoveListener(hideCurrentHoverUI);

        CombatStateManager.AfterCombatantsSpawn.RemoveListener(movePlayerCursorToPlayerCharacter);

        CombatActionOrderRow.OnPointerEnterCombatActionOrderRow.RemoveListener(hidePressEPrompt);
        CombatActionOrderRow.OnPointerExitCombatActionOrderRow.RemoveListener(showPressEPrompt);

        CombatStateManager.OnActivityChangeToChoosingActor.RemoveListener(resetCurrentSelector);
    }

    private void setFirstSelectorVisibility()
    {
        // SelectorFactory.playerCursor.getSelectorObject().SetActive(CombatStateManager.whoseTurn == WhoseTurn.Player);
    }

	public static SelectorManager getInstance()
	{
		return instance;
	}

    public static bool hasCurrentAbilityManager()
    {
        return currentAbilityManager != null;
    }

    public static bool hasCurrentlyVisibleAbilityManager()
    {
        return currentAbilityManager != null && currentAbilityManager.enabled;
    }

	public static Selector getCurrentSelector()
	{
		return currentSelector;
	}

	public static GridCoords getCurrentSelectorCoords()
	{
		return currentSelector.getCoords();
	}

    public static void backOutOfAbilityMenu()
    {
        setCurrentSelector(SelectorFactory.playerCursor, declareSelector: false);

        currentSelector.setToColor();

        currentAbilityManager.enableAbilityButtonCanvas();
        PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingAbility);

        DamagePreviewManager.wipeAllDamagePreviews();

        displayCurrentHoverUI();
    }

    public static void backOutOfTertiaryLocationSelection()
    {
        currentSelector.setToColor();

        CombatAction loadedCombatAction = currentAbilityManager.getCurrentlySelectedAction();

        currentSelector = loadedCombatAction.selector;

        if (loadedCombatAction.resetCoordsOnBackOutOfTertiary)
        {
            currentSelector.setToStartLocation();
        }
        else
        {
            currentSelector.setToLocation(loadedCombatAction.getTargetCoords());
        }
        
        PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingLocation);

        displayCurrentHoverUI();
    }

	public static void deselectAlly()
	{
		currentAbilityManager.disableAbilityButtonCanvas();
		PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingActor);

		resetCurrentSelector();
	}

	public static void displayCurrentHoverUI()
	{
        if(PlayerStateManager.currentActivity == CurrentActivity.InEscapeMenu)
        {
            return;
        }

		if (!currentSelector.singleTile() ||
			(!TutorialFlags.getFlag(TutorialSequenceList.combatTutorialSeenFlag) &&
			PlayerStateManager.currentActivity != CurrentActivity.InTutorialSequence))
		{
			instance.hoverPanelPopUpButton.destroyPopUp();
			return;
		}

        instance.hoverPanelPopUpButton.spawnPopUp();
	}

    public static void hideCurrentHoverUI()
    {
        instance.hoverPanelPopUpButton.destroyPopUp();
    }

    public static void prewarmHoverUI()
    {
        if(instance == null)
        {
            return;
        }

        instance.hoverPanelPopUpButton.prewarm();
    }

	public static void createPressEPrompt()
	{
		destroyPressEPrompt();

		if (!CombatGrid.tryGetCombatantAt(getCurrentSelectorCoords(), out Combatant target) || target.stats.isDead ||
            CombatActionManager.actorAlreadyHasCombatAction(getCurrentSelectorCoords()) ||
			(CombatGrid.positionIsOnAlliedSide(getCurrentSelectorCoords()) && CombatActionManager.finishedChoosingPartyMemberCombatActions()))
		{
			return;
		}

		//the prompt sits over the primary, the GameObject that carries the health bar
		Combatant primary = target.primary;

		if (primary != null && currentSelector.singleTile() && GameObjectUtil.tagMatchesCriteria(target.gameObject, selectableAllyTagCriteria))
		{
			if (PlayerStateManager.currentActivity == CurrentActivity.ChoosingActor)
			{
				instance.pressEPrompt = Instantiate(Resources.Load<GameObject>(PrefabNames.combatSelectPrompt), primary.promptParent);
			}
		}

	}

	public static void destroyPressEPrompt()
	{
		if (instance != null && instance.pressEPrompt != null)
		{
			Destroy(instance.pressEPrompt);
			instance.pressEPrompt = null;
		}
	}

    private static void hidePressEPrompt()
    {
		if (instance != null && instance.pressEPrompt != null)
		{
			instance.pressEPrompt.SetActive(false);
		}
    }

    private static void showPressEPrompt()
    {
		if (instance != null && instance.pressEPrompt != null)
		{
			instance.pressEPrompt.SetActive(true);
		}
    }

	public static void deactivateCombatantInfoUIHoverPanel()
	{
		instance.hoverPanelPopUpButton.destroyPopUp();
	}

	public static void handleChoosingLocation()
	{
		if (instance == null || isMoving)
		{
			return;
		}

		CombatAction loadedCombatAction = getActionBeingTargeted();

        if(!loadedCombatAction.selectorIsValid(currentSelector) || !queueTargetedAction(loadedCombatAction))
        {
            return;
        }

        AudioManager.playChooseActorAbilityLocationSFX();

        //the activity is still ChoosingLocation, so it isn't set again. Doing that would disable and re-enable the input
        //action that called this in the middle of its own callback
        if(FollowUpTargeting.isActive)
        {
            beginTargeting(FollowUpTargeting.currentAction);
            return;
        }

        if(CombatStateManager.shouldMoveToFinished())
        {
            PlayerStateManager.setCurrentActivity(CurrentActivity.Finished);
        }

        PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingActor);
        DamagePreviewManager.wipeAllDamagePreviews();

        displayCurrentHoverUI();
	}

    private static bool queueTargetedAction(CombatAction action)
    {
        if(FollowUpTargeting.isActive)
        {
            PlayerCombatActionManager.queueFollowUpAction(currentSelector, action);
            return true;
        }

        return PlayerCombatActionManager.queueCombatAction(SelectorFactory.playerCursor, currentSelector, action);
    }

    //the follow up the player is choosing a location for, or the action selected in the ability menu when there isn't one
    public static CombatAction getActionBeingTargeted()
    {
        if(FollowUpTargeting.isActive)
        {
            return FollowUpTargeting.currentAction;
        }

        AbilityMenuManager abilityMenuManager = currentAbilityManager != null ? currentAbilityManager : AbilityMenuManager.getInstance();

        return abilityMenuManager != null ? abilityMenuManager.getCurrentlySelectedAction() : null;
    }

    //gives the action a new selector for the player to move, placed at coords or at the action's usual starting position.
    //The action's actor has to be set first, since setting it clears the selector
    public static void beginTargeting(CombatAction action, GridCoords? coords = null)
    {
        action.resetSelector();

        currentSelector = action.selector;
        currentSelector.selfTargeting = action.selfTargeting;

        if(coords.HasValue)
        {
            currentSelector.setToLocation(coords.Value);
        } else
        {
            setToStartingPosition(action);
        }

        AbilityMenuManager abilityMenuManager = AbilityMenuManager.getInstance();

        if(abilityMenuManager != null && abilityMenuManager.descriptionPanelSlot != null)
        {
            abilityMenuManager.descriptionPanelSlot.revertToPrimaryDescribable();
            abilityMenuManager.descriptionPanelSlot.setPrimaryDescribable(action);
        }

        updateAllDamagePreviews();

        displayCurrentHoverUI();

        declareSelectors();
    }

    private static void setToStartingPosition(CombatAction action)
    {
        Selector selector = action.selector;

        if (action.selfTargeting)
        {
            selector.setToLocation(SelectorFactory.playerCursor.getCoords());
            return;
        }

        if (action.targetsAllySection)
        {
            if (action.rangeTemplate == SelectorTemplate.BoxThree)
            {
                selector.setToLocation(Range.getRangeAllyStartingPosition(action.rangeTemplate));
            }
            else
            {
                selector.setToLocation(SelectorFactory.playerCursor.getCoords());
            }

            return;
        }

        if (action.rangeTemplate == SelectorTemplate.BoxThree)
        {
            selector.setToStartLocation();
            return;
        }

        if (CombatGrid.enemyHasMandatoryTarget(out Stats mandatoryTarget) &&
            !selector.hasAtLeastOneMandatoryTarget() &&
            selector.singleTile())
        {
            GridCoords mandatoryTargetCoords = mandatoryTarget.positions.Count > 0 ? mandatoryTarget.positions[0] : GridCoords.getDefaultCoords();

            selector.setToClosestLegalLocation(new GridCoords(mandatoryTargetCoords.row, mandatoryTargetCoords.col));
            return;
        }

        List<Stats> allAliveEnemies = CombatGrid.getAllAliveEnemyCombatants();

        Stats closestTarget = allAliveEnemies[allAliveEnemies.Count - 1];

        if (closestTarget.positions.Count > 0)
        {
            selector.setToClosestLegalLocation(closestTarget.positions[0]);
        }
    }

    //goes back to the previous location chosen for a chain of follow ups, or to the ability menu when there isn't one
    public static void backOutOfLocationSelection()
    {
        if(!FollowUpTargeting.isActive)
        {
            backOutOfAbilityMenu();
            return;
        }

        CombatAction previous = FollowUpTargeting.currentAction.previousAction;
        GridCoords previousCoords = previous.selector.getCoords();

        //the targeting is only moved back afterwards, as it's how the manager knows which follow ups were never queued
        if(previous.previousAction == null)
        {
            PlayerCombatActionManager.removeLastCombatActionFromPlayerCombatActionQueue();
        } else
        {
            PlayerCombatActionManager.unqueueFollowUpAction(previous);
        }

        FollowUpTargeting.moveToPrevious();

        beginTargeting(previous, previousCoords);
    }

	public static void handleChoosingTertiary()
	{
		if (instance == null || isMoving)
		{
			return;
		}

		CombatAction loadedCombatAction = currentAbilityManager.getCurrentlySelectedAction();

		if (loadedCombatAction.tertiaryCoordsRequiresEmptySpace() && 
            CombatGrid.combatantExistsAtCoords(currentSelector.getCoords()))
		{
            AudioManager.playCannotChooseActorAbilityLocationSFX();
			return;
		}

		loadedCombatAction.setTertiaryCoords(currentSelector.getCoords());

		if (loadedCombatAction.tertiaryCoordsRequiresEmptySpace())
		{
			if (!currentSelector.hasAtLeastOneTarget(allyAndEnemyTagCriteria))
			{
				currentSelector.setToColor();

				instance.finishChoosingTertiary(loadedCombatAction);
			}
		}
		else
		{
			if (currentSelector.hasAtLeastOneTarget(enemyTagCriteria))
			{
				currentSelector.setToColor();

				instance.finishChoosingTertiary(loadedCombatAction);
			}
		}

		PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingActor);
	}

	public void finishChoosingTertiary(CombatAction loadedCombatAction)
	{
        if (loadedCombatAction.requiresAnAction)
        {
            playerCombatActionManager.queueCombatActionWithTertiary(SelectorFactory.playerCursor, currentSelector, loadedCombatAction);

            currentSelector.setToLocation(loadedCombatAction.actorCoords);
        }
        else
        {
            CombatActionManager.runCombatAction(loadedCombatAction);
        }

        AudioManager.playChooseActorAbilityLocationSFX();

		PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingActor);

		DamagePreviewManager.wipeAllDamagePreviews();
	}

	public static void handleAllySelection()
	{
		//the shared menu is never null, so enemies and reposition placeholders have to be turned away here
		if (!SelectionInfo.selectedAllyCanAct(currentSelector.getCoords()) ||
            !CombatGrid.tryGetCombatantAt(currentSelector.getCoords(), out Combatant currentTarget) ||
            !(currentTarget.stats is AllyStats) ||
            RepositionChainLookup.isPlaceholder(currentTarget.stats))
		{
			return;
		}

		currentAbilityManager = AbilityMenuManager.getShared();

		if (currentAbilityManager != null && !currentAbilityManager.enabled)
		{
			currentAbilityManager.showFor(currentTarget.stats);

			PlayerStateManager.setCurrentActivity(CurrentActivity.ChoosingAbility);
		}
	}

	public static void moveCurrentSelector()
	{
        moveCurrentSelector(0);
    }

	public static void moveCurrentSelector(int heartBeatRow)
	{

        switch(PlayerStateManager.currentActivity)
        {
            case CurrentActivity.InTutorialSequence:
            
                if(!TutorialSequence.currentTutorialSequence.getCurrentTutorialSequenceStep().allowsMovementKeys)
                {
                    return;
                }

                break;
            case CurrentActivity.ChoosingActor:
			case CurrentActivity.ChoosingLocation:
			case CurrentActivity.ChoosingTertiary:
                break;
            default:
                return;
        }

        if(InspectNode.inspecting || CombatStateManager.whoseTurn != WhoseTurn.Player)
        {
            return;
        }

        if(heartBeatCount < heartBeatsToWait && !InputReader.isHeld(KeyBindingList.jumpMoveKey))
        {
            heartBeatCount++;
            return;
        }

        if(!KeyBindingList.movementKeyPressed() || 
            KeyPressManager.handlingSecondaryKeyPress ||
            currentSelector.selfTargeting)
        {
            heartBeatCount = heartBeatsToWait;
            return;
        }

        heartBeatCount = 0;
        isMoving = true;

		if (InputReader.isHeld(KeyBindingList.jumpMoveKey) &&
			// currentSelector.singleTile() &&
			CombatStateManager.snappingToTargetDuringReposition())
		{
			moveCurrentSelectorToNextSingleTileTarget();

			displayCurrentHoverUI();
            KeyPressManager.handlingSecondaryKeyPress = true;
			return;
		}

		bool moved = false;

		if (isMoving)
		{

			if (InputReader.isHeld(KeyBindingList.moveNorthKey) && canMoveUp())
			{
				currentSelector.setToLocation(new GridCoords(currentSelector.currentRow - 1, currentSelector.currentCol));
				moved = true;

			}
			else if (InputReader.isHeld(KeyBindingList.moveSouthKey) && canMoveDown())
			{
				currentSelector.setToLocation(new GridCoords(currentSelector.currentRow + 1, currentSelector.currentCol));
				moved = true;

			}
			else if (InputReader.isHeld(KeyBindingList.moveWestKey) && canMoveLeft())
			{
				currentSelector.setToLocation(new GridCoords(currentSelector.currentRow, currentSelector.currentCol - 1));
				moved = true;

			}
			else if (InputReader.isHeld(KeyBindingList.moveEastKey) && canMoveRight())
			{
				currentSelector.setToLocation(new GridCoords(currentSelector.currentRow, currentSelector.currentCol + 1));
				moved = true;
			}

			if (moved)
			{
				destroyPressEPrompt();
			}
		}

        isMoving = false;

		if (moved)
		{
            AudioManager.playSelectorMovedSFX();

            declareSelectors();

            if(PlayerStateManager.currentActivity == CurrentActivity.ChoosingActor)
            {
                createPressEPrompt();
            }
		}
	}

    private static bool declareSelectorsQueued = false;

    // Selector declaration is batched to the end of the frame. A single state change can trigger
    // this many times over, so only the first call queues the coroutine; the rest fall out here.
    public static void declareSelectors()
    {
        if(declareSelectorsQueued)
        {
            return;
        }

        if(instance == null || !instance.isActiveAndEnabled)
        {
            declareSelectorsNow();
            return;
        }

        declareSelectorsQueued = true;
        instance.StartCoroutine(declareSelectorsAtEndOfFrame());
    }

    private static IEnumerator declareSelectorsAtEndOfFrame()
    {
        yield return new WaitForEndOfFrame();

        try
        {
            declareSelectorsNow();
        }
        finally
        {
            declareSelectorsQueued = false;
        }
    }

    private static void declareSelectorsNow()
    {
        CombatHoverTileManager.hideAllTiles();
        List<Selector> visibleSelectors = new List<Selector>();

        if(CombatStateManager.whoseTurn != WhoseTurn.Player)
        {
            SelectorMoved.Invoke(new List<Selector>());
            return;
        }

        visibleSelectors.Add(SelectorFactory.playerCursor);

        switch(PlayerStateManager.currentActivity)
        {
            case CurrentActivity.ChoosingAbility:
            case CurrentActivity.ChoosingLocation:
                if(AbilityMenuManager.getInstance() != null && 
                    AbilityMenuManager.getInstance().getCurrentlySelectedAction() != null && 
                    AbilityMenuManager.getInstance().getCurrentlySelectedAction().selector != null)
                {
                    Selector abilitySelector = AbilityMenuManager.getSelectorToShowWhileChoosingAbility();
                    if(abilitySelector != null)
                    {
                        visibleSelectors.Add(abilitySelector);
                    }
                }

                foreach(CombatAction previousPick in FollowUpTargeting.previousPicks)
                {
                    Selector previousSelector = previousPick.selector.clone();
                    previousSelector.alwaysRed = true;

                    visibleSelectors.Add(previousSelector);
                }
                break;
            case CurrentActivity.ChoosingTertiary:

                CombatAction currentAction = AbilityMenuManager.getInstance().getCurrentlySelectedAction();

                Selector oldSelector = currentAction.selector.clone();

                oldSelector.setToLocation(currentAction.getSecondaryCoords(), declareSelectors: false);
                oldSelector.alwaysRed = true;

                visibleSelectors.Add(oldSelector);
                break;
            default:
                break;
        }

        if(currentSelector != SelectorFactory.playerCursor)
        {
            visibleSelectors.Add(currentSelector);
        }

        visibleSelectors.AddRange(CombatHoverTileManager.getAllHoverSelectors());

        SelectorMoved.Invoke(visibleSelectors);
        updateAllDamagePreviews();
        displayCurrentHoverUI();
    }

	public static void moveCurrentSelectorToNextSingleTileTarget()
	{
		if (isMoving)
		{
			GridCoords targetPosition = GridCoords.getDefaultCoords();
            bool onAllySide = CombatGrid.positionIsOnAlliedSide(currentSelector.getCoords());

			if (InputReader.isHeld(KeyBindingList.moveWestKey))
			{
                if(onAllySide)
                {
				    targetPosition = CombatGrid.getPreviousAllyToJumpSelectorTo(currentSelector.getFirstCombatantCoords());
                } else
                {
				    targetPosition = CombatGrid.getPreviousEnemyToJumpSelectorTo(currentSelector.getFirstCombatantCoords());
                }
			}
			else if (InputReader.isHeld(KeyBindingList.moveEastKey))
			{
                if(onAllySide)
                {
				    targetPosition = CombatGrid.getNextAllyToJumpSelectorTo(currentSelector.getFirstCombatantCoords());
                } else
                {
				    targetPosition = CombatGrid.getNextEnemyToJumpSelectorTo(currentSelector.getFirstCombatantCoords());
                }
			}
			else if((InputReader.isHeld(KeyBindingList.moveNorthKey) || InputReader.isHeld(KeyBindingList.moveSouthKey)) && 
                    canJumpBetweenAllyEnemySections())
			{
                if(onAllySide)
                {
				    targetPosition = CombatGrid.getNextEnemyToJumpSelectorTo(new GridCoords(0,0));
                } else
                {
				    targetPosition = CombatGrid.getNextAllyToJumpSelectorTo(new GridCoords(3,0));
                }
			}

			if (!targetPosition.Equals(GridCoords.getDefaultCoords()))
			{
				destroyPressEPrompt();

				currentSelector.setToLocation(targetPosition);

                AudioManager.playSelectorMovedSFX();

                declareSelectors();
			}
		}

        isMoving = false;
	}

    public static bool canJumpBetweenAllyEnemySections()
    {
        switch(PlayerStateManager.currentActivity)
        {
            case CurrentActivity.ChoosingActor:
                return true;
            // case CurrentActivity.ChoosingLocation:
            //     AbilityMenuManager abilityMenuManager = AbilityMenuManager.getInstance();
            //     return abilityMenuManager != null && abilityMenuManager.getCurrentlySelectedAction() != null && 
            default: 
                return false;
        }
    }

    public static void movePlayerCursorToPlayerCharacter()
    {
        SelectorFactory.playerCursor.setToLocation(PartyManager.getPlayerStats().positions[0]);
    }

    public static void updateAllDamagePreviews()
    {
        DamagePreviewManager.wipeAllDamagePreviews();

        if (PlayerStateManager.currentActivity == CurrentActivity.ChoosingLocation && AbilityMenuManager.getInstance() != null)
        {
            DamagePreviewManager.UpdateDamagePreviews.Invoke(getActionBeingTargeted());

            Selector hoverSelector = CombatHoverTileManager.getHoverSelector();

            if(hoverSelector != null)
            {
                CombatAction actionClone = getActionBeingTargeted().clone();
                actionClone.selector = hoverSelector;

                DamagePreviewManager.UpdateDamagePreviews.Invoke(actionClone);
            }
        } 
    }

	private static bool canMoveUp()
	{
		if (currentSelector.upperBounds > 0 && currentSelector.onEnemySide())
		{
			return true;
		}

		if (currentSelector.upperBounds > 4 && currentSelector.onAllySide())
		{
			return true;
		}

		if (currentSelector.upperBounds > 0 && currentSelector.onAllySide() &&
			PlayerStateManager.currentActivity == CurrentActivity.ChoosingActor)
		{
			return true;
		}

		return false;
	}

	private static bool canMoveDown()
	{
		if (currentSelector.lowerBounds < 3 && currentSelector.onEnemySide())
		{
			return true;
		}

		if (currentSelector.lowerBounds < CombatGrid.rowLowerBounds && currentSelector.onAllySide())
		{
			return true;
		}

		if (currentSelector.lowerBounds < CombatGrid.rowLowerBounds && currentSelector.onEnemySide() &&
			PlayerStateManager.currentActivity == CurrentActivity.ChoosingActor)
		{
			return true;
		}

		return false;
	}

	private static bool canMoveLeft()
	{
		return currentSelector.leftBounds > 0;
	}

	private static  bool canMoveRight()
	{
		return currentSelector.rightBounds < CombatGrid.colRightBounds;
	}

	public static GridCoords findLegalCoordsContainingMandatoryTarget(Selector selector, Stats mandatoryTarget)
	{
		GridCoords targetCoords = mandatoryTarget.positions.Count > 0 ? mandatoryTarget.positions[0] : GridCoords.getDefaultCoords();
		return findLegalCoordsContainingMandatoryTarget(selector, targetCoords);
	}

	//only use after already placing the selector at the target's position and then want to adjust it to be inside the combat zone
	public static GridCoords findLegalCoordsContainingMandatoryTarget(Selector selector, GridCoords mandatoryPosition)
	{
		Selector cloneSelector = selector.clone();
		cloneSelector.setToLocation(mandatoryPosition.clone(), declareSelectors: false);

		if (cloneSelector.allTilesAreLegal() && cloneSelector.containsTarget(mandatoryPosition))
		{
			return new GridCoords(cloneSelector.currentRow, cloneSelector.currentCol);
		}

		cloneSelector = selector.clone();

		for (int rowIndex = 0; rowIndex <= CombatGrid.rowLowerBounds; rowIndex++)
		{
			for (int colIndex = 0; colIndex <= CombatGrid.colRightBounds; colIndex++)
			{
				cloneSelector.setToLocation(new GridCoords(rowIndex, colIndex), declareSelectors: false);

				if (cloneSelector.allTilesAreLegal() && cloneSelector.containsTarget(mandatoryPosition))
				{
					return new GridCoords(cloneSelector.currentRow, cloneSelector.currentCol);
				}
			}
		}

		Debug.LogError("Could not find legal coords containing mandatory target.");

		if (CombatGrid.positionIsOnEnemySide(mandatoryPosition))
		{
			return new GridCoords(2, 2);
		}
		else
		{
			return new GridCoords(6, 2);
		}
	}

	public static void setCurrentSelector(Selector newSelector, bool declareSelector = true)
	{
		currentSelector = newSelector;

        if(declareSelector)
        {
            declareSelectors();
        }
	}

	public static void resetCurrentSelector()
	{
		setCurrentSelector(SelectorFactory.playerCursor);
	}

    [RuntimeInitializeOnLoadMethod]
    private static void instantiateSelectorManager()
    {
        currentAbilityManager = null;
        currentSelector = null;
        instance = null;
        isMoving = false;
        heartBeatCount = 0;
        declareSelectorsQueued = false;
    }
}

public static class SelectionInfo
{
	public static bool selectionIsAlly(GridCoords coords)
	{
		return CombatGrid.tryGetCombatantAt(coords, out Combatant target) &&
                GameObjectUtil.tagMatchesCriteria(target.gameObject, SelectorManager.allyTagCriteria);
	}

	public static bool selectionIsPartyMember(GridCoords coords)
	{
		return CombatGrid.tryGetCombatantAt(coords, out Combatant target) &&
                GameObjectUtil.tagMatchesCriteria(target.gameObject, new string[] { LayerAndTagManager.playerTag });
	}

	public static bool selectedAllyCanAct(GridCoords coords)
	{
		return CombatGrid.tryGetCombatantAt(coords, out Combatant actor) &&
                actor.stats.isAlive &&
                !PlayerCombatActionManager.actorHasActionsInQueue(actor.stats)
                && PlayerCombatActionCounterManager.playerHasActionsLeft();
	}

}