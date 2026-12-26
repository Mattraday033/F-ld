using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class KeyItemList
{

    public readonly static List<Item> keys = new List<Item>();

    //an item's index is its position in this list, so new items go at the end.
    //The items are built before the list is touched, as building them can lead back into ItemList.init()
    public static void init()
    {
        List<Item> items = new List<Item>()
        {
            mineArmoryKey,
            pitCellKey,
            directorsOfficeKeyFront,
            directorsOfficeKeyBack,
            munitionsKey,
            barracksArmoryKey
        };

        keys.Clear();
        keys.AddRange(items);
    }

    #region Mine Armory Key
    public const int mineArmoryKeyIndex = 0;
    public const string mineArmoryKeyName = "Mine Armory Key";
    public const string mineArmoryKeyLoreDescription = "The key to the abandoned armory within the camp's mines.";
    public static Item mineArmoryKey =>
    new Key(new ItemListID(ItemList.keyItemListIndex, mineArmoryKeyIndex),
            mineArmoryKeyName,
            mineArmoryKeyLoreDescription,
            ID: mineArmoryKeyIndex);
    #endregion

    #region Pit Cell Key
    public const int pitCellKeyIndex = 1;
    public const string pitCellKeyName = "Pit Cell Key";
    public const string pitCellKeyLoreDescription = "This key opens the door to the pit.";
    public static Item pitCellKey =>
    new Key(new ItemListID(ItemList.keyItemListIndex, pitCellKeyIndex),
            pitCellKeyName,
            pitCellKeyLoreDescription,
            ID: pitCellKeyIndex);
    #endregion

    #region Office Key Front
    public const int directorsOfficeKeyFrontIndex = 2;
    public const string directorsOfficeKeyFrontName = "Office Key Front";
    public const string directorsOfficeKeyFrontLoreDescription = "This is the front half of a key that opens the door to the Camp Director's Office.";
    public static Item directorsOfficeKeyFront =>
    new Key(new ItemListID(ItemList.keyItemListIndex, directorsOfficeKeyFrontIndex),
            directorsOfficeKeyFrontName,
            directorsOfficeKeyFrontLoreDescription,
            ID: directorsOfficeKeyFrontIndex);
    #endregion

    #region Office Key Back
    public const int directorsOfficeKeyBackIndex = 3;
    public const string directorsOfficeKeyBackName = "Office Key Back";
    public const string directorsOfficeKeyBackLoreDescription = "This is the back half of a key that opens the door to the Camp Director's Office.";
    public static Item directorsOfficeKeyBack =>
    new Key(new ItemListID(ItemList.keyItemListIndex, directorsOfficeKeyBackIndex),
            directorsOfficeKeyBackName,
            directorsOfficeKeyBackLoreDescription,
            ID: directorsOfficeKeyBackIndex);
    #endregion

    #region Munitions Key
    public const int munitionsKeyIndex = 4;
    public const string munitionsKeyName = "Munitions Key";
    public const string munitionsKeyLoreDescription = "This is key to the munitions storage room on the lowest level of the mine.";
    public static Item munitionsKey =>
    new Key(new ItemListID(ItemList.keyItemListIndex, munitionsKeyIndex),
            munitionsKeyName,
            munitionsKeyLoreDescription,
            ID: munitionsKeyIndex);
    #endregion

    #region Barracks Armory Key
    public const int barracksArmoryKeyIndex = 5;
    public const string barracksArmoryKeyName = "Barracks Armory Key";
    public const string barracksArmoryKeyLoreDescription = "The key to the armory where the camp's guards keep all of their gear. The gate " +
                                                            "this key belongs to is sure to be heavily guarded.";
    public static Item barracksArmoryKey =>
    new Key(new ItemListID(ItemList.keyItemListIndex, barracksArmoryKeyIndex),
            barracksArmoryKeyName,
            barracksArmoryKeyLoreDescription,
            ID: barracksArmoryKeyIndex);
    #endregion

}
