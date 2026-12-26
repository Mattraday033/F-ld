using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UsableItemList
{

    public readonly static List<Item> usableItems = new List<Item>();

    //an item's index is its position in this list, so new items go at the end.
    //The items are built before the list is touched, as building them can lead back into ItemList.init()
    public static void init()
    {
        List<Item> items = new List<Item>()
        {
            rations,
            bandages,
            thistleTea,
            properFood,
            chokegrassBomb,
            chew,
            rockCake,
            horseFlesh
        };

        usableItems.Clear();
        usableItems.AddRange(items);
    }

    #region Rations
    public const int rationsIndex = 0;
    public const string rationsKey = "Rations";
    public const string rationsLoreDescription = "Moldy bread and grimy pemmican.";
    public const int rationsWorth = 5;
    public const int rationsHealingAmount = 30;
    public static Item rations =>
    new HealingItem(new ItemListID(ItemList.usableItemListIndex, rationsIndex),
                    rationsKey,
                    rationsLoreDescription,
                    IconType.Rations,
                    worth: rationsWorth,
                    amountToHeal: rationsHealingAmount,
                    OOCOnUseSFX: AudioClipList.playEatingSFX);
    #endregion

    #region Bandages
    public const int bandagesIndex = 1;
    public const string bandagesKey = "Bandages";
    public const string bandagesLoreDescription = "Wrappings made from a coarse, firm cloth.";
    public const string bandagesUseDescription = "Used to remove all " + nameof(TraitType.Wound) + " Traits from a friendly target.";
    public const int bandagesWorth = 15;
    public static Item bandages =>
    new RestorationItem(new ItemListID(ItemList.usableItemListIndex, bandagesIndex),
                        bandagesKey,
                        bandagesLoreDescription,
                        bandagesUseDescription,
                        IconType.Bandages,
                        worth: bandagesWorth,
                        rangeTemplate: SelectorTemplate.BoxThree,
                        traitTypeToRemove: TraitType.Wound);
    #endregion

    #region Thistle Tea
    public const int thistleTeaIndex = 2;
    public const string thistleTeaKey = "Thistle Tea";
    public const string thistleTeaLoreDescription = "Tea made from the flower of local thistle plants. Sharpens the senses " +
                                                    "and reinvigorates the mind.";
    public const string thistleTeaUseDescription = "Used to replenish a use of the Cunning Skill. Can not be used to increase " +
                                                    "your cunning uses above your maximum.";
    public const int thistleTeaWorth = 25;
    public static Item thistleTea =>
    new SkillReplenishItem(new ItemListID(ItemList.usableItemListIndex, thistleTeaIndex),
                            thistleTeaKey,
                            thistleTeaLoreDescription,
                            thistleTeaUseDescription,
                            IconType.Tea,
                            worth: thistleTeaWorth,
                            OOCOnUseSFX: AudioClipList.playSipSFX);
    #endregion

    #region Proper Food
    public const int properFoodIndex = 3;
    public const string properFoodKey = "Proper Food";
    public const string properFoodLoreDescription = "Food worth eating. It'll fill you up and more so.";
    public const int properFoodWorth = 15;
    public const int properFoodHealingAmount = 50;
    public static Item properFood =>
    new HealingItem(new ItemListID(ItemList.usableItemListIndex, properFoodIndex),
                    properFoodKey,
                    properFoodLoreDescription,
                    IconType.ProperFood,
                    worth: properFoodWorth,
                    amountToHeal: properFoodHealingAmount,
                    OOCOnUseSFX: AudioClipList.playEatingSFX);
    #endregion

    #region Chokegrass Bomb
    public const int chokegrassBombIndex = 4;
    public const string chokegrassBombKey = "Chokegrass Bomb";
    public const string chokegrassBombLoreDescription = "A small tin casing filled with a powder that ignites when exposed to air. " +
                                                        "The smoke from this bomb attacks the eyes and lungs, preventing it's victims " +
                                                        "from attacking or defending themselves.";
    public const string chokegrassBombUseDescription = "Stuns all targets for 1 round.";
    public const int chokegrassBombWorth = 50;
    public static Item chokegrassBomb =>
    new TraitApplicationItem(new ItemListID(ItemList.usableItemListIndex, chokegrassBombIndex),
                                chokegrassBombKey,
                                chokegrassBombLoreDescription,
                                chokegrassBombUseDescription,
                                IconType.SmokeBomb,
                                worth: chokegrassBombWorth,
                                rangeTemplate: SelectorTemplate.BoxThree,
                                traitToApply: TraitList.choking,
                                useRequiresAnAction: CombatItem.useDoesRequireAnAction,
                                targetsEnemySection: true);
    #endregion

    #region Chew
    public const int chewIndex = 5;
    public const string chewKey = "Chew";
    public const string chewLoreDescription = "A leaf that is ground between one's teeth to get at the juices within. These secretions " +
                                                "provide an energetic numbness that removes the ache from wounds and fatigue from muscles.";
    public const string chewUseDescription = "Heals the user and increases their damage and crit chance.";
    public const int chewWorth = 15;
    public static Item chew =>
    new TraitApplicationItem(new ItemListID(ItemList.usableItemListIndex, chewIndex),
                                chewKey,
                                chewLoreDescription,
                                chewUseDescription,
                                IconType.Chew,
                                worth: chewWorth,
                                rangeTemplate: SelectorTemplate.Single,
                                traitToApply: TraitList.chewBuzz,
                                useRequiresAnAction: CombatItem.useDoesNotRequireAnAction,
                                healsTarget: true);
    #endregion

    #region Rock Cake
    public const int rockCakeIndex = 6;
    public const string rockCakeKey = "Rock Cake";
    public const string rockCakeLoreDescription = "A brittle roll that looks like a grey stone. Surprisingly, it appears to still be edible.";
    public const int rockCakeWorth = 8;
    public const int rockCakeHealingAmount = 40;
    public static Item rockCake =>
    new HealingItem(new ItemListID(ItemList.usableItemListIndex, rockCakeIndex),
                    rockCakeKey,
                    rockCakeLoreDescription,
                    IconType.RockCake,
                    worth: rockCakeWorth,
                    amountToHeal: rockCakeHealingAmount,
                    OOCOnUseSFX: AudioClipList.playEatingRockCakeSFX);
    #endregion

    #region Horse Flesh
    public const int horseFleshIndex = 7;
    public const string horseFleshKey = "Horse Flesh";
    public const string horseFleshLoreDescription = "Strips of salted horsemeat. Chewier than beef, but no less nutritious.";
    public const int horseFleshWorth = 10;
    public const int horseFleshHealingAmount = 75;
    public static Item horseFlesh =>
    new HealingItem(new ItemListID(ItemList.usableItemListIndex, horseFleshIndex),
                    horseFleshKey,
                    horseFleshLoreDescription,
                    IconType.Meat,
                    worth: horseFleshWorth,
                    amountToHeal: horseFleshHealingAmount,
                    OOCOnUseSFX: AudioClipList.playEatingSFX);
    #endregion

}
