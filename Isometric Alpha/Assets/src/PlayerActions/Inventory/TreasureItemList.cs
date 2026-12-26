using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class TreasureItemList
{

    public readonly static List<Item> treasure = new List<Item>();

    //shared by the Iron Nugget and Uros' Lost Iron Nugget
    public const string ironNuggetLoreDescription = "A small lump of iron. It was possibly once part of some larger object, or is an " +
                                                    "eroded smaller item such as an old clasp or nail.";

    //an item's index is its position in this list, so new items go at the end.
    //The items are built before the list is touched, as building them can lead back into ItemList.init()
    public static void init()
    {
        List<Item> items = new List<Item>()
        {
            ironNugget,
            goldLocket,
            smallCoinPurse,
            urosIronNugget
        };

        treasure.Clear();
        treasure.AddRange(items);
    }

    #region Iron Nugget
    public const int ironNuggetIndex = 0;
    public const string ironNuggetKey = "Iron Nugget";
    public const int ironNuggetWorth = 100;
    public static Item ironNugget =>
    new TreasureItem(new ItemListID(ItemList.treasureItemListIndex, ironNuggetIndex),
                        ironNuggetKey,
                        ironNuggetLoreDescription,
                        worth: ironNuggetWorth);
    #endregion

    #region Gold Locket
    public const int goldLocketIndex = 1; // x1
    public const string goldLocketKey = "Gold Locket";
    public const string goldLocketLoreDescription = "A gold locket worn around the neck. If you squint you can still make out the " +
                                                    "engravings within the locket.";
    public const int goldLocketWorth = 150;
    public static Item goldLocket =>
    new TreasureItem(new ItemListID(ItemList.treasureItemListIndex, goldLocketIndex),
                        goldLocketKey,
                        goldLocketLoreDescription,
                        worth: goldLocketWorth);
    #endregion

    #region Small Coin Purse
    public const int smallCoinPurseIndex = 2; // x2
    public const string smallCoinPurseKey = "Small Coin Purse";
    public const string smallCoinPurseLoreDescription = "A coin purse that still has a small collection of bronze and silver coins in it.";
    public const int smallCoinPurseWorth = 75;
    public static Item smallCoinPurse =>
    new TreasureItem(new ItemListID(ItemList.treasureItemListIndex, smallCoinPurseIndex),
                        smallCoinPurseKey,
                        smallCoinPurseLoreDescription,
                        worth: smallCoinPurseWorth);
    #endregion

    #region Lost Iron Nugget
    public const int urosIronNuggetIndex = 3;
    public const string urosIronNuggetKey = "Lost Iron Nugget";
    public const int urosIronNuggetWorth = 100;
    public static Item urosIronNugget =>
    new TreasureItem(new ItemListID(ItemList.treasureItemListIndex, urosIronNuggetIndex),
                        urosIronNuggetKey,
                        ironNuggetLoreDescription,
                        worth: urosIronNuggetWorth);
    #endregion

}
