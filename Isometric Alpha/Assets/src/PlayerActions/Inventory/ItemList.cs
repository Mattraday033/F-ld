using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemListID
{
	public const string listIndexElementName = "listIndex";
	public const string itemIndexElementName = "itemIndex";
	public const string quantityElementName = "quantity";

	public int listIndex;
	public int itemIndex;
	public int quantity;
	
	public ItemListID(int listIndex, int itemIndex, int quantity = 1)
	{
		this.listIndex = listIndex;
		this.itemIndex = itemIndex;
		this.quantity = quantity;
	}
}

public class ArmorListID : ItemListID
{
	public ArmorListID(int itemIndex, int quantity = 1):
    base(ItemList.armorListIndex, itemIndex, quantity)
	{
	}
}

public class WeaponListID : ItemListID
{
	public WeaponListID(int itemIndex, int quantity = 1):
    base(ItemList.weaponsListIndex, itemIndex, quantity)
	{
	}
}

public static class ItemList 
{
    public static List<List<Item>> allItems;

    #region Drop Tables
	public static DropTable slaveMineDT;
	public static DropTable lovashiGuardsDT;
    #endregion

	public const int onlyAcceptableEquippedItemQuantity = 1;

	//shared by the main hand fists in WeaponList and the off hand fist in ArmorList
	public const string fistLoreDescription = "Good old fashioned meat bludgeons.";

	public const bool isOneHanded = false; //what you in the constructor when you want a weapon to be one handed
	public const bool isTwoHanded = true; 	//what you in the constructor when you want a weapon to be two handed

	public const int itemHasNoWorth = 0;

	public const int usableItemListIndex = 0;
	public const int weaponsListIndex = 1;
	public const int armorListIndex = 2;
	public const int questItemListIndex = 3;
	public const int keyItemListIndex = 4;
	public const int treasureItemListIndex = 5;
	public const int partyMemberWeaponListIndex = 6;
	public const int bookListIndex = 7;
	public const int testListIndex = 8;

	[RuntimeInitializeOnLoadMethod]
	private static void init()
	{
        if(allItems != null && allItems.Count > 0)
        {
            return;
        }

        UsableItemList.init();
        WeaponList.init();
        ArmorList.init();
        QuestItemList.init();
        KeyItemList.init();
        TreasureItemList.init();
        PartyMemberWeaponList.init();
        BookItemList.init();
        TestWeaponList.init();

        //only assigned once every list is filled, as building the items can lead back into getItem()
        allItems = new List<List<Item>>()
        {
            UsableItemList.usableItems,                 // listIndex = 0
            WeaponList.weapons,                         // listIndex = 1
            ArmorList.armor,                            // listIndex = 2
            QuestItemList.questItems,                   // listIndex = 3
            KeyItemList.keys,                           // listIndex = 4
            TreasureItemList.treasure,                  // listIndex = 5
            PartyMemberWeaponList.partyMemberWeapons,   // listIndex = 6
            BookItemList.books,                         // listIndex = 7
            TestWeaponList.testWeapons                  // listIndex = 8
        };

        slaveMineDT = new DropTable(3, 5, new DropTableEntry[]{
                                                                    new DropTableEntry(getItem(usableItemListIndex, UsableItemList.rationsIndex),        .1f),
                                                                    new DropTableEntry(getItem(weaponsListIndex, WeaponList.malletIndex),                .025f),
                                                                    new DropTableEntry(getItem(armorListIndex, ArmorList.clothGlovesIndex),              .025f),
                                                                    new DropTableEntry(getItem(armorListIndex, ArmorList.rottenSandalsIndex),            .025f),
                                                                    new DropTableEntry(getItem(armorListIndex, ArmorList.potLidIndex),                   .025f),
                                                                    new DropTableEntry(getItem(armorListIndex, ArmorList.minersHelmetIndex),             .025f),
                                                                    new DropTableEntry(getItem(treasureItemListIndex, TreasureItemList.ironNuggetIndex), .025f)
                                                            });	


	    lovashiGuardsDT =  new DropTable(6, 10, new DropTableEntry[]{
                                                                        new DropTableEntry(getItem(usableItemListIndex, UsableItemList.properFoodIndex),         .05f),
                                                                        new DropTableEntry(getItem(armorListIndex, ArmorList.salvagedGuardArmorIndex),           .03f),
                                                                        new DropTableEntry(getItem(armorListIndex, ArmorList.salvagedGuardHelmIndex),            .03f),
                                                                        new DropTableEntry(getItem(armorListIndex, ArmorList.salvagedGuardBootsIndex),           .03f),
                                                                        new DropTableEntry(getItem(armorListIndex, ArmorList.salvagedGuardGlovesIndex),          .03f),
                                                                        new DropTableEntry(getItem(armorListIndex, ArmorList.bronzeDirkIndex),                   .03f),
                                                                        new DropTableEntry(getItem(treasureItemListIndex, TreasureItemList.smallCoinPurseIndex), .05f)
                                                                    });	
	}
	
