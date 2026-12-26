using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class TestScript
{
    public static void addTestVariables()
    {
        if (!Application.isEditor)
        {
            return;
        }

        // State.debugStopMonsterSpawning = true;

        State.debugDiscoverAllLocations = true;
        State.allLocationsFastTravelAvailable = true;

        givePlayerTestWeapons();

        // State.debugRetreatAutoSucceed = true;
        // State.enableGridDebugger = true;

        // PartyManager.getPartyMember(NPCNameList.thatch).canJoinParty = true;

        // PartyManager.getPlayerStats().setLevel(1);
        // PartyManager.getPlayerStats().currentHealth = 1;
        PartyManager.getPlayerStats().strength = 4;
        PartyManager.getPlayerStats().dexterity = 4;
        PartyManager.getPlayerStats().wisdom = 4;
        PartyManager.getPlayerStats().charisma = 4;

        // PartyManager.addXP(1050);

        // Purse.addCoins(100);

        // Flags.flags["wisdomBarricadePassUsed"] = false;
        // Flags.flags["strengthBarricadePassUsed"] = false;
        // Flags.flags["charismaBarricadePassUsed"] = false;
        // Flags.flags["andrasBarricadePassUsed"] = false;

        // PartyManager.getPlayerStats().combatActionArray = new CombatActionArray(PartyManager.getPlayerStats(), Wisdom.getStartingActions(PartyManager.getPlayerStats()));

        // PartyManager.getPlayerStats().getActionArray().equipCombatAction(CombatActionList.getCombatAction(PartyManager.getPlayerStats(), CombatActionList.godSpellAbilityKey), 0);

        // Inventory.addItem(ItemList.getItem(ItemList.usableItemListIndex, UsableItemList.rationsIndex, 50));
        // // Inventory.addItem(ItemList.getItem(ItemList.usableItemListIndex, UsableItemList.bandagesIndex, 5));

        // // Inventory.addItem(ItemList.getItem(ItemList.treasureItemListIndex, TreasureItemList.smallCoinPurseIndex));

        // Inventory.addItem(ItemList.getItem(ItemList.weaponsListIndex, WeaponList.shivIndex, 2));
        // Inventory.addItem(ItemList.getItem(ItemList.weaponsListIndex, WeaponList.cudgelIndex));

        // Inventory.addItem(ItemList.getItem(ItemList.armorListIndex, ArmorList.bronzeDirkIndex));
        // Inventory.addItem(ItemList.getItem(ItemList.weaponsListIndex, WeaponList.heavyPickIndex));

        // Inventory.addItem(ItemList.getItem(ItemList.armorListIndex, ArmorList.wardensShieldIndex, 1));

        // Inventory.addItem(ItemList.getItem(ItemList.armorListIndex, ArmorList.bronzeHelmetIndex));

        // Inventory.addItem(ItemList.getItem(ItemList.armorListIndex, ArmorList.salvagedGuardGlovesIndex));

        // Inventory.addItem(ItemList.getItem(ItemList.armorListIndex, ArmorList.clothGlovesIndex));

        // Inventory.addItem(ItemList.getItem(ItemList.armorListIndex, ArmorList.delversDreamIndex));

        // Inventory.addItem(ItemList.getItem(ItemList.armorListIndex, ArmorList.bronzeBadgeIndex));
    }

    private static void givePlayerTestWeapons()
    {
        Inventory.dumpAllItems();

        foreach(Item item in ItemList.allItems[ItemList.testListIndex])
        {
            if(item is Weapon)
            {
                Inventory.addItem(ItemList.getItem(item.getItemListID()));
            }
        }
    }

}
