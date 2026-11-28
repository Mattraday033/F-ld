using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using System.Linq;
using UnityEngine.Events;

[System.Serializable]
public class SaveHandler : ScreenManager, IEscapable
{
    public readonly static UnityEvent<IDescribable> OnSaveCreated = new UnityEvent<IDescribable>();
    public readonly static UnityEvent<IDescribable> OnSaveDeleted = new UnityEvent<IDescribable>();

	private static Dictionary<string, SaveBlueprint> saveGameList;

    public const int saveNameCharacterLimit = 20;

	public const string autoSave1Name = "Autosave 1";
    public const string autoSave2Name = "Autosave 2";
    public const string autoSave3Name = "Autosave 3";
	public const string quickSaveName = "Quicksave";
	private const float quickSaveCooldownSeconds = 5f;

	public const string cleanSlateSaveName = "cleanSlateSave";

    public TMP_InputField saveNameField;
    public Button saveButton;
    public BinaryPanelPopUpButton overwriteButton;

    public GameObject redCloseButton;

    public SaveBlueprint currentSaveFile;

	private static SaveHandler instance;

	private static bool quickSaveOnCooldown;

	private static void deselectCurrentGameObject(IDescribable blueprint)
	{
		if (EventSystem.current != null)
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
	}

	public static SaveHandler getInstance()
	{
		return instance;
	}

	public override void Awake()
	{
		if (instance != null)
		{
			Debug.LogError("Found more than one Save Manager in the scene.");
		}

		instance = this;

		if(PlayerStateManager.inMainMenu())
        {
            OverallUIManager.setCurrentScreenType(this);
        }
        else if (CombatStateManager.inCombat)
		{
            if(CombatStateManager.whoseTurn == WhoseTurn.Lost)
            {
			    OverallUIManager.setCurrentScreenType(this);
			    HealthBarCanvas.disableHealthBarCanvas();
            } else
            {
                TutorialSequenceStepTargetUIObject.createCutOutMask(transform);
            }
		}

        saveButton.gameObject.SetActive(!PlayerStateManager.inMainMenu() && !CombatStateManager.inCombat);

        base.Awake();

        setSaveButtonInteractibility();
	}

    protected override void Start()
    {
        //Empty On Purpose
    }

    private void OnEnable()
    {
        //only the copy that is on screen answers as the save screen, so one that has been hidden gives the name up in OnDisable
        instance = this;
    }

    //the things Awake sets on a copy that was just made, set again for the prebuilt copy each time it is shown
    protected override void prepareToShow()
    {
        //a copy hidden by its canvas is never switched off and on, so OnEnable doesn't do this for it
        instance = this;

        saveButton.gameObject.SetActive(!PlayerStateManager.inMainMenu() && !CombatStateManager.inCombat);

        currentSaveFile = null;
        saveNameField.text = "";

        setSaveButtonInteractibility();
    }

    protected override void cleanUpToHide()
    {
        base.cleanUpToHide();

        deselectSaveNameField();
    }

    //a copy hidden by its canvas stays switched on, so what OnDisable does as the screen goes is done here instead
    protected override void cleanUpToHideByCanvas()
    {
        base.cleanUpToHideByCanvas();

        deselectSaveNameField();

        hideRedCloseButton();

        if (instance == this)
        {
            instance = null;
        }
    }

    //the screen keys check for a selected name field before they open anything, and a hidden one would still count as selected
    private void deselectSaveNameField()
    {
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == saveNameField.gameObject)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

	public static bool saveNameFieldIsSelected()
	{
        bool isSelected = EventSystem.current != null && getInstance() != null &&
				EventSystem.current.currentSelectedGameObject == getInstance().saveNameField.gameObject;

		return isSelected;
	}

	public static bool nameMeetsAutosaveCriteria(string saveName)
	{
		return saveName.Equals(autoSave1Name) ||
			   saveName.Equals(autoSave2Name) ||
			   saveName.Equals(autoSave3Name);
	}

