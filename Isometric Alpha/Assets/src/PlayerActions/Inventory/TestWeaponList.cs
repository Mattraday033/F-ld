using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//one plain weapon for each WeaponAppearanceType, handed out by TestScript to check how each one looks
public static class TestWeaponList
{

    public readonly static List<Item> testWeapons = new List<Item>();

    public const string testWeaponLoreDescription = "";
    public const string testWeaponDamageFormula = "1";
    public const string testWeaponCritFormula = "1";
    public const int testWeaponWorth = 1;

    //an item's index is its position in this list, so new items go at the end and a removed item leaves a null behind.
    //The items are built before the list is touched, as building them can lead back into ItemList.init()
    public static void init()
    {
        List<Item> items = new List<Item>()
        {
            none,
            unarmed,
            club,
            javelin,
            knife,
            oneHandedSword,
            oneHandedAxe,
            pickaxe,
            shieldAxe,
            shieldSpear,
            shovel,
            signalTorch,
            spearSimple,
            spearGreat,
            staff,
            twoHandedAxe,
            twoHandedHammer,
            whip,
            special
        };

        testWeapons.Clear();
        testWeapons.AddRange(items);
    }

    #region None
    public const int noneIndex = 0;
    public const string noneKey = "None";
    public static Item none =>
    new Weapon(new ItemListID(ItemList.testListIndex, noneIndex),
                noneKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Harmless,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.None);
    #endregion

    #region Unarmed
    public const int unarmedIndex = 1;
    public const string unarmedKey = "Unarmed";
    public static Item unarmed =>
    new Weapon(new ItemListID(ItemList.testListIndex, unarmedIndex),
                unarmedKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.ThroatJab,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.Unarmed);
    #endregion

    #region Club
    public const int clubIndex = 2;
    public const string clubKey = "Club";
    public static Item club =>
    new Weapon(new ItemListID(ItemList.testListIndex, clubIndex),
                clubKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Wallop,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.Club);
    #endregion

    #region Javelin
    public const int javelinIndex = 3;
    public const string javelinKey = "Javelin";
    public static Item javelin =>
    new Weapon(new ItemListID(ItemList.testListIndex, javelinIndex),
                javelinKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.JavelinThrow,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.Javelin);
    #endregion

    #region Knife
    public const int knifeIndex = 4;
    public const string knifeKey = "Knife";
    public static Item knife =>
    new Weapon(new ItemListID(ItemList.testListIndex, knifeIndex),
                knifeKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.RedKnife,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.Knife);
    #endregion

    #region One Handed Sword
    public const int oneHandedSwordIndex = 5;
    public const string oneHandedSwordKey = "One Handed Sword";
    public static Item oneHandedSword =>
    new Weapon(new ItemListID(ItemList.testListIndex, oneHandedSwordIndex),
                oneHandedSwordKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Slash,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.OneHandedSword);
    #endregion

    #region One Handed Axe
    public const int oneHandedAxeIndex = 6;
    public const string oneHandedAxeKey = "One Handed Axe";
    public static Item oneHandedAxe =>
    new Weapon(new ItemListID(ItemList.testListIndex, oneHandedAxeIndex),
                oneHandedAxeKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Axe,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.OneHandedAxe);
    #endregion

    #region Pickaxe
    public const int pickaxeIndex = 7;
    public const string pickaxeKey = "Pickaxe";
    public static Item pickaxe =>
    new Weapon(new ItemListID(ItemList.testListIndex, pickaxeIndex),
                pickaxeKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Gut,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isTwoHanded,
                weaponAppearanceType: WeaponAppearanceType.Pickaxe);
    #endregion

    #region Shield Axe
    public const int shieldAxeIndex = 8;
    public const string shieldAxeKey = "Shield Axe";
    public static Item shieldAxe =>
    new Weapon(new ItemListID(ItemList.testListIndex, shieldAxeIndex),
                shieldAxeKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Shielded,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.ShieldAxe);
    #endregion

