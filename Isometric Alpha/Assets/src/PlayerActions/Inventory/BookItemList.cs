using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//the books as items. Their keys, read flags and contents are in BookList
public static class BookItemList
{

    public readonly static List<Item> books = new List<Item>();

    #region Shared Lore Descriptions
    private const string pageDiaryLoreDescription = "A piece of parchment serving as a portion of the diary of Page the scholar.";
    private const string tannedBarkLoreDescription = "A rolled piece of tanned bark. To read the contents hidden within, it must be unrolled " +
                                                        "carefully to prevent it from tearing.";
    private const string shakyNoteLoreDescription = "A quick note, jotted in a shaky hand.";
    private const string directorsJournalDescription = "A small, tidy journal. The pages are filled with long, caligraphic characters scrawled " +
                                                        "with much patience.";
    #endregion

    //an item's index is its position in this list, so new items go at the end and a removed item leaves a null behind.
    //The items are built before the list is touched, as building them can lead back into ItemList.init()
    public static void init()
    {
        List<Item> items = new List<Item>()
        {
            mineGuardsDiary,
            pageDiaryFirstEntry,
            pageDiarySecondEntry,
            orderTranscript,
            theInventionOfSin,
            guideToSkills,
            horsetonguePronunciationGuide,
            nightOfEmptyPlinths,
            saintsAndSaints,
            pitSecondEntranceNote,
            pitClosureNote,
            null,               // placeHolderIndex = 11
            brandedMemo,
            blastingJellyInstructions,
            directorsJournalOne,
            directorsJournalTwo,
            directorsJournalThree,
            directorsJournalFour
        };

        books.Clear();
        books.AddRange(items);
    }

    #region Mine Guard's Diary
    public const int mineGuardsDiaryIndex = 0;
    public const string mineGuardsDiaryLoreDescription = "This looks to be a journal kept by one of the guards. The pages of this book are " +
                                                            "thick with writing, most of it about the mundane.";
    public static Item mineGuardsDiary =>
    new BookItem(new ItemListID(ItemList.bookListIndex, mineGuardsDiaryIndex),
                    BookList.mineGuardsJournalKey,
                    mineGuardsDiaryLoreDescription,
                    index: mineGuardsDiaryIndex,
                    flagsFlippedWhenRead: new string[] { BookList.mineGuardsJournalReadFlag },
                    questName: QuestNameList.hiddenAwayQuestTitle,
                    questStepName: QuestNameList.hiddenAwayStepTitleZero);
    #endregion

    #region Page's Diary #1
    public const int pageDiaryFirstEntryIndex = 1;
    public static Item pageDiaryFirstEntry =>
    new BookItem(new ItemListID(ItemList.bookListIndex, pageDiaryFirstEntryIndex),
                    BookList.pageFirstDiaryEntryKey,
                    pageDiaryLoreDescription,
                    index: pageDiaryFirstEntryIndex,
                    flagsFlippedWhenRead: new string[] { BookList.pageFirstDiaryEntryReadFlag },
                    questName: QuestNameList.delvingDeeperQuestTitle,
                    questStepName: QuestNameList.delvingDeeperStepTitleZero);
    #endregion

    #region Page's Diary #2
    public const int pageDiarySecondEntryIndex = 2;
    public static Item pageDiarySecondEntry =>
    new BookItem(new ItemListID(ItemList.bookListIndex, pageDiarySecondEntryIndex),
                    BookList.pageSecondDiaryEntryKey,
                    pageDiaryLoreDescription,
                    index: pageDiarySecondEntryIndex,
                    flagsFlippedWhenRead: new string[] { BookList.pageSecondDiaryEntryReadFlag },
                    questName: QuestNameList.delvingDeeperQuestTitle,
                    questStepName: QuestNameList.delvingDeeperStepTitleTwo);
    #endregion

    #region Orders from the Director
    public const int orderTranscriptIndex = 3;
    public const string orderTranscriptLoreDescription = "A long wax tablet with quickly marked characters imprinted upon it, detailing orders " +
                                                            "to be relayed to the Lovashi guards.";
    public static Item orderTranscript =>
    new BookItem(new ItemListID(ItemList.bookListIndex, orderTranscriptIndex),
                    BookList.ordersTranscriptKey,
                    orderTranscriptLoreDescription,
                    index: orderTranscriptIndex,
                    flagsFlippedWhenRead: new string[] { BookList.ordersTranscriptReadFlag },
                    questName: QuestNameList.thePlanQuestTitle,
                    questStepName: QuestNameList.thePlanStepTitleFifteen);
    #endregion

    #region The Invention of Sin
    public const int theInventionOfSinIndex = 4;
    public const string theInventionOfSinLoreDescription = "A large treatise, bound in hide and well-leafed.";
    public static Item theInventionOfSin =>
    new BookItem(new ItemListID(ItemList.bookListIndex, theInventionOfSinIndex),
                    BookList.theInventionOfSinKey,
                    theInventionOfSinLoreDescription,
                    index: theInventionOfSinIndex,
                    flagsFlippedWhenRead: new string[] { });
    #endregion

    #region Guide to Skills
    public const int guideToSkillsIndex = 5;
    public const string guideToSkillsLoreDescription = "A description of the various Skills each of your Party Members can learn.";
    public static Item guideToSkills =>
    new BookItem(new ItemListID(ItemList.bookListIndex, guideToSkillsIndex),
                    BookList.guideToSkillsKey,
                    guideToSkillsLoreDescription,
                    index: guideToSkillsIndex,
                    flagsFlippedWhenRead: new string[] { });
    #endregion