	public static bool cannotSaveInCurrentState()
	{
		return PlayerStateManager.inMainMenu() || CombatStateManager.inCombat;
	}

    public void removeInvalidFileNameCharacter()
    {
        string saveName = saveNameField.text;

        if(saveName.Length == 0)
        {
            return;
        }

        switch(saveName[saveName.Length-1])
        {
            case '<':
            case '>':
            case ':':
            case '"':
            case '/':
            case '\\':
            case '|':
            case '?':
            case '*':
            case '.':
            saveNameField.text = saveNameField.text.Substring(0, saveNameField.text.Length-1);
                break;
            default:
                return;
        }
    }

	public void setSaveButtonInteractibility()
	{
		if (saveNameField.text.Length <= 0 || saveNameIsInvalid(saveNameField.text))
		{
			saveButton.interactable = false;
		}
		else
		{
			saveButton.interactable = true;
		}
	}

    public static bool saveNameIsInvalid(string saveName)
    {
        switch(saveName.ToUpperInvariant())
        {
            case "CON":
            case "PRN":
            case "AUX":
            case "NUL":
            case "COM1":
            case "COM2":
            case "COM3":
            case "COM4":
            case "COM5":
            case "COM6":
            case "COM7":
            case "COM8":
            case "COM9":
            case "COM¹":
            case "COM²":
            case "COM³":
            case "LPT1":
            case "LPT2":
            case "LPT3":
            case "LPT4":
            case "LPT5":
            case "LPT6":
            case "LPT7":
            case "LPT8":
            case "LPT9":
            case "LPT¹":
            case "LPT²":
            case "LPT³":
                return true;
            default:
                return false;
        }
    }

	public void saveButtonPress()
	{
		if(saveNameField.text.Length <= 0 || 
			saveNameField.text.Length > saveNameCharacterLimit || 
            PlayerStateManager.inMainMenu())
		{
			return;
		}
		
        if(saveGameList.ContainsKey(saveNameField.text))
        {
            overwriteButton.spawnPopUp();
        } else
        {
            save(saveNameField.text); 
        }
	}

    public static void acceptInputFieldContents()
	{
        if(instance == null)
        {
            return;
        }

        instance.saveButtonPress();
	}

	private static string determineCurrentAutosaveName()
	{
        if (!saveExists(autoSave1Name))
        {
            return autoSave1Name;
        } else if (!saveExists(autoSave2Name))
		{
			return autoSave2Name;
		} else if (!saveExists(autoSave3Name))
		{
			return autoSave3Name; 
		}

		List<SaveBlueprint> autosaveBlueprints = new List<SaveBlueprint>();

		foreach(KeyValuePair<string, SaveBlueprint> kvp in saveGameList)
		{
			if(kvp.Value.isAutosave())
			{
				autosaveBlueprints.Add(kvp.Value);
			}
		}

        SaveBlueprint oldestAutosave = autosaveBlueprints[0];

		foreach(SaveBlueprint autosaveBlueprint in autosaveBlueprints)
		{
			if(Math.Abs(autosaveBlueprint.getNumber()) < Math.Abs(oldestAutosave.getNumber()))
			{
				oldestAutosave = autosaveBlueprint;
            }
		}

        return oldestAutosave.uniqueName;
	}

    public static void autosave(Transition transition)
    {
        if(transition == null)
        {
            return;
        }

        if(transition.autosaveInPlace)
        {
            autosaveInPlace();
            return;
        }

        if(!transition.allowAutosave)
        {
            return;
        }

        autosave(transition.getPositionOnSaveMultiplier(), transition.playerSpawnDirection.getOpposingFacing());
    }

    //keeps the cell and facing the blueprint takes from the player as they stand
    public static void autosaveInPlace()
    {
        createSave(buildAutosaveBlueprint());
    }

