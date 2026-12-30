using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ArmorList
{

    public readonly static List<Item> armor = new List<Item>();

    #region Shared Key Parts
    private const string helmetSuffix = "Helmet";
    private const string armorSuffix = "Armor";
    private const string glovesSuffix = "Gloves";
    private const string bootsSuffix = "Boots";

    //not used by any armor yet
    private const string torsoSuffix = "Torso";
    private const string guantletsSuffix = "Gauntlets";

    private const string salvagedGuardSetPrefix = "Salvaged Guard ";
    public const string leatherSetPrefix = "Leather ";
    public const string bronzeSetPrefix = "Bronze ";
    #endregion

    //an item's index is its position in this list, so new items go at the end.
    //The items are built before the list is touched: the first armor built creates Armor.worthStatsSource, which can lead
    //back into ItemList.init() through PartyMemberList. That's also why the items are properties and not readonly fields,
    //which would still be null when read from there
    public static void init()
    {
        List<Item> items = new List<Item>()
        {
            slaveRags,
            clothGloves,
            rottenSandals,
            potLid,
            minersHelmet,
            leatherGloves,
            paddedArmor,
            thatchNecklace,
            martialArtistsBelt,
            wardensShield,
            silverSpoon,
            leatherBoots,
            bronzeHelmet,
            bronzeCuirass,
            salvagedGuardHelm,
            salvagedGuardArmor,
            salvagedGuardGloves,
            salvagedGuardBoots,
            luckyTalisman,
            delversDream,
            cookingPot,
            bronzeBadge,
            plumedHelmet,
            offHandFist,
            bronzeDirk,
            ancientClaw,
            wickedKnife,
            leatherArmor,
            signalTorch,
            servantsClothes,
            unsentLetters,
            pagesLetterOpener,
            priestsShawl
        };

        armor.Clear();
        armor.AddRange(items);
    }

    #region Slave Rags
    public const int slaveRagsIndex = 0;
    public const string slaveRagsKey = "Slave Rags";
    public const string slaveRagsLoreDescription = "A set of ratty burlap tunic and pants.";
    public static Item slaveRags =>
    new TierZeroBody(new ArmorListID(slaveRagsIndex),
                        slaveRagsKey,
                        slaveRagsLoreDescription);
    #endregion

    #region Cloth Gloves
    public const int clothGlovesIndex = 1;
    public const string clothGlovesKey = "Cloth " + glovesSuffix;
    public const string clothGlovesLoreDescription = "Gloves made of a thick cloth. Useful for hard labor.";
    public static Item clothGloves =>
    new TierZeroHands(new ArmorListID(clothGlovesIndex),
                        clothGlovesKey,
                        clothGlovesLoreDescription);
    #endregion

    #region Rotten Sandals
    public const int rottenSandalsIndex = 2;
    private const string sandalsSuffix = "Sandals";
    public const string rottenSandalsKey = "Rotten " + sandalsSuffix;
    public const string rottenSandalsLoreDescription = "A pair of ankle high leather sandals whose soles have seen better days.";
    public static Item rottenSandals =>
    new TierZeroFeet(new ArmorListID(rottenSandalsIndex),
                        rottenSandalsKey,
                        rottenSandalsLoreDescription);
    #endregion

    #region Pot Lid
    public const int potLidIndex = 3;
    public const string potLidKey = "Pot Lid";
    public const string potLidLoreDescription = "The lid to a large bronze cauldron, sufficiently sturdy and wide to be used " +
                                                "as a haphazard shield.";
    public static Item potLid =>
    new TierZeroShield(new ArmorListID(potLidIndex),
                        potLidKey,
                        potLidLoreDescription);
    #endregion

    #region Miner's Helmet
    public const int minersHelmetIndex = 4;
    public const string minersHelmetKey = "Miner's " + helmetSuffix;
    public const string minersHelmetLoreDescription = "A copper head cover with a thin layer of cloth padding inside. Useful for " +
                                                        "protecting against the odd bat or falling rock, but not much else.";
    public static Item minersHelmet =>
    new TierZeroHelmet(new ArmorListID(minersHelmetIndex),
                        minersHelmetKey,
                        minersHelmetLoreDescription);
    #endregion

    #region Leather Gloves
    public const int leatherGlovesIndex = 5;
    public const string leatherGlovesKey = leatherSetPrefix + glovesSuffix;
    public const string leatherGlovesLoreDescription = "Gloves made to be worn with armor, but still suitable for protecting the " +
                                                        "hands during hard labor.";
    public static Item leatherGloves =>
    new TierOneHands(new ArmorListID(leatherGlovesIndex),
                        leatherGlovesKey,
                        leatherGlovesLoreDescription);
    #endregion

    #region Padded Armor
    public const int paddedArmorIndex = 6;
    public const string paddedSetPrefix = "Padded ";
    public const string paddedArmorKey = paddedSetPrefix + armorSuffix;
    public const string paddedArmorLoreDescription = "Armor made of heavy cloth. It feels sturdier than it sounds.";
    public static Item paddedArmor =>
    new TierOneBody(new ArmorListID(paddedArmorIndex),
                    paddedArmorKey,
                    paddedArmorLoreDescription,
                    cloakType: CloakType.Cloak_Lovashi_Short);
    #endregion

    #region Thatch's Silver Necklace
    public const int thatchNecklaceIndex = 7;
    public const string thatchNecklaceKey = "Thatch's Silver Necklace";
    public const string thatchNecklaceLoreDescription = "A necklace made of a silver medalion attached to a thin silver chain. A sun " +
                                                        "rising over the horizon is etched into the medalion's disk.";
    public static Item thatchNecklace =>
    new Trinket(new ArmorListID(thatchNecklaceIndex),
                thatchNecklaceKey,
                thatchNecklaceLoreDescription);
    #endregion

    #region Martial Artist's Belt
    public const int martialArtistsBeltIndex = 8; // Manse 1F-3e
    public const string martialArtistsBeltKey = "Martial Artist's Belt";
    public const string martialArtistsBeltLoreDescription = "A simple belt made of rope. Unadorned and unburdened.";
    public const string martialArtistsBeltDamageFormula = "2W+6";
    public static Item martialArtistsBelt =>
    new Trinket(new ArmorListID(martialArtistsBeltIndex),
                martialArtistsBeltKey,
                martialArtistsBeltLoreDescription,
                damageFormula: martialArtistsBeltDamageFormula);
    #endregion

    #region Warden's Shield
    public const int wardensShieldIndex = 9; //Pit 1b
    public const string wardensShieldKey = "Warden's Shield";
    public const string wardensShieldLoreDescription = "A shield made from bands of bronze fitted over a hard wooden core.";
    public static Item wardensShield =>
    new TierOneShield(new ArmorListID(wardensShieldIndex),
                        wardensShieldKey,
                        wardensShieldLoreDescription);
    #endregion

    #region Silver Spoon
    public const int silverSpoonIndex = 10; //Pit 1a
    public const string silverSpoonKey = "Silver Spoon";
    public const string silverSpoonLoreDescription = "The holder of this spoon accumulates wealth at a faster rate. Monsters drop 20% more gold.";
    public static Item silverSpoon =>
    new Trinket(new ArmorListID(silverSpoonIndex),
                silverSpoonKey,
                silverSpoonLoreDescription);
    #endregion

    #region Leather Boots
    public const int leatherBootsIndex = 11; // Manse 1F-2a
    public const string leatherBootsKey = leatherSetPrefix + bootsSuffix;
    public const string leatherBootsLoreDescription = "Solid boots made of cowhide. Meant to be worn with armor.";
    public static Item leatherBoots =>
    new TierOneFeet(new ArmorListID(leatherBootsIndex),
                    leatherBootsKey,
                    leatherBootsLoreDescription);
    #endregion

    #region Bronze Cavalry Helmet
    public const int bronzeHelmetIndex = 12; // Manse 2f-Stockroom
    private const string cavalryArmorDescriptor = "Cavalry ";
    public const string bronzeCavalryHelmetKey = bronzeSetPrefix + cavalryArmorDescriptor + helmetSuffix;
    public const string bronzeHelmetLoreDescription = "A bronze helmet in the Lovashi style. Well padded and comfortable to wear.";
    public static Item bronzeHelmet =>
    new TierOneHelmet(new ArmorListID(bronzeHelmetIndex),
                        bronzeCavalryHelmetKey,
                        bronzeHelmetLoreDescription);
    #endregion

    #region Bronze Cuirass
    public const int bronzeCuirassIndex = 13; // Manse 1F-1c
    private const string cuirassSuffix = "Cuirass";
    public const string bronzeCuirassKey = bronzeSetPrefix + cuirassSuffix;
    public const string bronzeCuirassLoreDescription = "Armor made of interlocking bronze scales.";
    public static Item bronzeCuirass =>
    new TierTwoBody(new ArmorListID(bronzeCuirassIndex),
                    bronzeCuirassKey,
                    bronzeCuirassLoreDescription);
    #endregion

    #region Salvaged Guard Helm
    public const int salvagedGuardHelmIndex = 14;
    private const string helmSuffix = "Helm";
    public const string salvagedGuardHelmKey = salvagedGuardSetPrefix + helmSuffix;
    public const string salvagedGuardHelmLoreDescription = "A helm taken from a slain guard. Buff out that dent and it's good as new.";
    public static Item salvagedGuardHelm =>
    new TierOneHelmet(new ArmorListID(salvagedGuardHelmIndex),
                        salvagedGuardHelmKey,
                        salvagedGuardHelmLoreDescription);
    #endregion

    #region Salvaged Guard Armor
    public const int salvagedGuardArmorIndex = 15;
    public const string salvagedGuardArmorKey = salvagedGuardSetPrefix + armorSuffix;
    public const string salvagedGuardArmorLoreDescription = "A set of armor stripped off a dead guard. Don't mind whatever that smell is.";
    public static Item salvagedGuardArmor =>
    new TierOneBody(new ArmorListID(salvagedGuardArmorIndex),
                    salvagedGuardArmorKey,
                    salvagedGuardArmorLoreDescription);
    #endregion

    #region Salvaged Guard Gloves
    public const int salvagedGuardGlovesIndex = 16;
    public const string salvagedGuardGlovesKey = salvagedGuardSetPrefix + glovesSuffix;
    public const string salvagedGuardGlovesLoreDescription = "A pair of gloves taken from a guard's cold, dead hands.";
    public static Item salvagedGuardGloves =>
    new TierOneHands(new ArmorListID(salvagedGuardGlovesIndex),
                        salvagedGuardGlovesKey,
                        salvagedGuardGlovesLoreDescription);
    #endregion

    #region Salvaged Guard Boots
    public const int salvagedGuardBootsIndex = 17;
    public const string salvagedGuardBootsKey = salvagedGuardSetPrefix + bootsSuffix;
    public const string salvagedGuardBootsLoreDescription = "A pair of boots taken from a dead guard. His soles have left his body.";
    public static Item salvagedGuardBoots =>
    new TierOneFeet(new ArmorListID(salvagedGuardBootsIndex),
                    salvagedGuardBootsKey,
                    salvagedGuardBootsLoreDescription);
    #endregion

    #region Lucky Talisman
    public const int luckyTalismanIndex = 18;
    public const string luckyTalismanKey = "Lucky Talisman";
    public const string luckyTalismanLoreDescription = "András's lucky talisman. Let's hope it serves you better than it served him.";
    public const string luckyTalismanDamageFormula = "4";
    public const string luckyTalismanCritFormula = "2";
    public static Item luckyTalisman =>
    new Trinket(new ArmorListID(luckyTalismanIndex),
                luckyTalismanKey,
                luckyTalismanLoreDescription,
                damageFormula: luckyTalismanDamageFormula,
                critFormula: luckyTalismanCritFormula);
    #endregion

    #region Delver's Dream
    public const int delversDreamIndex = 19;
    public const string delversDreamKey = "Delver's Dream";
    public const string delversDreamLoreDescription = "A gem, finely cut, with a deep blue hue. The longer you stare, the more certain " +
                                                        "you become that you do not hold the gem, but it holds you.";
    public static Item delversDream =>
    new Trinket(new ArmorListID(delversDreamIndex),
                delversDreamKey,
                delversDreamLoreDescription);
    #endregion

    #region Cooking Pot
    public const int cookingPotIndex = 20;
    public const string cookingPotKey = "Cooking Pot";
    public const string cookingPotLoreDescription = "A pot from the kitchens. Worn about the head, it could provide some meager protection.";
    public static Item cookingPot =>
    new TierOneHelmet(new ArmorListID(cookingPotIndex),
                        cookingPotKey,
                        cookingPotLoreDescription);
    #endregion

    #region Bronze Badge
    public const int bronzeBadgeIndex = 21;
    public const string bronzeBadgeKey = "Bronze Badge";
    public const string bronzeBadgeLoreDescription = "This bronze badge looks bruised and worn, as if it was just pulled from a fire.";
    public static Item bronzeBadge =>
    new Trinket(new ArmorListID(bronzeBadgeIndex),
                bronzeBadgeKey,
                bronzeBadgeLoreDescription);
    #endregion

    #region Ancient Plumed Helmet
    public const int plumedHelmetIndex = 22;
    public const string plumedHelmetKey = "Ancient Plumed " + helmetSuffix;
    public const string plumedHelmetLoreDescription = "A battered helmet, with a ragged plume made of hair from an unknown beast.";
    public static Item plumedHelmet =>
    new TierOneHelmet(new ArmorListID(plumedHelmetIndex),
                        plumedHelmetKey,
                        plumedHelmetLoreDescription);
    #endregion

    #region Off Hand Fist
    public const int offHandFistIndex = 23;
    public const string fistKey = "Fist";
    public const string offHandFistDamageFormula = "S+D+W";
    public const string offHandFistCritFormula = "D+W";
    public static Item offHandFist =>
    new OffHandFist(new ArmorListID(offHandFistIndex),
                    fistKey,
                    ItemList.fistLoreDescription,
                    damageFormula: offHandFistDamageFormula,
                    critFormula: offHandFistCritFormula);
    #endregion

    #region Bronze Dirk
    public const int bronzeDirkIndex = 24;
    public const string bronzeDirkKey = bronzeSetPrefix + "Dirk";
    public const string bronzeDirkLoreDescription = "A curved bronze blade, held in the off hand.";
    public const string bronzeDirkDamageFormula = "S + D + 3";
    public const string bronzeDirkCritFormula = "D+2";
    public static Item bronzeDirk =>
    new OffHandWeapon(new ArmorListID(bronzeDirkIndex),
                        bronzeDirkKey,
                        bronzeDirkLoreDescription,
                        damageFormula: bronzeDirkDamageFormula,
                        critFormula: bronzeDirkCritFormula,
                        icon: IconType.CurvedDagger);
    #endregion

    #region Ancient Claw
    public const int ancientClawIndex = 25; //Pit 2c
    public const string ancientClawKey = "Ancient Claw";
    public const string ancientClawLoreDescription = "This battered gauntlet has sharp spikes protruding from its knuckles, which immitate " +
                                                        "an animal's claw. Its main use is to catch and hold an opponent, helping to line " +
                                                        "up a strike from your other hand or an ally.";
    public const string ancientClawDamageFormula = "2S + 2D + 3";
    public const string ancientClawCritFormula = "D+2";
    public static Item ancientClaw =>
    new OffHandWeapon(new ArmorListID(ancientClawIndex),
                        ancientClawKey,
                        ancientClawLoreDescription,
                        damageFormula: ancientClawDamageFormula,
                        critFormula: ancientClawCritFormula,
                        icon: IconType.Claw);
    #endregion

    #region Wicked Knife
    public const int wickedKnifeIndex = 26; //Mine lvl 2 5b (dexterity room)
    public const string wickedKnifeKey = "Wicked Knife";
    public const string wickedKnifeLoreDescription = "A barbed knife, meant for gouging.";
    public const string wickedKnifeDamageFormula = "2D + 3";
    public const string wickedKnifeCritFormula = "2D + 1";
    public static Item wickedKnife =>
    new OffHandWeapon(new ArmorListID(wickedKnifeIndex),
                        wickedKnifeKey,
                        wickedKnifeLoreDescription,
                        damageFormula: wickedKnifeDamageFormula,
                        critFormula: wickedKnifeCritFormula,
                        icon: IconType.WickedKnife);
    #endregion

    #region Leather Armor
    public const int leatherArmorIndex = 27;
    public const string leatherArmorKey = leatherSetPrefix + armorSuffix;
    public const string leatherArmorLoreDescription = "Leather pads of tanned oxhide that cover the torso.";
    public static Item leatherArmor =>
    new TierOneBody(new ArmorListID(leatherArmorIndex),
                    leatherArmorKey,
                    leatherArmorLoreDescription);
    #endregion

    #region Signal Torch
    public const int signalTorchIndex = 28;
    public const string signalTorchKey = "Signal Torch";
    public const string signalTorchLoreDescription = "A large torch used to direct archers in combat.";
    public static Item signalTorch =>
    new Trinket(new ArmorListID(signalTorchIndex),
                signalTorchKey,
                signalTorchLoreDescription);
    #endregion

    #region Servants Clothes
    public const int servantsClothesIndex = 29;
    public const string servantsClothesKey = "Servants Clothes";
    public const string servantsClothesLoreDescription = "A plain robe, bleached white and paired with a colored sash.";
    public static Item servantsClothes =>
    new TierZeroBody(new ArmorListID(servantsClothesIndex),
                        servantsClothesKey,
                        servantsClothesLoreDescription);
    #endregion

    #region Unsent Letters
    public const int unsentLettersIndex = 30;
    public const string unsentLettersKey = "Unsent Letters";
    public const string unsentLettersLoreDescription = "A small trove of paper scraps, scribbled with charcoal. Each contains a journal " +
                                                        "entry, addressed from Dezso to a woman named 'Teréz'. Scattered across these " +
                                                        "smudged and grimy pages are one man's affection, fear, and loneliness.";
    public static Item unsentLetters =>
    new Trinket(new ArmorListID(unsentLettersIndex),
                unsentLettersKey,
                unsentLettersLoreDescription);
    #endregion

    #region Page's Letter Opener
    public const int pagesLetterOpenerIndex = 31;
    public const string pagesLetterOpenerKey = "Page's Letter Opener";
    public const string pagesLetterOpenerLoreDescription = "A sturdy little knife. Perfect for cutting the twine on a missive, or cleaning one's nails.";
    public const string pagesLetterOpenerDamageFormula = "D+C+2";
    public const string pagesLetterOpenerCritFormula = "D+C";
    public static Item pagesLetterOpener =>
    new OffHandWeapon(new ArmorListID(pagesLetterOpenerIndex),
                        pagesLetterOpenerKey,
                        pagesLetterOpenerLoreDescription,
                        damageFormula: pagesLetterOpenerDamageFormula,
                        critFormula: pagesLetterOpenerCritFormula,
                        icon: IconType.LetterOpener);
    #endregion

    #region Priest's Shawl
    public const int priestsShawlIndex = 32;
    public const string priestsShawlKey = "Priest's Shawl";
    public const string priestsShawlLoreDescription = "The cover of a Lovashi priest. Made of simple cloth, and dyed a faded blue and yellow.";
    public static Item priestsShawl =>
    new TierOneHelmet(new ArmorListID(priestsShawlIndex),
                        priestsShawlKey,
                        priestsShawlLoreDescription);
    #endregion

}