	public static Item getItem(string listIndex, string itemIndex)
	{
		
		int intListIndex = int.Parse(listIndex);
		int intItemIndex = int.Parse(itemIndex);
		
		return getItem(intListIndex, intItemIndex, 1);
	}
	
	public static Item getItem(ItemListID itemListID)
	{
		return getItem(itemListID.listIndex, itemListID.itemIndex, itemListID.quantity);
	}
	
	public static Item getItem(string listIndex, string itemIndex, string quantity)
	{
		
		int intListIndex = int.Parse(listIndex);
		int intItemIndex = int.Parse(itemIndex);
		int intQuantity	 = int.Parse(quantity);
		
		return getItem(intListIndex, intItemIndex, intQuantity);
	}
	
	public static Item getItem(int listIndex, int itemIndex, int quantity = 1)
    {
        if(listIndex == bookListIndex && itemIndex == DialogueBookItem.dialogueBookIndex)
        {
            return new DialogueBookItem();
        }

        if(allItems == null || allItems.Count <= 0)
        {
            init();
        }

		List<Item> currentItemList = allItems[listIndex];
		
		Item itemTemplate = currentItemList[itemIndex];
		
        if(itemTemplate == null)
        {
            return null;
        }

		Item output = itemTemplate.clone();
		
		output.setQuantity(quantity);
		
		return output;
	}
	
	public static bool addableToInventory(Item item)
	{
		int listIndex = item.getItemListID().listIndex;
		int itemIndex = item.getItemListID().itemIndex;

		switch (listIndex, itemIndex)
		{
			case (weaponsListIndex, WeaponList.mainHandFistIndex):
			case (armorListIndex, ArmorList.offHandFistIndex):
			case (weaponsListIndex, WeaponList.improvedMainHandFistIndex):
			case (weaponsListIndex, WeaponList.greaterMainHandFistIndex):
			case (weaponsListIndex, WeaponList.ruinousMainHandFistIndex):
			return false;
		}

		return true;
	}
	
	public static Weapon getMainHandFist(AllyStats targetStats)
    {
        Weapon fist;

        if (targetStats == null || targetStats.wisdom < Wisdom.improvedStrikesLevel)
        {
            fist = (Weapon)getItem(weaponsListIndex, WeaponList.mainHandFistIndex, 1);

        }
        else if (targetStats.wisdom >= Wisdom.improvedStrikesLevel && targetStats.wisdom < Wisdom.greaterStrikesLevel)
        {
            fist = (Weapon)getItem(weaponsListIndex, WeaponList.improvedMainHandFistIndex, 1);

        }
        else if (targetStats.wisdom >= Wisdom.greaterStrikesLevel && targetStats.wisdom < Wisdom.ruinousStrikesLevel)
        {
            fist = (Weapon)getItem(weaponsListIndex, WeaponList.greaterMainHandFistIndex, 1);

        }
        else
        {
            fist = (Weapon)getItem(weaponsListIndex, WeaponList.ruinousMainHandFistIndex, 1);
        }

        fist.equipTarget = targetStats;

        return fist;
	}
	
	public static EquippableItem getOffHandFist()
	{
		return (Armor) getItem(armorListIndex, ArmorList.offHandFistIndex, 1);
	}

}