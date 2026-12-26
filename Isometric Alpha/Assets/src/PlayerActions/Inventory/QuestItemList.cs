using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class QuestItemList
{

    public readonly static List<Item> questItems = new List<Item>();

    //an item's index is its position in this list, so new items go at the end.
    //The items are built before the list is touched, as building them can lead back into ItemList.init()
    public static void init()
    {
        List<Item> items = new List<Item>()
        {
            leafSamples,
            guardDiary,
            winch,
            candy,
            toolBundle,
            blastingJelly,
            claysNote,
            laszloBadge,
            weftsRations,
            directorsSeal,
            lovashiRing,
            vidrasLetter
        };

        questItems.Clear();
        questItems.AddRange(items);
    }

    #region Leaf Samples
    public const int leafSamplesIndex = 0;
    public const string leafSamplesKey = "Leaf Samples";
    public const string leafSamplesLoreDescription = "An array of green leaves of all shapes and sizes.";
    public static Item leafSamples =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, leafSamplesIndex),
                    leafSamplesKey,
                    leafSamplesLoreDescription,
                    ID: leafSamplesIndex);
    #endregion

    #region Guard Diary
    public const int guardDiaryIndex = 1;
    public const string guardDiaryKey = "Guard Diary";
    public const string guardDiaryLoreDescription = "This looks to be a journal kept by one of the guards. The final entry reads: " +
                                                    "\"I've seen Ond leaving the second level of the mine many times, but by the time I get " +
                                                    "to the first level he's gone. Where is he going? Maybe he knows something I don't.\"";
    public static Item guardDiary =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, guardDiaryIndex),
                    guardDiaryKey,
                    guardDiaryLoreDescription,
                    ID: guardDiaryIndex);
    #endregion

    #region Winch
    public const int winchIndex = 2;
    public const string winchKey = "Winch";
    public const string winchLoreDescription = "A piece of bent bronze with a wooden handle. Perhaps it fits some mechanism?";
    public static Item winch =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, winchIndex),
                    winchKey,
                    winchLoreDescription,
                    ID: winchIndex);
    #endregion

    #region Candy
    public const int candyIndex = 3;
    public const string candyKey = "Candy";
    public const string candyLoreDescription = "A few pieces of hardened honey and ginger, kept inside a small stoppered clay jar.";
    public const int candyID = 35;
    public const int candyQuantity = 3;
    public static Item candy =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, candyIndex),
                    candyKey,
                    candyLoreDescription,
                    ID: candyID,
                    quantity: candyQuantity);
    #endregion

    #region Tool Bundle
    public const int toolBundleIndex = 4;
    public const string toolBundleKey = "Tool Bundle";
    public const string toolBundleLoreDescription = "A large amount of picks, mattocks, axes, and shovels. An array of improvised " +
                                                    "weapons waiting for wielders.";
    public static Item toolBundle =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, toolBundleIndex),
                    toolBundleKey,
                    toolBundleLoreDescription,
                    ID: toolBundleIndex);
    #endregion

    #region Blasting Jelly
    public const int blastingJellyIndex = 5;
    public const string blastingJellyKey = "Blasting Jelly";
    public const string blastingJellyLoreDescription = "A small barrel containing a strange smelling, gelatinous mixture. Inert without " +
                                                        "it's primer and igniting agent.";
    public static Item blastingJelly =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, blastingJellyIndex),
                    blastingJellyKey,
                    blastingJellyLoreDescription,
                    ID: blastingJellyIndex);
    #endregion

    #region Clay's Note
    public const int claysNoteIndex = 6;
    public const string claysNoteKey = "Clay's Note";
    public const string claysNoteLoreDescription = "";
    public static Item claysNote =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, claysNoteIndex),
                    claysNoteKey,
                    claysNoteLoreDescription,
                    ID: claysNoteIndex);
    #endregion

    #region Guard László's Badge
    public const int laszloBadgeIndex = 7;
    public const string laszloBadgeKey = "Guard László's Badge";
    public const string laszloBadgeLoreDescription = "This bronze badge is in the shape of a large coin, with the Lovashi symbol of a " +
                                                        "horse and it's rider etched into it.";
    public static Item laszloBadge =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, laszloBadgeIndex),
                    laszloBadgeKey,
                    laszloBadgeLoreDescription,
                    ID: laszloBadgeIndex);
    #endregion

    #region Weft's Rations
    public const int weftsRationsIndex = 8;
    public const string weftsRationsKey = "Weft's Rations";
    public const string weftsRationsLoreDescription = "These rations look much like all the others, except a little bit larger.";
    public static Item weftsRations =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, weftsRationsIndex),
                    weftsRationsKey,
                    weftsRationsLoreDescription,
                    ID: weftsRationsIndex);
    #endregion

    #region Director's Seal
    public const int directorsSealIndex = 9;
    public const string directorsSealKey = "Director's Seal";
    public const string directorsSealLoreDescription = "A silver medallion, complete with chain. A lance, pointed sharply to the west, " +
                                                        "is engraved into it.";
    public static Item directorsSeal =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, directorsSealIndex),
                    directorsSealKey,
                    directorsSealLoreDescription,
                    ID: directorsSealIndex);
    #endregion

    #region Lovashi Ring
    public const int lovashiRingIndex = 10;
    public const string lovashiRingKey = "Lovashi Ring";
    public const string lovashiRingLoreDescription = "An iron ring, adorned with silver filigree. The dull metal of the ring's band makes " +
                                                        "the argent wire appear all the more lusterous when held in sunlight.";
    public static Item lovashiRing =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, lovashiRingIndex),
                    lovashiRingKey,
                    lovashiRingLoreDescription,
                    ID: lovashiRingIndex);
    #endregion

    #region Vidra's Letter
    public const int vidrasLetterIndex = 11;
    public const string vidrasLetterKey = "Vidra's Letter";
    public const string vidrasLetterLoreDescription = "A thin note wrapped in sheep's skin to keep water from the ink.";
    public static Item vidrasLetter =>
    new QuestItem(new ItemListID(ItemList.questItemListIndex, vidrasLetterIndex),
                    vidrasLetterKey,
                    vidrasLetterLoreDescription,
                    ID: vidrasLetterIndex);
    #endregion

}