    //autosaves are numbered below zero, so they sort apart from the player's own saves
    private static SaveBlueprint buildAutosaveBlueprint()
    {
		int saveNumber = getHighestSaveNumber() + 1;

        saveNumber *= -1;

		return SaveBlueprint.build(determineCurrentAutosaveName(), saveNumber);
    }

    public static void autosave(Vector3Int cellCoords, Facing facing)
    {
		SaveBlueprint blueprint = buildAutosaveBlueprint();

        Vector3Int currentTransitionCell = MovementManager.getPlayerCell();

        switch(facing)
        {
            case Facing.NorthEast:
                blueprint.playerCell = new Vector3Int(
                                                        currentTransitionCell.x-1,
                                                        currentTransitionCell.y
                                                    );
                break;
            case Facing.NorthWest:
                blueprint.playerCell = new Vector3Int(
                                                        currentTransitionCell.x,
                                                        currentTransitionCell.y-1
                                                    );
                break;
            case Facing.SouthEast:
                blueprint.playerCell = new Vector3Int(
                                                        currentTransitionCell.x,
                                                        currentTransitionCell.y+1
                                                    );
                break;
            default: // SouthWest
                blueprint.playerCell = new Vector3Int(
                                                        currentTransitionCell.x+1,
                                                        currentTransitionCell.y
                                                    );
                break;
        }

        blueprint.playerFacing = (int) facing;

        createSave(blueprint);
    }

	public static SaveBlueprint save(string saveName)
	{
		return save(saveName, false);
	}

	public static SaveBlueprint save(string saveName, bool skipFileCreation)
	{
		int saveNumber;

		if (saveGameList.Count == 0)
		{
			saveNumber = 1;
		}
		else
		{
			saveNumber = getHighestSaveNumber() + 1;
		}

		SaveBlueprint blueprint = SaveBlueprint.build(saveName, saveNumber);

        if(!skipFileCreation)
        {
            createSave(blueprint);
        }

		return blueprint;
	}

	public static int getHighestSaveNumber()
	{
		int saveNumber = 0;

		if (saveGameList.Count == 0)
        {
            saveNumber = 1;
        }
        else
        {
			foreach (KeyValuePair<string, SaveBlueprint> kvp in saveGameList)
			{
				if (kvp.Value.getNumber() > saveNumber)
				{
					saveNumber = kvp.Value.getNumber();
				}
			}
        }

		return saveNumber;
	}

	public static void quickSave()
	{
		if (quickSaveOnCooldown)
		{
			return;
		}

		SaveBlueprint quicksave = save(quickSaveName + " " + getNextQuickSaveNumber());

		NotificationManager.spawnQuickSaveNotification(quicksave);

		//Hosted on the FadeToBlackManager because it survives scene loads; a host destroyed mid-wait
		//would leave the cooldown flag set for the rest of the session.
		FadeToBlackManager cooldownHost = FadeToBlackManager.getInstance();

		if (cooldownHost != null)
		{
			quickSaveOnCooldown = true;
			cooldownHost.StartCoroutine(waitForQuickSaveCooldown());
		}
	}

	private static IEnumerator waitForQuickSaveCooldown()
	{
		yield return new WaitForSecondsRealtime(quickSaveCooldownSeconds);

		quickSaveOnCooldown = false;
	}

	public static int getNextQuickSaveNumber()
	{
		int quickSaveNumber = 1;

		if (saveGameList.Count == 0)
		{
			return quickSaveNumber;
		}
		else
		{
			foreach (KeyValuePair<string, SaveBlueprint> kvp in saveGameList)
			{
				if (kvp.Value.uniqueName.Contains(quickSaveName))
				{
					quickSaveNumber++;
				}
			}
		}

		return quickSaveNumber;
	}

	public static bool saveExists(string saveName)
	{
		return saveGameList.ContainsKey(saveName);
	}