    #region Shield Spear
    public const int shieldSpearIndex = 9;
    public const string shieldSpearKey = "Shield Spear";
    public static Item shieldSpear =>
    new Weapon(new ItemListID(ItemList.testListIndex, shieldSpearIndex),
                shieldSpearKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.BlueShield,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.ShieldSpear);
    #endregion

    #region Shovel
    public const int shovelIndex = 10;
    public const string shovelKey = "Shovel";
    public static Item shovel =>
    new Weapon(new ItemListID(ItemList.testListIndex, shovelIndex),
                shovelKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Dice,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isTwoHanded,
                weaponAppearanceType: WeaponAppearanceType.Shovel);
    #endregion

    #region Signal Torch
    public const int signalTorchIndex = 11;
    public const string signalTorchKey = "Signal Torch";
    public static Item signalTorch =>
    new Weapon(new ItemListID(ItemList.testListIndex, signalTorchIndex),
                signalTorchKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Signaling,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isTwoHanded,
                weaponAppearanceType: WeaponAppearanceType.SignalTorch);
    #endregion

    #region Spear Simple
    public const int spearSimpleIndex = 12;
    public const string spearSimpleKey = "Spear Simple";
    public static Item spearSimple =>
    new Weapon(new ItemListID(ItemList.testListIndex, spearSimpleIndex),
                spearSimpleKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.SpearThrust,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isTwoHanded,
                weaponAppearanceType: WeaponAppearanceType.SpearSimple);
    #endregion

    #region Spear Great
    public const int spearGreatIndex = 13;
    public const string spearGreatKey = "Spear Great";
    public static Item spearGreat =>
    new Weapon(new ItemListID(ItemList.testListIndex, spearGreatIndex),
                spearGreatKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Skewer,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isTwoHanded,
                weaponAppearanceType: WeaponAppearanceType.SpearGreat);
    #endregion

    #region Staff
    public const int staffIndex = 14;
    public const string staffKey = "Staff";
    public static Item staff =>
    new Weapon(new ItemListID(ItemList.testListIndex, staffIndex),
                staffKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Crown,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isTwoHanded,
                weaponAppearanceType: WeaponAppearanceType.Staff);
    #endregion

    #region Two Handed Axe
    public const int twoHandedAxeIndex = 15;
    public const string twoHandedAxeKey = "Two Handed Axe";
    public static Item twoHandedAxe =>
    new Weapon(new ItemListID(ItemList.testListIndex, twoHandedAxeIndex),
                twoHandedAxeKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.AxeSwing,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isTwoHanded,
                weaponAppearanceType: WeaponAppearanceType.TwoHandedAxe);
    #endregion

    #region Two Handed Hammer
    public const int twoHandedHammerIndex = 16;
    public const string twoHandedHammerKey = "Two Handed Hammer";
    public static Item twoHandedHammer =>
    new Weapon(new ItemListID(ItemList.testListIndex, twoHandedHammerIndex),
                twoHandedHammerKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Hammer,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isTwoHanded,
                weaponAppearanceType: WeaponAppearanceType.TwoHandedHammer);
    #endregion

    #region Whip
    public const int whipIndex = 17;
    public const string whipKey = "Whip";
    public static Item whip =>
    new Weapon(new ItemListID(ItemList.testListIndex, whipIndex),
                whipKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Chain,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.Whip,
                materialType: MaterialType.Leather);
    #endregion

    #region Special
    public const int specialIndex = 18;
    public const string specialKey = "Special";
    public static Item special =>
    new Weapon(new ItemListID(ItemList.testListIndex, specialIndex),
                specialKey,
                testWeaponLoreDescription,
                damageFormula: testWeaponDamageFormula,
                critFormula: testWeaponCritFormula,
                icon: IconType.Coordinate,
                rangeTemplate: SelectorTemplate.Single,
                worth: testWeaponWorth,
                isTwoHanded: ItemList.isOneHanded,
                weaponAppearanceType: WeaponAppearanceType.Special);
    #endregion

}
