using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class PartyMemberList
{

    private const string biffName = "Biff the Understudy";

    private const int higherStrength = 2;
    private const int higherDexterity = 2;
    private const int higherWisdom = 2;
    private const int higherCharisma = 2;
    private const int normalStat = 1;


    private readonly static EquippableItem[] thatchStartingArmor = new EquippableItem[] {
                                                                                    null, 
                                                                                    null, 
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.slaveRagsIndex)) as EquippableItem,
                                                                                    null, 
                                                                                    null, 
                                                                                    null
                                                                                    };

    private readonly static EquippableItem[] carterStartingArmor = new EquippableItem[] {
                                                                                    null, 
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.minersHelmetIndex)) as EquippableItem,
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.slaveRagsIndex)) as EquippableItem,
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.clothGlovesIndex)) as EquippableItem,
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.rottenSandalsIndex)) as EquippableItem,
                                                                                    null
                                                                                    };

    private readonly static EquippableItem[] nandorStartingArmor = new EquippableItem[] {
                                                                                    null, 
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.minersHelmetIndex)) as EquippableItem,
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.slaveRagsIndex)) as EquippableItem,
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.leatherGlovesIndex)) as EquippableItem,
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.rottenSandalsIndex)) as EquippableItem,
                                                                                    null
                                                                                    };

    private readonly static EquippableItem[] weftStartingArmor = new EquippableItem[] {
                                                                                    null, 
                                                                                    null,
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.servantsClothesIndex)) as EquippableItem,
                                                                                    null,
                                                                                    null,
                                                                                    null
                                                                                    };

    private readonly static EquippableItem[] gasparStartingArmor = new EquippableItem[] {
                                                                                    null, 
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.bronzeHelmetIndex)) as EquippableItem,
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.bronzeCuirassIndex)) as EquippableItem,
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.leatherGlovesIndex)) as EquippableItem,
                                                                                    ItemList.getItem(new ArmorListID(ArmorList.leatherBootsIndex)) as EquippableItem,
                                                                                    null
                                                                                    };


    public static PartyMember getResetPartyMember(string allyName)
    {
        CombatActionList.initialize();

        switch (allyName)
        {
            case NPCNameList.carter:

                PartyMember carter = new PartyMember(new AllyStats(NPCNameList.carter, normalStat, higherDexterity, normalStat, normalStat));

                carter.stats.combatActionArray = new CombatActionArray(carter.stats, Dexterity.getStartingActions(carter.stats));
                carter.stats.combatActionArray.equipCombatAction(new Attack(carter.stats, ItemList.getItem(ItemList.weaponsListIndex, WeaponList.lightPickIndex) as Weapon), 0, removeItem: false, skipUIUpdate: true);
                carter.stats.setEquippedItems(new EquippedItems(carter.stats, carterStartingArmor));

                return carter;

            case NPCNameList.gaspar:
                PartyMember gaspar = new PartyMember(new AllyStats(NPCNameList.gaspar, higherStrength, higherDexterity, normalStat, normalStat));

                gaspar.stats.combatActionArray = new CombatActionArray(gaspar.stats, new CombatAction[] { null, CombatActionList.getCombatAction(gaspar.stats,"d-2-1"), CombatActionList.getCombatAction(gaspar.stats,"s-2-1"), CombatActionList.getCombatAction(gaspar.stats,"s-2-1"), null, null, null, null, CombatActionList.getCombatAction(gaspar.stats, "d-2-2"), null, null, null });
                gaspar.stats.combatActionArray.equipCombatAction(new Attack(gaspar.stats, ItemList.getItem(ItemList.weaponsListIndex, WeaponList.whipIndex) as Weapon), 0, removeItem: false, skipUIUpdate: true);
                gaspar.stats.setEquippedItems(new EquippedItems(gaspar.stats, gasparStartingArmor));
                gaspar.stats.setLevel(Constants.sizeTwo);

                return gaspar;

            case NPCNameList.nandor:

                PartyMember nandor = new PartyMember(new AllyStats(NPCNameList.nandor, normalStat, normalStat, higherWisdom, normalStat));

                nandor.stats.combatActionArray = new CombatActionArray(nandor.stats, Wisdom.getStartingActions(nandor.stats));
                nandor.stats.setEquippedItems(new EquippedItems(nandor.stats, nandorStartingArmor));

                return nandor;
                
            case NPCNameList.thatch:

                PartyMember thatch = new PartyMember(new AllyStats(NPCNameList.thatch, higherStrength, normalStat, normalStat, normalStat));

                thatch.stats.combatActionArray = new CombatActionArray(thatch.stats, Strength.getStartingActions(thatch.stats));
                thatch.stats.combatActionArray.equipCombatAction(new Attack(thatch.stats, ItemList.getItem(ItemList.weaponsListIndex, WeaponList.cudgelIndex) as Weapon), 0, removeItem: false, skipUIUpdate: true);
                thatch.stats.setEquippedItems(new EquippedItems(thatch.stats, thatchStartingArmor));

                return thatch;

            case NPCNameList.weft:

                PartyMember weft = new PartyMember(new AllyStats(NPCNameList.weft, normalStat, normalStat, normalStat, higherCharisma));

                weft.stats.combatActionArray = new CombatActionArray(weft.stats, Charisma.getStartingActions(weft.stats));
                weft.stats.combatActionArray.equipCombatAction(new Attack(weft.stats, ItemList.getItem(ItemList.weaponsListIndex, WeaponList.sharpRockIndex) as Weapon), 0, removeItem: false, skipUIUpdate: true);
                weft.stats.setEquippedItems(new EquippedItems(weft.stats, weftStartingArmor));

                return weft;
        }

        PartyMember defaultPartyMember = getResetPartyMember(NPCNameList.carter);

        defaultPartyMember.stats.characterName = biffName;

        return defaultPartyMember;
    }

    public static Dictionary<CharacterAnimationType, SFXType> getAudioDictionary(string allyName)
    {
        if(allyName == null || allyName.Contains(PartyManager.playerMarker))
        {
            return AnimationSFXDictionaryList.playerHumanAudioDictionary;
        }

        switch (allyName)
        {
            case NPCNameList.gaspar:
            case NPCNameList.overseerGaspar:
                return AnimationSFXDictionaryList.whipAudioDictionary;
            default:
                return AnimationSFXDictionaryList.maleHumanAudioDictionary;
        }
    }

    public static bool characterIsPartyMember(string name)
    {
        return !getResetPartyMember(name).uniqueName.Equals(biffName);
    }
}