    #region Horsetongue Pronunciation Guide
    public const int horsetonguePronunciationGuideIndex = 6;
    public const string horsetonguePronunciationGuideLoreDescription = "A small scrap of animal hide with the phonetic alphabet of the " +
                                                                        "horsetongue scratched into it.";
    public static Item horsetonguePronunciationGuide =>
    new BookItem(new ItemListID(ItemList.bookListIndex, horsetonguePronunciationGuideIndex),
                    BookList.horsetonguePronunciationGuideKey,
                    horsetonguePronunciationGuideLoreDescription,
                    index: horsetonguePronunciationGuideIndex,
                    flagsFlippedWhenRead: new string[] { });
    #endregion

    #region The Night of Empty Plinths
    public const int nightOfEmptyPlinthsIndex = 7;
    public static Item nightOfEmptyPlinths =>
    new BookItem(new ItemListID(ItemList.bookListIndex, nightOfEmptyPlinthsIndex),
                    BookList.theNightOfEmptyPlinthsKey,
                    tannedBarkLoreDescription,
                    index: nightOfEmptyPlinthsIndex,
                    flagsFlippedWhenRead: new string[] { });
    #endregion

    #region Saints & Saints
    public const int saintsAndSaintsIndex = 8;
    public static Item saintsAndSaints =>
    new BookItem(new ItemListID(ItemList.bookListIndex, saintsAndSaintsIndex),
                    BookList.saintsAndSaintsKey,
                    tannedBarkLoreDescription,
                    index: saintsAndSaintsIndex,
                    flagsFlippedWhenRead: new string[] { });
    #endregion

    #region Pit Note
    public const int pitSecondEntranceNoteIndex = 9;
    public static Item pitSecondEntranceNote =>
    new BookItem(new ItemListID(ItemList.bookListIndex, pitSecondEntranceNoteIndex),
                    BookList.pitSecondEntranceNoteKey,
                    shakyNoteLoreDescription,
                    index: pitSecondEntranceNoteIndex,
                    flagsFlippedWhenRead: new string[] { BookList.pitSecondEntranceNoteReadFlag },
                    questName: QuestNameList.rescueBrushQuestTitle,
                    questStepName: QuestNameList.rescueBrushStepTitleThree);
    #endregion

    #region Pit Closure Note
    public const int pitClosureNoteIndex = 10;
    public static Item pitClosureNote =>
    new BookItem(new ItemListID(ItemList.bookListIndex, pitClosureNoteIndex),
                    BookList.pitClosureNoteKey,
                    shakyNoteLoreDescription,
                    index: pitClosureNoteIndex,
                    flagsFlippedWhenRead: new string[] { BookList.pitClosureNoteReadFlag });
    #endregion

    #region Place Holder
    public const int placeHolderIndex = 11;
    #endregion

    #region Memo Regarding the Branded
    public const int brandedMemoIndex = 12;
    public static Item brandedMemo =>
    new BookItem(new ItemListID(ItemList.bookListIndex, brandedMemoIndex),
                    BookList.memoRegardingTheBrandedKey,
                    tannedBarkLoreDescription,
                    index: brandedMemoIndex,
                    flagsFlippedWhenRead: new string[] { BookList.memoRegardingTheBrandedReadFlag });
    #endregion

    #region Blasting Jelly Instructions
    public const int blastingJellyInstructionsIndex = 13;
    public const string blastingJellyInstructionsLoreDescription = "A small wax tablet with the instructions for blasting jelly detonation " +
                                                                    "scratched into it.";
    public static Item blastingJellyInstructions =>
    new BookItem(new ItemListID(ItemList.bookListIndex, blastingJellyInstructionsIndex),
                    BookList.blastingJellyInstructionsKey,
                    blastingJellyInstructionsLoreDescription,
                    index: blastingJellyInstructionsIndex,
                    flagsFlippedWhenRead: new string[] { });
    #endregion

    #region Director's Journal 1
    public const int directorsJournalOneIndex = 14;
    public static Item directorsJournalOne =>
    new BookItem(new ItemListID(ItemList.bookListIndex, directorsJournalOneIndex),
                    BookList.directorsJournalOneKey,
                    directorsJournalDescription,
                    index: directorsJournalOneIndex,
                    flagsFlippedWhenRead: new string[] { BookList.directorsJournalOneReadFlag });
    #endregion

    #region Director's Journal 2
    public const int directorsJournalTwoIndex = 15;
    public static Item directorsJournalTwo =>
    new BookItem(new ItemListID(ItemList.bookListIndex, directorsJournalTwoIndex),
                    BookList.directorsJournalTwoKey,
                    directorsJournalDescription,
                    index: directorsJournalTwoIndex,
                    flagsFlippedWhenRead: new string[] { BookList.directorsJournalTwoReadFlag });
    #endregion

    #region Director's Journal 3
    public const int directorsJournalThreeIndex = 16;
    public static Item directorsJournalThree =>
    new BookItem(new ItemListID(ItemList.bookListIndex, directorsJournalThreeIndex),
                    BookList.directorsJournalThreeKey,
                    directorsJournalDescription,
                    index: directorsJournalThreeIndex,
                    flagsFlippedWhenRead: new string[] { BookList.directorsJournalThreeReadFlag });
    #endregion

    #region Director's Journal 4
    public const int directorsJournalFourIndex = 17;
    public static Item directorsJournalFour =>
    new BookItem(new ItemListID(ItemList.bookListIndex, directorsJournalFourIndex),
                    BookList.directorsJournalFourKey,
                    directorsJournalDescription,
                    index: directorsJournalFourIndex,
                    flagsFlippedWhenRead: new string[] { BookList.directorsJournalFourReadFlag });
    #endregion

}
