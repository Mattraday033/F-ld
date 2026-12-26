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

    //The items are built before the list is touched, as building them can lead back into ItemList.init()
    public static void init()
    {
        List<Item> items = new List<Item>();

        addTestWeapon(items, WeaponAppearanceType.None, IconType.Harmless, ItemList.isOneHanded);
        addTestWeapon(items, WeaponAppearanceType.Unarmed, IconType.ThroatJab, ItemList.isOneHanded);
        addTestWeapon(items, WeaponAppearanceType.Club, IconType.Wallop, ItemList.isOneHanded);
        addTestWeapon(items, WeaponAppearanceType.Javelin, IconType.JavelinThrow, ItemList.isOneHanded);
        addTestWeapon(items, WeaponAppearanceType.Knife, IconType.RedKnife, ItemList.isOneHanded);
        addTestWeapon(items, WeaponAppearanceType.OneHandedSword, IconType.Slash, ItemList.isOneHanded);
        addTestWeapon(items, WeaponAppearanceType.OneHandedAxe, IconType.Axe, ItemList.isOneHanded);
        addTestWeapon(items, WeaponAppearanceType.Pickaxe, IconType.Gut, ItemList.isTwoHanded);
        addTestWeapon(items, WeaponAppearanceType.ShieldAxe, IconType.Shielded, ItemList.isOneHanded);
        addTestWeapon(items, WeaponAppearanceType.ShieldSpear, IconType.BlueShield, ItemList.isOneHanded);
        addTestWeapon(items, WeaponAppearanceType.Shovel, IconType.Dice, ItemList.isTwoHanded);
        addTestWeapon(items, WeaponAppearanceType.SignalTorch, IconType.Signaling, ItemList.isTwoHanded);
        addTestWeapon(items, WeaponAppearanceType.SpearSimple, IconType.SpearThrust, ItemList.isTwoHanded);
        addTestWeapon(items, WeaponAppearanceType.SpearGreat, IconType.Skewer, ItemList.isTwoHanded);
        addTestWeapon(items, WeaponAppearanceType.Staff, IconType.Crown, ItemList.isTwoHanded);
        addTestWeapon(items, WeaponAppearanceType.TwoHandedAxe, IconType.AxeSwing, ItemList.isTwoHanded);
        addTestWeapon(items, WeaponAppearanceType.TwoHandedHammer, IconType.Hammer, ItemList.isTwoHanded);
        addTestWeapon(items, WeaponAppearanceType.Whip, IconType.Chain, ItemList.isOneHanded);
        addTestWeapon(items, WeaponAppearanceType.Special, IconType.Coordinate, ItemList.isOneHanded);

        testWeapons.Clear();
        testWeapons.AddRange(items);
    }

    //the item's index is its position in the list, so saves always load the same weapon back
    private static void addTestWeapon(List<Item> items, WeaponAppearanceType weaponAppearanceType, IconType icon, bool isTwoHanded)
    {
        items.Add(new Weapon(new ItemListID(ItemList.testListIndex, items.Count),
                                weaponAppearanceType.ToFriendlyString(),
                                testWeaponLoreDescription,
                                damageFormula: testWeaponDamageFormula,
                                critFormula: testWeaponCritFormula,
                                icon: icon,
                                rangeTemplate: SelectorTemplate.Single,
                                worth: testWeaponWorth,
                                isTwoHanded: isTwoHanded,
                                weaponAppearanceType: weaponAppearanceType));
    }

}
