using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public static class GlossaryCategoryList
{

	public readonly static GlossaryCategory actionTypes = new GlossaryCategory("Action Types", CombatAction.getAllActionTypeGlossaryEntries());
	public readonly static GlossaryCategory partyStats = new GlossaryCategory("Party Stats", getAllPartyStatGlossaryEntries());
	public readonly static GlossaryCategory primaryStats = new GlossaryCategory("Primary Stats", getAllPrimaryStatGlossaryEntries());
	public readonly static GlossaryCategory ranges = new GlossaryCategory("Ranges", Range.getAllRangesGlossaryEntries());
	public readonly static GlossaryCategory secondaryStats = new GlossaryCategory("Secondary Stats", getAllSecondaryStatGlossaryEntries());
	public readonly static GlossaryCategory skills = new GlossaryCategory("Skills", getAllSkillGlossaryEntries());
	public readonly static GlossaryCategory traitTypes = new GlossaryCategory("Trait Types", Trait.getAllTraitTypeGlossaryEntries());

	public static List<GlossaryCategory> allGlossaryCategories;

    [RuntimeInitializeOnLoadMethod]
	private static void instantiateGlossaryCategoryList()
	{
		allGlossaryCategories = new List<GlossaryCategory>();

		allGlossaryCategories.Add(actionTypes);
		allGlossaryCategories.Add(partyStats);
		allGlossaryCategories.Add(primaryStats);
		allGlossaryCategories.Add(ranges);
		allGlossaryCategories.Add(skills);
		allGlossaryCategories.Add(secondaryStats);
		allGlossaryCategories.Add(traitTypes);
	}

	public static List<GlossaryCategory> getAllGlossaryCategories()
	{
		return allGlossaryCategories;
	}

    public static List<GlossaryEntry> getAllPrimaryStatGlossaryEntries()
	{
        List<GlossaryEntry> primaryStatEntries = new List<GlossaryEntry>();

        primaryStatEntries.Add(new StatGlossaryEntry(PrimaryStat.Strength.ToString(), "Primary Stat", HoverMessageList.strengthMessage, IconType.Strength));
        primaryStatEntries.Add(new StatGlossaryEntry(PrimaryStat.Dexterity.ToString(), "Primary Stat", HoverMessageList.dexterityMessage, IconType.Dexterity));
        primaryStatEntries.Add(new StatGlossaryEntry(PrimaryStat.Wisdom.ToString(), "Primary Stat", HoverMessageList.wisdomMessage, IconType.Wisdom));
        primaryStatEntries.Add(new StatGlossaryEntry(PrimaryStat.Charisma.ToString(), "Primary Stat", HoverMessageList.charismaMessage, IconType.Charisma));

		return primaryStatEntries;
	}

    public static List<GlossaryEntry> getAllSecondaryStatGlossaryEntries()
	{
        List<GlossaryEntry> secondaryStatEntries = new List<GlossaryEntry>();

        // Strength
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.healthKey, "Secondary Stat", HoverMessageList.healthMessage + " Determined by a Character's Level, and Strength.", IconType.Health));
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.criticalHitDamageKey, "Secondary Stat", HoverMessageList.criticalHitDamageMessage, IconType.CritDamageMultiplier));
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.woundResistKey, "Secondary Stat", HoverMessageList.woundResistMessage, IconType.WoundResist));

        // Dexterity
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.armorScoreKey, "Secondary Stat", HoverMessageList.armorScoreMessage, IconType.ArmorScore));
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.surpriseRoundDamageMultiplierKey, "Secondary Stat", HoverMessageList.surpriseRoundDamageMultiplierMessage, IconType.SurpriseRoundDamage));
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.armorPenetrationKey, "Secondary Stat", HoverMessageList.armorPenetrationMessage, IconType.ArmorPenetration));

        // Wisdom
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.mentalResistKey, "Secondary Stat", HoverMessageList.mentalResistMessage, IconType.MentalResist));
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.passiveSlotsKey, "Secondary Stat", HoverMessageList.passiveSlotsMessage, IconType.PassiveSlots));
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.weaponSlotKey, "Secondary Stat", HoverMessageList.weaponSlotMessage, IconType.WeaponSlots));

        // Charisma
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.synergyKey, "Secondary Stat", HoverMessageList.synergyMessage, IconType.Synergy));
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.allExuberancesKey, "Secondary Stat", HoverMessageList.bonusExuberancesMessage, IconType.StartingExuberances));
        secondaryStatEntries.Add(new StatGlossaryEntry(HoverMessageList.zoiKey, "Secondary Stat", HoverMessageList.zoiMessage, IconType.ZoneofInfluence));

		return secondaryStatEntries;
	}

    public static List<GlossaryEntry> getAllPartyStatGlossaryEntries()
	{
        List<GlossaryEntry> partyStatEntries = new List<GlossaryEntry>();

        partyStatEntries.Add(new StatGlossaryEntry(HoverMessageList.discountKey, "Party Stat", HoverMessageList.discountMessage, IconType.Discount));
        partyStatEntries.Add(new StatGlossaryEntry(HoverMessageList.goldMultiplierKey, "Party Stat", HoverMessageList.goldMultiplierMessage, IconType.GoldMultiplier));
        partyStatEntries.Add(new StatGlossaryEntry(HoverMessageList.partyActionsKey, "Party Stat", HoverMessageList.partyActionsMessage, IconType.PartyActions));
        partyStatEntries.Add(new StatGlossaryEntry(HoverMessageList.partySlotsKey, "Party Stat", HoverMessageList.partySlotsMessage, IconType.PartySlots));
        partyStatEntries.Add(new StatGlossaryEntry(HoverMessageList.regenKey, "Party Stat", HoverMessageList.regenMessage, IconType.Regeneration));
        partyStatEntries.Add(new StatGlossaryEntry(HoverMessageList.retreatChanceKey, "Party Stat", HoverMessageList.retreatChanceMessage, IconType.RetreatChance));
        partyStatEntries.Add(new StatGlossaryEntry(HoverMessageList.surpriseRoundAmountKey, "Party Stat", HoverMessageList.surpriseRoundAmountMessage, IconType.SurpriseRoundDuration));
        partyStatEntries.Add(new StatGlossaryEntry(HoverMessageList.volleyKey, "Party Stat", HoverMessageList.volleyAccuracyMessage, IconType.Volley));

		return partyStatEntries;
	}

    public static List<GlossaryEntry> getAllSkillGlossaryEntries()
	{
        List<GlossaryEntry> skillStatEntries = new List<GlossaryEntry>();

        skillStatEntries.Add(new WrittenGlossaryEntry("How to obtain Skills.", "Skill", "Skills are Actions that can be used outside of Combat to overcome certain obstacles or gain advantages against packs of Enemies. To be able to use a specific Skill, your Party must have a member with at least a 2 in that Skill's governing Primary Stat. If multiple Party Members have access to a Skill, only the Party Member with the highest governing Primary Stat will contribute when using that Skill."));
        skillStatEntries.Add(new StatGlossaryEntry(HoverMessageList.intimidateKey, "Skill", HoverMessageList.intimidateMessage, IconType.Intimidate));
        skillStatEntries.Add(new StatGlossaryEntry(HoverMessageList.cunningKey, "Skill", HoverMessageList.cunningMessage, IconType.Cunning));
        skillStatEntries.Add(new StatGlossaryEntry(HoverMessageList.observationKey, "Skill", HoverMessageList.observationMessage, IconType.Observation));
        skillStatEntries.Add(new StatGlossaryEntry(HoverMessageList.leadershipKey, "Skill", HoverMessageList.leadershipMessage, IconType.Leadership));

		return skillStatEntries;
	}

}
