using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ChestItemIDList
{

    private static Dictionary<string, List<ItemListID>> chestItemIDList;

    [RuntimeInitializeOnLoadMethod]
    public static void initializeChestItemIDList()
    {
        chestItemIDList = new Dictionary<string, List<ItemListID>>();
        List<ItemListID> list;

        #region NECamp

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rationsIndex, 3));

        chestItemIDList.Add(LocationNameList.campNorthEast, list);

        #endregion
        #region SECamp

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.bandagesIndex, 4));

        chestItemIDList.Add(LocationNameList.campSouthEast, list);

        #endregion
        #region NWCamp

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rationsIndex, 3));
        list.Add(new ItemListID(ItemList.treasureItemListIndex, TreasureItemList.smallCoinPurseIndex));

        chestItemIDList.Add(LocationNameList.campNorthWest, list);

        #endregion

        #region GuardHouse Top Floor

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.keyItemListIndex, KeyItemList.mineArmoryKeyIndex));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.thistleTeaIndex, Constants.sizeThree));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.properFoodIndex, Constants.sizeTwo));

        chestItemIDList.Add(LocationNameList.guardHouseTopFloor, list);

        #endregion
        #region GuardHouse SW

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.questItemListIndex, QuestItemList.toolBundleIndex));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.bronzeHelmetIndex));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.bronzeCuirassIndex));
        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.bronzeGreatspearIndex));
        list.Add(new ItemListID(ItemList.keyItemListIndex, KeyItemList.barracksArmoryKeyIndex));

        chestItemIDList.Add(LocationNameList.guardHouseSouthWest, list);

        #endregion
        #region Mess Hall

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rationsIndex, Constants.sizeFive));

        chestItemIDList.Add(LocationNameList.messHall, list);

        #endregion
        #region Body Pile

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.bronzeCuirassIndex));
        list.Add(new ItemListID(ItemList.treasureItemListIndex, TreasureItemList.smallCoinPurseIndex));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.minersHelmetIndex));
        list.Add(new ItemListID(ItemList.questItemListIndex, QuestItemList.lovashiRingIndex));

        chestItemIDList.Add(LocationNameList.bodyPile, list);

        #endregion
        #region Temple

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.priestsShawlIndex));

        chestItemIDList.Add(LocationNameList.temple, list);

        #endregion

        #region MineLvl_1-1c

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.malletIndex));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rationsIndex, 3));

        chestItemIDList.Add(ZoneKeyList.mineLvl1 + LocationNameList.section1c, list);

        #endregion

        #region MineLvl_2

        #region MineLvl_2-1b

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rockCakeIndex, 2));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.leatherBootsIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl2 + LocationNameList.section1b, list);

        #endregion

        #region MineLvl_2-1c

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rockCakeIndex, 2));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.bronzeDirkIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl2 + LocationNameList.section1c, list);

        #endregion

        #region MineLvl_2-2a

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rockCakeIndex, 3));

        chestItemIDList.Add(ZoneKeyList.mineLvl2 + LocationNameList.section2a, list);

        #endregion

        #region MineLvl_2-2b

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.questItemListIndex, QuestItemList.toolBundleIndex));
        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.heavyPickIndex));
        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.lightPickIndex));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.paddedArmorIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl2 + LocationNameList.section2b, list);

        #endregion

        #region MineLvl_2-3a

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.plumedHelmetIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl2 + LocationNameList.section3a, list);

        #endregion

        #region MineLvl_2-4

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.bronzeBarIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl2 + LocationNameList.section4, list);

        #endregion

        #region MineLvl_2-5

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.thistleTeaIndex, Constants.sizeFour));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rockCakeIndex, Constants.sizeTwo));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.wickedKnifeIndex));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.chokegrassBombIndex, Constants.sizeTwo));

        chestItemIDList.Add(ZoneKeyList.mineLvl2 + LocationNameList.section5, list);

        #endregion

        #region MineLvl_2-6

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.staffIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl2 + LocationNameList.section6, list);

        #endregion

        #region MineLvl_2-7b

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rockCakeIndex));
        list.Add(new ItemListID(ItemList.questItemListIndex, QuestItemList.winchIndex));
    
        chestItemIDList.Add(ZoneKeyList.mineLvl2 + LocationNameList.section7b, list);

        #endregion

        #endregion

        #region MineLvl_3

        #region MineLvl_3-1b

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rockCakeIndex, Constants.sizeTwo));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.delversDreamIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl3 + LocationNameList.section1b, list);

        #endregion

        #region MineLvl_3-2a

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.heavyPickIndex));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.leatherBootsIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl3 + LocationNameList.section2a, list);

        #endregion

        #region MineLvl_3-3b

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rationsIndex, Constants.sizeFive));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.bronzeBadgeIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl3 + LocationNameList.section3b, list);

        #endregion

        #region MineLvl_3-4a

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.leatherGlovesIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl3 + LocationNameList.section4a, list);

        #endregion

        #region MineLvl_3-5

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.paddedArmorIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl3 + LocationNameList.section5, list);

        #endregion

        #region MineLvl_3-6a

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.treasureItemListIndex, TreasureItemList.ironNuggetIndex));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.bronzeHelmetIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl3 + LocationNameList.section6a, list);

        #endregion
        #region MineLvl_3-7

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.salvagedGuardGlovesIndex));

        chestItemIDList.Add(ZoneKeyList.mineLvl3 + LocationNameList.section7, list);

        #endregion
        #endregion

        #region Manse

        #region Manse-1F

        #region Manse-1F-1b

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.treasureItemListIndex, TreasureItemList.goldLocketIndex));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rationsIndex, Constants.sizeThree));

        chestItemIDList.Add(ZoneKeyList.manseFirstFloor + LocationNameList.section1b, list);

        #endregion

        #region Manse-1F-1c

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.treasureItemListIndex, TreasureItemList.smallCoinPurseIndex));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.salvagedGuardBootsIndex));

        chestItemIDList.Add(ZoneKeyList.manseFirstFloor + LocationNameList.section1c, list);

        #endregion

        #region Manse-1F-2a

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.properFoodIndex));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.salvagedGuardHelmIndex));
        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.thinBladeIndex));

        chestItemIDList.Add(ZoneKeyList.manseFirstFloor + LocationNameList.section2a, list);

        #endregion

        #region Manse-1F-3e

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.martialArtistsBeltIndex));

        chestItemIDList.Add(ZoneKeyList.manseFirstFloor + LocationNameList.section3e, list);

        #endregion

        #region Manse-1F-2c

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.chewIndex, Constants.sizeThree));

        chestItemIDList.Add(ZoneKeyList.manseFirstFloor + LocationNameList.section2c, list);

        #endregion

        #region Manse-1f-StairsToPit

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.bandagesIndex, Constants.sizeThree));
        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.fightingCapeIndex));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.silverSpoonIndex));

        chestItemIDList.Add(ZoneKeyList.manseFirstFloor + LocationNameList.stairsToPit, list);

        #endregion

        #region Manse-1F-3c

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.bookListIndex, BookItemList.theInventionOfSinIndex));
        list.Add(new ItemListID(ItemList.bookListIndex, BookItemList.nightOfEmptyPlinthsIndex));
        list.Add(new ItemListID(ItemList.bookListIndex, BookItemList.saintsAndSaintsIndex));
        list.Add(new ItemListID(ItemList.bookListIndex, BookItemList.directorsJournalOneIndex));

        chestItemIDList.Add(ZoneKeyList.manseFirstFloor + LocationNameList.section3c, list);

        #endregion

        #endregion

        #region Manse-2F

        #region Manse-2F-1c

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.bronzeCuirassIndex));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.chokegrassBombIndex));

        chestItemIDList.Add(ZoneKeyList.manseSecondFloor + LocationNameList.section1c, list);

        #endregion

        #region Manse-2F-2c

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.keyItemListIndex, KeyItemList.directorsOfficeKeyFrontIndex));

        chestItemIDList.Add(ZoneKeyList.manseSecondFloor + LocationNameList.section2c, list);

        #endregion

        #region Manse-2F-2d

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.leatherArmorIndex));

        chestItemIDList.Add(ZoneKeyList.manseSecondFloor + LocationNameList.section2d, list);

        #endregion

        #region Manse-2F-3a

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.treasureItemListIndex, TreasureItemList.smallCoinPurseIndex));

        list.Add(new ItemListID(ItemList.treasureItemListIndex, TreasureItemList.goldLocketIndex));
        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.salvagedGuardArmorIndex));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.bandagesIndex, Constants.sizeFour));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.properFoodIndex));

        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.wornBowIndex));

        chestItemIDList.Add(ZoneKeyList.manseSecondFloor + LocationNameList.section3a, list);

        #endregion

        #region Manse-2F-3b

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.bronzeGreatspearIndex));

        chestItemIDList.Add(ZoneKeyList.manseSecondFloor + LocationNameList.section3b, list);

        #endregion

        #region Manse-2F-3c

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.properFoodIndex, Constants.sizeTwo));

        chestItemIDList.Add(ZoneKeyList.manseSecondFloor + LocationNameList.section3c, list);

        #endregion

        #region Manse-2F-Stockroom

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.bronzeHelmetIndex));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.chokegrassBombIndex, Constants.sizeTwo));

        chestItemIDList.Add(ZoneKeyList.manseSecondFloor + LocationNameList.stockroom, list);

        #endregion

        #endregion

        #region Pit

        #region Pit-1a Old

        // list = new List<ItemListID>();

        // list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.bandagesIndex, Constants.sizeThree));
        // list.Add(new ItemListID(ItemList.weaponsListIndex, WeaponList.fightingCapeIndex));
        // list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.silverSpoonIndex));

        // chestItemIDList.Add(ZoneKeyList.pit + LocationNameList.section1a, list);

        #endregion

        #region Pit-1a

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.wardensShieldIndex));

        chestItemIDList.Add(ZoneKeyList.pit + LocationNameList.section1a, list);

        #endregion

        #region Pit-2c

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.armorListIndex, ArmorList.ancientClawIndex));
        list.Add(new ItemListID(ItemList.treasureItemListIndex, TreasureItemList.ironNuggetIndex));
        list.Add(new ItemListID(ItemList.usableItemListIndex, UsableItemList.rockCakeIndex, Constants.sizeTwo));

        chestItemIDList.Add(ZoneKeyList.pit + LocationNameList.section2c, list);

        #endregion

        #region Pit-2d

        list = new List<ItemListID>();

        list.Add(new ItemListID(ItemList.keyItemListIndex, KeyItemList.pitCellKeyIndex));

        chestItemIDList.Add(ZoneKeyList.pit + LocationNameList.section2d, list);

        #endregion

        #endregion

        #endregion

    }

    public static Item getChestItem(string key, int index)
    {

        if(!chestItemIDList.ContainsKey(key))
        {
            Debug.LogError("Chest "+key+" has no item in list");
            return ItemList.getItem(0,0,10);
        }

        return ItemList.getItem(chestItemIDList[key][index]);
    }

}