    public static SaveBlueprint getCurrentSave()
	{
        if(instance == null)
        {
            return null;
        }

		return instance.currentSaveFile;
	}
	
	public void setInputFieldToSaveName(TextMeshProUGUI saveNameText)
	{
		saveNameField.text = saveNameText.text;
	}

	public static void createSave(SaveBlueprint blueprint)
	{
		string json = JsonConvert.SerializeObject(blueprint);

		string saveFilePath = PrefabNames.savesFolder + blueprint.saveName + Constants.jsonFileExtension;

		File.WriteAllText(saveFilePath, json);

		if (HeadlessLogger.IsHeadless)
		{
			HeadlessLogger.LogEvent("Save.Written", "name", blueprint.saveName, "type", getSaveTypeForLog(blueprint), "file", saveFilePath);
		}

		createSavedGameList();

        OnSaveCreated.Invoke(blueprint);
	}

	private static string getSaveTypeForLog(SaveBlueprint blueprint)
	{
		if (blueprint.isAutosave())
		{
			return "autosave";
		}

		if (blueprint.saveName.StartsWith(quickSaveName))
		{
			return "quicksave";
		}

		return "manual";
	}

	public static SaveBlueprint getCleanSlateSave()
	{
		return SaveBlueprint.build(Resources.Load<TextAsset>(cleanSlateSaveName));
	}	

	public static void quickLoadTopSave()
	{
		if (saveGameList == null || saveGameList.Count == 0)
		{
			createSavedGameList();
		}

		if(saveGameList.Count == 0)
		{
			return;
		}

    	SaveBlueprint topSave = saveGameList.Values.OrderByDescending(blueprint => blueprint.getNumber()).First();

		new LoadSaveFile(topSave).execute();
	}	

    public static void deleteSaveFile(string saveFileName)
    {
        File.Delete(PrefabNames.savesFolder + saveFileName + Constants.jsonFileExtension);

        OnSaveDeleted.Invoke(saveGameList[saveFileName]);
        
        saveGameList.Remove(saveFileName);
	}
	
	public static List<IDescribable> getSaveGameList()
	{
		List<IDescribable> saveGameBluepreints = new List<IDescribable>();

		if (saveGameList == null)
		{
			createSavedGameList();
		}

		foreach (KeyValuePair<string, SaveBlueprint> kvp in saveGameList)
		{
			saveGameBluepreints.Add(kvp.Value);
		}

		return saveGameBluepreints;
	}

    private static void moveSaveFilesToSaveFolder() // Temporary
    {
        string[] filesInRootFolder = Directory.GetFiles(PrefabNames.rootGameFolder);
    
        foreach(string filePath in filesInRootFolder)
        {
            if (!Json.fileIsJson(filePath))
			{
				continue;
			}

            string[] filePathParts = filePath.Split("/");

            try
            {
                File.Move(filePath, PrefabNames.savesFolder + filePathParts[filePathParts.Length-1]);
            } catch(Exception e)
            {
                
            }
        }
    }

	public static void createSavedGameListSkipInvoke()
	{
        createSavedGameList(true);
    }

