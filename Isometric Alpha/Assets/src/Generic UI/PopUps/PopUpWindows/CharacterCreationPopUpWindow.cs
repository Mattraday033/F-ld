using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class CharacterCreationPopUpWindow : PopUpWindow
{
    private const string characterSpriteExampleName = "CharGen";

    private static CharacterCreationPopUpWindow instance;

    public TMP_InputField nameField;

    public AllyStats currentStats;

    public Button[] pageButtons;

    public ThreeRingButton plusButton;
    public ThreeRingButton minusButton;

    public int pointsToSpend;
    public int pointsSpent;

    public TextMeshProUGUI pointsToSpendDisplay;
    public TextMeshProUGUI statPageTitle;
    public TextMeshProUGUI statAmount;

    public TextMeshProUGUI statCombatDescription;
    public TextMeshProUGUI statDialogueDescription;
    public TextMeshProUGUI statMobilityDescription;

    public SlotIconHover statIcon;

    public PrimaryStat currentPrimaryStatPage = PrimaryStat.Strength;

    public PrimaryStatsPanel primaryStatsPanel;


    public Image portraitImage;

    public CharGenDescriptionPanel starPanel;

    public Canvas windowCanvas;

    [RuntimeInitializeOnLoadMethod]
    private static void intitializeCharacterCreationWindow()
    {
        instance = null;
    }


    public static CharacterCreationPopUpWindow getInstanceCC()
    {
        return instance;
    }

    public static bool inNameInputField()
    {
        return EventSystem.current != null && getInstanceCC() != null &&
                EventSystem.current.currentSelectedGameObject == getInstanceCC().nameField.gameObject;
    }

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Duplicate instances of CharacterCreationPopUpWindow exist erroneously");
        }

        instance = this;

        currentStats = new AllyStats("", 1, 1, 1, 1);
        pointsToSpend = 1;

        populate();
        AudioManager.playChangeScreenSFX();

        HeadlessLogger.LogEvent("CharacterCreation.Opened");
    }

    private void Start()
    {
        updateExampleColorSchema();
    }

    // void Update()
    // {
    //     KeyPressManager.updateKeyBools();
    // }

    //The settings (Esc) and accept-input (Return) keys leave the name field; the MainMenu actions call this.
    //Returns whether the field was focused.
    public static bool deselectNameFieldFromKey()
    {
        if (KeyPressManager.handlingPrimaryKeyPress || !inNameInputField())
        {
            return false;
        }

        KeyPressManager.handlingPrimaryKeyPress = true;
        EventSystem.current.SetSelectedGameObject(null);

        return true;
    }

    public void selectNameField()
    {
        EventSystem.current.SetSelectedGameObject(nameField.gameObject);
    }

    public void setPage(int primaryStat)
    {
        currentPrimaryStatPage = (PrimaryStat) primaryStat;

        populate();
    }

    public void incrementStat()
    {
        pointsToSpend--;
        pointsSpent++;

        switch (currentPrimaryStatPage)
        {
            case PrimaryStat.Strength:
                currentStats.strength = currentStats.totalStrength + 1;
                break;
            case PrimaryStat.Dexterity:
                currentStats.dexterity = currentStats.totalDexterity + 1;
                break;
            case PrimaryStat.Wisdom:
                currentStats.wisdom = currentStats.totalWisdom + 1;
                break;
            default:
                currentStats.charisma = currentStats.totalCharisma + 1;
                break;
        }

        populate();

        HeadlessLogger.LogEvent("CharacterCreation.StatIncreased", "stat", currentPrimaryStatPage, "pointsLeft", pointsToSpend);
    }

    public void decrementStat()
    {
        pointsToSpend++;
        pointsSpent--;

        switch (currentPrimaryStatPage)
        {
            case PrimaryStat.Strength:
                currentStats.strength = currentStats.totalStrength - 1;
                break;
            case PrimaryStat.Dexterity:
                currentStats.dexterity = currentStats.totalDexterity - 1;
                break;
            case PrimaryStat.Wisdom:
                currentStats.wisdom = currentStats.totalWisdom - 1;
                break;
            default:
                currentStats.charisma = currentStats.totalCharisma - 1;
                break;
        }

        populate();
    }

    public void setAcceptButtonInteractability()
    {
        if (pointsToSpend == 0)
        {
            acceptButton.interactable = true;
        }
        else
        {
            acceptButton.interactable = false;
        }
    }

    public void populate()
    {
        setAcceptButtonInteractability();

        setInteractability();

        pointsToSpendDisplay.text = "" + pointsToSpend;

        statPageTitle.text = currentPrimaryStatPage.ToString() + ":";
        statAmount.text = "" + getStatAmount();

        showPageDetails();

        statIcon.setHoverMessage(currentPrimaryStatPage.ToString(), HoverMessageList.getMessage(currentPrimaryStatPage.ToString()));
        statIcon.iconImage.sprite = IconSpriteList.getSprite(currentPrimaryStatPage.getIcon());

        primaryStatsPanel.updateStatsPanel(currentStats);

        starPanel.spawnStars(currentPrimaryStatPage);
    }

    public void showPageDetails()
    {
        statCombatDescription.text = currentPrimaryStatPage.getPrimaryStatCharGenCombatDescription();
        statDialogueDescription.text = currentPrimaryStatPage.getPrimaryStatCharGenDialogueDescription();
        statMobilityDescription.text = currentPrimaryStatPage.getPrimaryStatCharGenMobilityDescription();
    }

    public void setInteractability()
    {
        setPageButtonInteractability();

        setPlusMinusButtonInteractability();
    }

    public void setPageButtonInteractability()
    {
        for(int i = 0; i < pageButtons.Length; i++)
        {
            pageButtons[i].interactable = i != (int) currentPrimaryStatPage;
        }
    }

    public void setPlusMinusButtonInteractability()
    {
        plusButton.interactable = pointsToSpend > 0;

        minusButton.interactable = getStatAmount() > 1;
    }

    public int getStatAmount()
    {
        int[] statsAsArray = currentStats.statsAsArray;

        return statsAsArray[(int) currentPrimaryStatPage];
    }

    private const float newGameFadeOutDuration = 6f;
    private bool isFadingToMonologue;

    public override void acceptButtonPress()
    {
        newGameSetCharacterNameAndStats();
    }

    private void newGameSetCharacterNameAndStats()
    {
        if (isFadingToMonologue)
        {
            return;
        }

        isFadingToMonologue = true;

        HeadlessLogger.LogEvent("CharacterCreation.Accepted", "name", nameField.text, "pointsLeft", pointsToSpend);

        StartCoroutine(fadeOutThenStartMonologue());
    }

    private IEnumerator fadeOutThenStartMonologue()
    {
        // if(Application.isEditor)
        // {
        //     applyCharacterChoicesAndStartMonologue();
        //     yield break;
        // }

        FadeToBlackManager.StopFade(FadeType.Screen);
        FadeToBlackManager.StopFade(FadeType.Music);

        FadeToBlackTransition fadeOut = new(skipFadeIn: true);
        fadeOut.fadeTime = 4.5f;
        FadeToBlackManager.createFade(fadeOut);

        AudioManager.setMusicSourceVolume(0f);

        AudioManager.playGongSFX();

        yield return null;

        hideWindow();

        yield return new WaitForSeconds(5.5f);

        applyCharacterChoicesAndStartMonologue();
    }

    private void applyCharacterChoicesAndStartMonologue()
    {
        string name = nameField.text;

        if (name.Equals(""))
        {
            name = SaveDefaultValues.defaultPlayerName;
        }

        PartyMember player = new PartyMember(new AllyStats(name + PartyManager.playerMarker, currentStats.totalStrength, currentStats.totalDexterity, currentStats.totalWisdom, currentStats.totalCharisma));
        player.canJoinParty = true;
        player.stats.combatActionArray = new CombatActionArray(player.stats, getStartingActions(player.stats));

        PartyManager.resetPartyMembers();
        PartyManager.addPlayerStatsToDict(player.stats);

        SaveBlueprint cleanSaveBlueprint = SaveHandler.getCleanSlateSave();
        cleanSaveBlueprint.playerPortraitName = HumanAppearanceOptionList.portraitSpriteNameList[portraitNameIndex];
        cleanSaveBlueprint.playerColorWrapper = new ColorWrapper(cleanSaveBlueprint.playerPortraitName, getChosenColorSchema());
        cleanSaveBlueprint.partyMemberStats = new StatsWrapper[]{ new StatsWrapper(player)};

        Dictionary<string, bool> startingFlags = new Dictionary<string, bool>();
        startingFlags[Flags.getStatTutorialFlag(player.stats)] = true;
        cleanSaveBlueprint.currentFlags = JsonConvert.SerializeObject(startingFlags, Formatting.Indented);

        LoadSaveFile loadSaveFile = new LoadSaveFile(cleanSaveBlueprint, CurrentActivity.InDialogue, showMonologueFirst: true);

        HeadlessLogger.LogEvent("NewGame.Started", "player", name);

        loadSaveFile.execute();
    }

    public static CombatAction[] getStartingActions(AllyStats stats)
    {
        PrimaryStat chosenStat = stats.highestPrimaryStats[0];

        switch (chosenStat)
        {
            case PrimaryStat.Strength:
                return Strength.getStartingActions(stats);
            case PrimaryStat.Dexterity:
                return Dexterity.getStartingActions(stats);
            case PrimaryStat.Wisdom:
                return Wisdom.getStartingActions(stats);
            case PrimaryStat.Charisma:
                return Charisma.getStartingActions(stats);
            default:
                return new CombatAction[] { new FistAttack(stats), null, null, null, null, null, null, null, null, null, null, null };
        }
    }
    public override void handleEscapePress()
    {
        AudioManager.playChangeScreenSFX();
        destroyWindow();
    }

    public override void closeButtonPress()
    {
        base.closeButtonPress();
        StartingMenuManager.getInstance().revertToMainMenu();
    }

    public void removeInvalidNameCharacters()
    {
        string characterName = nameField.text;

        if(characterName.Length == 0)
        {
            return;
        }

        switch(characterName[characterName.Length-1])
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
            case ',':
            case '1':
            case '2':
            case '3':
            case '4':
            case '5':
            case '6':
            case '7':
            case '8':
            case '9':
            case '0':
            case '!':
            case '@':
            case '#':
            case '$':
            case '%':
            case '^':
            case '&':
            case '(':
            case ')':
            case '-':
            case '_':
            case '+':
            case '=':
            case '{':
            case '}':
            case '[':
            case ']':
            case ';':
            case '\'':
            nameField.text = nameField.text.Substring(0, nameField.text.Length-1);
                break;
            default:
                return;
        }
    }

    public static void hideWindow()
    {
        if(instance != null && instance.windowCanvas != null)
        {
            instance.windowCanvas.enabled = false;
        }
    }

    #region ColorReplaceSchema/SpriteLayerRendererList 

    public SpriteLayerRendererList characterSprite;

    private void updateExampleColorSchema()
    {
        portraitImage.sprite = portraitSprite;
        clothColorOneExample.color = clothColorOne;
        clothColorTwoExample.color = clothColorTwo;
        hairColorExample.color = hairColor;
        skinColorExample.color = skinColor;

        characterSprite.interpretSchema(getChosenColorSchema());
    }

    private ColorReplaceSchema getChosenColorSchema()
    {
        return HumanAppearanceOptionList.generatePlayerColorSchema(skinColor, hairColor, clothColorOne, clothColorTwo);
    }

    #endregion

    #region Portrait

    private int _PortraitNameIndex = HumanAppearanceOptionList.randomPortraitIndex;
    public int portraitNameIndex
    {
        get
        {
            return _PortraitNameIndex;
        }
        set
        {
            _PortraitNameIndex = value;
            updateExampleColorSchema();
        }
    } 
    private Sprite portraitSprite => SpriteUtil.loadSpriteFromResources(PrefabNames.portraitFolder + HumanAppearanceOptionList.portraitSpriteNameList[portraitNameIndex]);

    public void incrementPortraitIndex()
    {
        portraitNameIndex = portraitNameIndex >= HumanAppearanceOptionList.portraitSpriteNameList.Length-1 ?
                            0 :
                            portraitNameIndex+1;
    }

    public void decrementPortraitIndex()
    {
        portraitNameIndex = portraitNameIndex <= 0 ?
                            HumanAppearanceOptionList.portraitSpriteNameList.Length-1 : 
                            portraitNameIndex-1;
    }

    #endregion

    #region Cloth Color 1

    public Image clothColorOneExample;
    private int _ClothColorOneIndex = HumanAppearanceOptionList.randomClothColorIndex;
    public int clothColorOneIndex
    {
        get
        {
            return _ClothColorOneIndex;
        }
        set
        {
            _ClothColorOneIndex = value;
            updateExampleColorSchema();
        }
    }
    private Color clothColorOne => HumanAppearanceOptionList.clothColors[clothColorOneIndex];

    public void incrementclothColorOneIndex()
    {
        clothColorOneIndex = clothColorOneIndex >= HumanAppearanceOptionList.clothColors.Count-1 ?
                            0 :
                            clothColorOneIndex+1;
    }

    public void decrementclothColorOneIndex()
    {
        clothColorOneIndex = clothColorOneIndex <= 0 ?
                            HumanAppearanceOptionList.clothColors.Count-1 :
                            clothColorOneIndex-1;
    }
    #endregion

    #region Cloth Color 2

    public Image clothColorTwoExample;
    private int _ClothColorTwoIndex = HumanAppearanceOptionList.randomClothColorIndex;
    public int clothColorTwoIndex
    {
        get
        {
            return _ClothColorTwoIndex;
        }
        set
        {
            _ClothColorTwoIndex = value;
            updateExampleColorSchema();
        }
    }
    private Color clothColorTwo => HumanAppearanceOptionList.clothColors[clothColorTwoIndex];

    public void incrementclothColorTwoIndex()
    {
        clothColorTwoIndex = clothColorTwoIndex >= HumanAppearanceOptionList.clothColors.Count-1 ?
                            0 :
                            clothColorTwoIndex+1;
    }

    public void decrementclothColorTwoIndex()
    {
        clothColorTwoIndex = clothColorTwoIndex <= 0 ?
                            HumanAppearanceOptionList.clothColors.Count-1 :
                            clothColorTwoIndex-1;
    }
    #endregion

    #region Hair Color

    public Image hairColorExample;
    private Color hairColor => HumanAppearanceOptionList.hairColors[hairColorIndex];

    private int _HairColorIndex = HumanAppearanceOptionList.randomHairColorIndex;
    public int hairColorIndex
    {
        get
        {
            return _HairColorIndex;
        }
        set
        {
            _HairColorIndex = value;
            updateExampleColorSchema();
        }
    }

    public void incrementHairColorIndex()
    {
        hairColorIndex = hairColorIndex >= HumanAppearanceOptionList.hairColors.Count-1 ?
                            0 :
                            hairColorIndex+1;
    }

    public void decrementHairColorIndex()
    {
        hairColorIndex = hairColorIndex <= 0 ?
                            HumanAppearanceOptionList.hairColors.Count-1 :
                            hairColorIndex-1;
    }
    #endregion

    #region Skin Color

    public Image skinColorExample;
    private Color skinColor => HumanAppearanceOptionList.skinColors[skinColorIndex];

    private int _SkinColorIndex = HumanAppearanceOptionList.randomSkinColorIndex;
    public int skinColorIndex
    {
        get
        {
            return _SkinColorIndex;
        }
        set
        {
            _SkinColorIndex = value;
            updateExampleColorSchema();
        }
    }

    public void incrementSkinColorIndex()
    {
        skinColorIndex = skinColorIndex >= HumanAppearanceOptionList.skinColors.Count-1 ?
                            0 :
                            skinColorIndex+1;
    }

    public void decrementSkinColorIndex()
    {
        skinColorIndex = skinColorIndex <= 0 ?
                            HumanAppearanceOptionList.skinColors.Count-1 :
                            skinColorIndex-1;
    }
    #endregion

}
