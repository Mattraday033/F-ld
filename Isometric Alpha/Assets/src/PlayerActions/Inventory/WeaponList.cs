using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class WeaponList
{

    public readonly static List<Item> weapons = new List<Item>();

    //shared by every main hand fist
    public const string dominantFistKey = "Dominant Fist";

    //an item's index is its position in this list, so new items go at the end and a removed item leaves a null behind.
    //The items are built before the list is touched, as building them can lead back into ItemList.init()
    public static void init()
    {
        List<Item> items = new List<Item>()
        {
            cudgel,
            shiv,
            mainHandFist,
            null,               // offHandFistIndex = 3, moved to ArmorList
            mallet,
            lightPick,
            heavyPick,
            bronzeBar,
            null,               // bronzeDirkIndex = 8, moved to ArmorList
            improvedMainHandFist,
            greaterMainHandFist,
            ruinousMainHandFist,
            bronzeGreatspear,
            wornBow,
            fightingCape,
            staff,
            null,               // ancientClawIndex = 16, moved to ArmorList
            null,               // wickedKnifeIndex = 17, moved to ArmorList
            plank,
            sharpRock,
            thinBlade,
            scald,
            whip
        };

        weapons.Clear();
        weapons.AddRange(items);
    }

    #region Cudgel
    public const int cudgelIndex = 0;
    public const string cudgelKey = "Cudgel";
    public const string cudgelLoreDescription = "A wooden club made from a fallen tree branch.";
    public const string cudgelDamageFormula = "2S + 5";
    public const string cudgelCritFormula = "S+D";
    public const int cudgelWorth = 3;
    public static Item cudgel =>
    new Weapon(new WeaponListID(cudgelIndex),
                cudgelKey,
                cudgelLoreDescription,
                damageFormula: cudgelDamageFormula,
                critFormula: cudgelCritFormula,
                icon: IconType.Cudgel,
                rangeTemplate: SelectorTemplate.VerticalOne,
                worth: cudgelWorth,
                isTwoHanded: ItemList.isOneHanded,
                effectAnimationType: EffectAnimationType.Blunt);
    #endregion

    #region Shiv
    public const int shivIndex = 1;
    public const string shivKey = "Shiv";
    public const string shivLoreDescription = "A weapon made from a bronze nail tied to a small piece of wood.";
    public const string shivDamageFormula = "2D + 7";
    public const string shivCritFormula = "3D";
    public const int shivWorth = 3;
    public static Item shiv =>
    new Weapon(new WeaponListID(shivIndex),
                shivKey,
                shivLoreDescription,
                damageFormula: shivDamageFormula,
                critFormula: shivCritFormula,
                icon: IconType.Shiv,
                rangeTemplate: SelectorTemplate.Single,
                worth: shivWorth,
                isTwoHanded: ItemList.isOneHanded,
                effectAnimationType: EffectAnimationType.Pierce);
    #endregion

    #region Main Hand Fist
    public const int mainHandFistIndex = 2;
    public const string mainHandFistDamageFormula = "S+D+W";
    public const string mainHandFistCritFormula = "D+W";
    public static Item mainHandFist =>
    new Fist(new WeaponListID(mainHandFistIndex),
                dominantFistKey,
                ItemList.fistLoreDescription,
                damageFormula: mainHandFistDamageFormula,
                critFormula: mainHandFistCritFormula,
                icon: IconType.FistIcon,
                rangeTemplate: SelectorTemplate.Single);
    #endregion

    #region Mallet
    public const int malletIndex = 4;
    public const string malletKey = "Mallet";
    public const string malletLoreDescription = "A large hammer used to beat pitons into rock walls.";
    public const string malletDamageFormula = "3S + 6";
    public const string malletCritFormula = "D";
    public const int malletWorth = 15;
    public static Item mallet =>
    new Weapon(new WeaponListID(malletIndex),
                malletKey,
                malletLoreDescription,
                damageFormula: malletDamageFormula,
                critFormula: malletCritFormula,
                icon: IconType.Mallet,
                rangeTemplate: SelectorTemplate.HorizontalOne,
                worth: malletWorth,
                isTwoHanded: ItemList.isOneHanded,
                effectAnimationType: EffectAnimationType.Blunt);
    #endregion

    #region Light Pick
    public const int lightPickIndex = 5;
    public const string lightPickKey = "Light Pick";
    public const string lightPickLoreDescription = "A bronze pick meant to be used in one hand.";
    public const string lightPickDamageFormula = "3D + 8";
    public const string lightPickCritFormula = "3D";
    public const int lightPickWorth = 15;
    public static Item lightPick =>
    new Weapon(new WeaponListID(lightPickIndex),
                lightPickKey,
                lightPickLoreDescription,
                damageFormula: lightPickDamageFormula,
                critFormula: lightPickCritFormula,
                icon: IconType.OneHandedPick,
                rangeTemplate: SelectorTemplate.HorizontalOne,
                worth: lightPickWorth,
                isTwoHanded: ItemList.isOneHanded,
                effectAnimationType: EffectAnimationType.Pierce);
    #endregion

    #region Heavy Pick
    public const int heavyPickIndex = 6;
    public const string heavyPickKey = "Heavy Pick";
    public const string heavyPickLoreDescription = "A large bronze pick meant to be used in two hands.";
    public const string heavyPickDamageFormula = "4S + 7";
    public const string heavyPickCritFormula = "D";
    public const int heavyPickWorth = 15;
    public static Item heavyPick =>
    new Weapon(new WeaponListID(heavyPickIndex),
                heavyPickKey,
                heavyPickLoreDescription,
                damageFormula: heavyPickDamageFormula,
                critFormula: heavyPickCritFormula,
                icon: IconType.TwoHandedPick,
                rangeTemplate: SelectorTemplate.HookOne,
                worth: heavyPickWorth,
                isTwoHanded: ItemList.isTwoHanded,
                effectAnimationType: EffectAnimationType.Pierce);
    #endregion

    #region Bronze Bar
    public const int bronzeBarIndex = 7;
    public const string bronzeBarKey = "Bronze Bar";
    public const string bronzeBarLoreDescription = "A long thin bronze ingot. A bit oxidized, but hefty.";
    public const string bronzeBarDamageFormula = "3S + 8";
    public const string bronzeBarCritFormula = "D + 2";
    public const int bronzeBarWorth = 5;
    public static Item bronzeBar =>
    new Weapon(new WeaponListID(bronzeBarIndex),
                bronzeBarKey,
                bronzeBarLoreDescription,
                damageFormula: bronzeBarDamageFormula,
                critFormula: bronzeBarCritFormula,
                icon: IconType.BronzeBar,
                rangeTemplate: SelectorTemplate.HorizontalThree,
                worth: bronzeBarWorth,
                isTwoHanded: ItemList.isTwoHanded,
                effectAnimationType: EffectAnimationType.Blunt,
                weaponAppearanceType: WeaponAppearanceType.Knife);
    #endregion

    #region Improved Main Hand Fist
    public const int improvedMainHandFistIndex = 9;
    public const string improvedMainHandFistDamageFormula = "2W+S+D+4";
    public const string improvedMainHandFistCritFormula = "W+D+2";
    public static Item improvedMainHandFist =>
    new Fist(new WeaponListID(improvedMainHandFistIndex),
                dominantFistKey,
                ItemList.fistLoreDescription,
                damageFormula: improvedMainHandFistDamageFormula,
                critFormula: improvedMainHandFistCritFormula,
                icon: IconType.ImprovedFistIcon,
                rangeTemplate: SelectorTemplate.VerticalOne);
    #endregion

    #region Greater Main Hand Fist
    public const int greaterMainHandFistIndex = 10;
    public const string greaterMainHandFistDamageFormula = "3W+S+D+8";
    public const string greaterMainHandFistCritFormula = "W+D+4";
    public static Item greaterMainHandFist =>
    new Fist(new WeaponListID(greaterMainHandFistIndex),
                dominantFistKey,
                ItemList.fistLoreDescription,
                damageFormula: greaterMainHandFistDamageFormula,
                critFormula: greaterMainHandFistCritFormula,
                icon: IconType.GreaterFistIcon,
                rangeTemplate: SelectorTemplate.BoxOne);
    #endregion

    #region Ruinous Main Hand Fist
    public const int ruinousMainHandFistIndex = 11;
    public const string ruinousMainHandFistDamageFormula = "4W+S+D+16";
    public const string ruinousMainHandFistCritFormula = "W+D+8";
    public static Item ruinousMainHandFist =>
    new Fist(new WeaponListID(ruinousMainHandFistIndex),
                dominantFistKey,
                ItemList.fistLoreDescription,
                damageFormula: ruinousMainHandFistDamageFormula,
                critFormula: ruinousMainHandFistCritFormula,
                icon: IconType.RuinousFistIcon,
                rangeTemplate: SelectorTemplate.Single); //When implementing 6 range selectors, this gets Sextuple Box/Horizontal
    #endregion

    #region Bronze Greatspear
    public const int bronzeGreatspearIndex = 12; // Manse 2F-3b
    public const string bronzeGreatspearKey = "Bronze Greatspear";
    public const string bronzeGreatspearLoreDescription = "A long spear with a bronze tip, made to be wielded in two hands.";
    public const string bronzeGreatspearDamageFormula = "6S+12";
    public const string bronzeGreatspearCritFormula = "S+D";
    public const int bronzeGreatspearWorth = 50;
    public static Item bronzeGreatspear =>
    new Weapon(new WeaponListID(bronzeGreatspearIndex),
                bronzeGreatspearKey,
                bronzeGreatspearLoreDescription,
                damageFormula: bronzeGreatspearDamageFormula,
                critFormula: bronzeGreatspearCritFormula,
                icon: IconType.BronzeSpear,
                rangeTemplate: SelectorTemplate.VerticalThree,
                worth: bronzeGreatspearWorth,
                isTwoHanded: ItemList.isTwoHanded,
                effectAnimationType: EffectAnimationType.Pierce);
    #endregion

    #region Worn Bow
    public const int wornBowIndex = 13; //Manse 2F-2c
    public const string wornBowKey = "Worn Bow";
    public const string wornBowLoreDescription = "This bow is a little weathered, but can still answer the call of it's wielder";
    public const string wornBowDamageFormula = "7D+16";
    public const string wornBowCritFormula = "3D";
    public const int wornBowWorth = 55;
    public static Item wornBow =>
    new Weapon(new WeaponListID(wornBowIndex),
                wornBowKey,
                wornBowLoreDescription,
                damageFormula: wornBowDamageFormula,
                critFormula: wornBowCritFormula,
                icon: IconType.WornBow,
                rangeTemplate: SelectorTemplate.VerticalOne,
                worth: wornBowWorth,
                isTwoHanded: ItemList.isTwoHanded,
                effectAnimationType: EffectAnimationType.Pierce);
    #endregion

    #region Fighting Cape
    public const int fightingCapeIndex = 14; //Pit 1a
    public const string fightingCapeKey = "Fighting Cape";
    public const string fightingCapeLoreDescription = "A cape wrapped around the mainhand, used to both deflect small blows and " +
                                                        "disorient the opponent. Often paired with a dagger in the offhand.";
    public const string fightingCapeDamageFormula = "3C+4";
    public const string fightingCapeCritFormula = "C";
    public const int fightingCapeWorth = 35;
    public static Item fightingCape =>
    new Weapon(new WeaponListID(fightingCapeIndex),
                fightingCapeKey,
                fightingCapeLoreDescription,
                damageFormula: fightingCapeDamageFormula,
                critFormula: fightingCapeCritFormula,
                icon: IconType.Cape,
                rangeTemplate: SelectorTemplate.Single,
                worth: fightingCapeWorth,
                isTwoHanded: ItemList.isOneHanded,
                effectAnimationType: EffectAnimationType.Slash);
    #endregion

    #region Staff
    public const int staffIndex = 15; //Mine lvl 2 6 (wisdom room)
    public const string staffKey = "Staff";
    public const string staffLoreDescription = "A weathered length of oak-spar. It would serve as well as a walking aid or a bludgeon.";
    public const string staffDamageFormula = "W+12";
    public const string staffCritFormula = "D+W";
    public const int staffWorth = 10;
    public static Item staff =>
    new Staff(new WeaponListID(staffIndex),
                staffKey,
                staffLoreDescription,
                damageFormula: staffDamageFormula,
                critFormula: staffCritFormula,
                icon: IconType.Staff,
                rangeTemplate: SelectorTemplate.HorizontalOne,
                worth: staffWorth,
                isTwoHanded: ItemList.isTwoHanded);
    #endregion

    #region Plank
    public const int plankIndex = 18;
    public const string plankKey = "Plank";
    public const string plankLoreDescription = "A long piece of wood, pulled from a shack wall. Poorly balanced, but it'll do in a pinch.";
    public const string plankDamageFormula = "2W + 2";
    public const string plankCritFormula = "W+D";
    public const int plankWorth = 3;
    public static Item plank =>
    new Staff(new WeaponListID(plankIndex),
                plankKey,
                plankLoreDescription,
                damageFormula: plankDamageFormula,
                critFormula: plankCritFormula,
                icon: IconType.Plank,
                rangeTemplate: SelectorTemplate.Single,
                worth: plankWorth,
                isTwoHanded: ItemList.isOneHanded);
    #endregion

    #region Sharp Rock
    public const int sharpRockIndex = 19;
    public const string sharpRockKey = "Sharp Rock";
    public const string sharpRockLoreDescription = "A stone, chipped to have a meager edge. ";
    public const string sharpRockDamageFormula = "2C + 3";
    public const string sharpRockCritFormula = "C+D";
    public const int sharpRockWorth = 1;
    public static Item sharpRock =>
    new Weapon(new WeaponListID(sharpRockIndex),
                sharpRockKey,
                sharpRockLoreDescription,
                damageFormula: sharpRockDamageFormula,
                critFormula: sharpRockCritFormula,
                icon: IconType.SharpRock,
                rangeTemplate: SelectorTemplate.Single,
                worth: sharpRockWorth,
                isTwoHanded: ItemList.isOneHanded,
                effectAnimationType: EffectAnimationType.Pierce);
    #endregion

    #region Bronze Thin-Blade
    public const int thinBladeIndex = 20;
    public const string thinBladeKey = "Bronze <nobr>Thin-Blade</nobr>";
    public const string thinBladeLoreDescription = "A long, slender, double-edged blade with no crossguard. Favored by swordsmen for " +
                                                    "its long reach, they are either wielded solo or with a matching dagger.";
    public const string thinBladeDamageFormula = "2W+2D+6";
    public const string thinBladeCritFormula = "D+W+1";
    public const int thinBladeWorth = 55;
    public static Item thinBlade =>
    new StanceWeapon(new WeaponListID(thinBladeIndex),
                        thinBladeKey,
                        thinBladeLoreDescription,
                        damageFormula: thinBladeDamageFormula,
                        critFormula: thinBladeCritFormula,
                        icon: IconType.Thinblade,
                        rangeTemplate: SelectorTemplate.VerticalOne,
                        worth: thinBladeWorth,
                        isTwoHanded: ItemList.isOneHanded,
                        effectAnimationType: EffectAnimationType.Slash);
    #endregion

    #region Scald
    public const int scaldIndex = 21;
    public const string scaldKey = "Scald";
    public const string scaldLoreDescription = "Kende's trusty frying pan. Those struck with it come away burned.";
    public const string scaldDamageFormula = "2S+2D+2C+9";
    public const string scaldCritFormula = "S+D+C";
    public const int scaldWorth = 75;
    public static Item scald =>
    new Weapon(new WeaponListID(scaldIndex),
                scaldKey,
                scaldLoreDescription,
                damageFormula: scaldDamageFormula,
                critFormula: scaldCritFormula,
                icon: IconType.FryingPan,
                rangeTemplate: SelectorTemplate.HorizontalOne,
                worth: scaldWorth,
                isTwoHanded: ItemList.isOneHanded,
                effectAnimationType: EffectAnimationType.Blunt,
                traitToApply: TraitList.roasted);
    #endregion

    #region Whip
    public const int whipIndex = 22;
    public const string whipKey = "Whip";
    public const string whipLoreDescription = "A coiled snake of pain.";
    public const string whipDamageFormula = "2S+2D+10";
    public const string whipCritFormula = "S+D";
    public const int whipWorth = 35;
    public static Item whip =>
    new Weapon(new WeaponListID(whipIndex),
                whipKey,
                whipLoreDescription,
                damageFormula: whipDamageFormula,
                critFormula: whipCritFormula,
                icon: IconType.Whip,
                rangeTemplate: SelectorTemplate.VerticalThree,
                worth: whipWorth,
                isTwoHanded: ItemList.isOneHanded,
                effectAnimationType: EffectAnimationType.Slash,
                traitToApply: TraitList.wounded,
                materialType: MaterialType.Leather);
    #endregion

}