	public static void createSavedGameList(bool skipInvokeCall = false) //side effect: will update all saveblueprint.saveName's
	{
        moveSaveFilesToSaveFolder();

		string[] saveFiles = Directory.GetFiles(PrefabNames.savesFolder);
		saveGameList = new Dictionary<string, SaveBlueprint>();

		foreach (string saveFilePath in saveFiles)
		{
			if (!String.Equals(saveFilePath.Split(".")[1], Constants.jsonFileExtensionWithoutPeriod, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			// string[] saveFilePathParts = saveFilePath.Split("/");
			// string saveFileName = saveFilePathParts[saveFilePathParts.Length - 1];

			SaveBlueprint blueprint = Json.getObjectFromJSON<SaveBlueprint>(saveFilePath);

            if(blueprint == null)
            {
                continue;
            }

			// blueprint.saveName = saveFileName.Replace(Constants.jsonFileExtension, ""); 

			if (nameMeetsAutosaveCriteria(blueprint.saveName) && blueprint.saveNumber >= 0)
			{
				blueprint.saveNumber *= -1;
			}
			else if (!nameMeetsAutosaveCriteria(blueprint.saveName))
			{
				blueprint.saveNumber = Math.Abs(blueprint.saveNumber);
			}

			/*
			int blueprintIndex;

			for(blueprintIndex = 0; blueprintIndex < saveGameList.Count; blueprintIndex++)
			{
				SaveBlueprint currentListedBlueprint = (SaveBlueprint) listOfBlueprints[blueprintIndex];

				if(blueprint.getNumber() < currentListedBlueprint.getNumber())
				{
					break;
				}
			}*/

			saveGameList[blueprint.saveName] = blueprint;
		}

        if(!skipInvokeCall)
        {
            OnScreenInteriorUpdate.Invoke();
        }
	}

    public void handleEscapePress()
	{
		if (PlayerStateManager.inMainMenu() && OverallUIManager.UIParentPanel && gameObject)
		{
            AudioManager.playChangeScreenSFX();
            OverallUIManager.UIParentPanel.SetActive(false);

            //the start menu's prebuilt copy is kept for the next time the screen is opened
            if (isPrebuilt)
            {
                PrebuiltScreenManager.hide(this);
            }
            else
            {
                Destroy(gameObject);
            }
		} else if(CombatStateManager.inCombat && CombatStateManager.whoseTurn != WhoseTurn.Lost)
        {
            EscapeStack.removeTopObjectFromStack();
            Destroy(gameObject);
        }
	}

    public override void updateCounter()
    {
        saveNameField.text = "";
        GridRow.OnDescribableToDisplay.Invoke(null);
    }

    public override List<UnityEvent> getUpdateEvents()
    {
        List<UnityEvent> listOfEvents = new List<UnityEvent>();

        listOfEvents.Add(OnScreenInteriorUpdate);

        return listOfEvents;
    }

    public override bool requiresPartyMemberSelectionGrid()
    {
        return false;
    }

    public override DescribableList getDefaultDescribableList()
    {
        return DescribableList.Saves;
    }

    public override void addListeners()
    {
        base.addListeners();
        GridRow.OnDescribableToDisplay.AddListener(setCurrentSaveFile);
    }
    public override void removeListeners()
    {
        base.removeListeners();
        GridRow.OnDescribableToDisplay.RemoveListener(setCurrentSaveFile);
    }

    private void OnDisable()
    {
        hideRedCloseButton();

        if(instance == this)
        {
            instance = null;
        }
    }

    //the start menu's close button belongs to the screen, and goes when it does
    private void hideRedCloseButton()
    {
        if(PlayerStateManager.inMainMenu() && redCloseButton != null)
        {
            redCloseButton.SetActive(false);
        }
    }

    public void setCurrentSaveFile(IDescribable describable)
    {
        if(describable as SaveBlueprint == null)
        {
            return;
        }

        currentSaveFile = describable as SaveBlueprint;
    }
    
    public override KeyCode getExitKeyCode()
    {
        return KeyBindingList.loadScreenKey.getCurrentKeyCode();
    }

    [RuntimeInitializeOnLoadMethod]
    private static void init()
    {
        if(!Directory.Exists(PrefabNames.savesFolder))
        {
            Directory.CreateDirectory(PrefabNames.savesFolder);
        }

        saveGameList = new Dictionary<string, SaveBlueprint>();
        createSavedGameList();
        instance = null;
        quickSaveOnCooldown = false;

        LoadSaveFile.OnLoadResetData.AddListener(createSavedGameListSkipInvoke);
		OnSaveCreated.AddListener(deselectCurrentGameObject);
    }
}
