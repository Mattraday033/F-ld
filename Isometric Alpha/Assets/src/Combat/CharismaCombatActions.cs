using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CharismaCombatActions
{

    private readonly static List<Ability> charismaAbilities;

    public static List<Ability> allAbilities => new List<Ability>(charismaAbilities);
    public static List<CombatAction> allCombatActions => new List<CombatAction>(charismaAbilities);

    static CharismaCombatActions()
    {
        charismaAbilities = new List<Ability>()
        {
            // exuberance,
            // unflinching,
            // rally,
            victimize,
            // getBack,
            // isolate,
            // versatile,
            demoralize,
            // layBare,
            // barrage
        };

        charismaAbilities.Sort(new LevelComparer());
    }

    #region Exuberance
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string exuberanceName = "Exuberance";
    // public const string exuberanceUseDescription = "Use the energies accumulated by yourself and your allies to " +
    //                                                 "activate abilities in Combat:" +
    //                                                 "\n\nRed Knife: " + CombatActionList.redKnifeAcquisitionMethodExplanation +
    //                                                 "\n\nBlue Shield: " + CombatActionList.blueShieldAcquisitionMethodExplanation +
    //                                                 "\n\nYellow Thorn: " + CombatActionList.yellowThornAcquisitionMethodExplanation +
    //                                                 "\n\nGreen Leaf: " + CombatActionList.greenLeafAcquisitionMethodExplanation;
    // public readonly static Ability exuberance =
    // new PassiveAbility(CombatActionSettings.build(exuberanceName,
    //                                                 DescriptionParams.build(name: exuberanceName,
    //                                                                         //was IconList.allExuberancesIconName, which has no IconType equivalent
    //                                                                         icon: IconType.NoIcon,
    //                                                                         useDescription: exuberanceUseDescription),
    //
    //                                                 requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Charisma,
    //                                                                                             statRequirement: 2)));
    #endregion

    #region Unflinching
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string unflinchingName = "Unflinching";
    // public const int unflinchingStackBonus = 4;
    // public readonly static string unflinchingUseDescription = "You are fearless in battle, and your companions know it. " +
    //                                                             "Gain " + unflinchingStackBonus + " stacks of the Red Knife " +
    //                                                             "Exuberance at the start of every Combat.";
    // public readonly static Ability unflinching =
    // new ExuberanceEquippedPassive(CombatActionSettings.build(unflinchingName,
    //                                                             DescriptionParams.build(name: unflinchingName,
    //                                                                                     icon: IconType.RedKnife,
    //                                                                                     useDescription: unflinchingUseDescription),
    //
    //                                                             requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Charisma,
    //                                                                                                         statRequirement: 2)),
    //
    //                                                             MultiStackProcType.RedKnife,
    //                                                             unflinchingStackBonus);
    #endregion

    #region Rally
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string rallyName = "Rally";
    // public const string rallyUseDescription = "Encourage an ally to fight on, increasing their damage and healing them.";
    // public const string rallyDamageFormula = "2C";
    // public readonly static Ability rally =
    // new HealingAbility(CombatActionSettings.build(rallyName,
    //                                                 DescriptionParams.build(name: rallyName,
    //                                                                         icon: IconType.Rally,
    //                                                                         useDescription: rallyUseDescription),
    //
    //                                                 DamageParams.build(damageFormula: rallyDamageFormula,
    //                                                                     critFormula: "0"),
    //
    //                                                 FrequencyParams.build(maximumSlots: 2,
    //                                                                         maximumCooldown: 7),
    //
    //                                                 CostParams.build(ActionCostType.RedKnife, 3),
    //
    //                                                 requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Charisma,
    //                                                                                             statRequirement: 2),
    //
    //                                                 targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.Single),
    //
    //                                                 traitParams: TraitParams.build(TraitList.rallied)));
    #endregion

    #region Victimize
    public const string victimizeName = "Victimize";
    public const string victimizeUseDescription = "Affected targets will take more damage from allied attacks. " +
                                                    "Costs 2 Red Knife stack and 1 Blue Shield stack.";
    public const string victimizeLoreDescription = "Your words ring out over the din of Combat, alerting your " +
                                                    "allies to exploitable weaknesses.";
    public readonly static Ability victimize =
    new Ability(CombatActionSettings.build(victimizeName,
                                            DescriptionParams.build(name: victimizeName,
                                                                    icon: IconType.Victimize,
                                                                    useDescription: victimizeUseDescription,
                                                                    loreDescription: victimizeLoreDescription),

                                            frequencyParams: FrequencyParams.build(maximumSlots: 1,
                                                                                    maximumCooldown: 4),

                                            costParams: CostParams.build(new ActionCostType[] { ActionCostType.RedKnife, ActionCostType.BlueShield },
                                                                            new int[] { 2, 1 }),

                                            requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Charisma,
                                                                                        statRequirement: 3),

                                            targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.BoxOne),

                                            traitParams: TraitParams.build(TraitList.insecure)));
    #endregion

    #region Get Back!
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string getBackName = "Get Back!";
    // public const string getBackUseDescription = "Order a Companion to reposition, healing them in the process.";
    // public const string getBackDamageFormula = "5C";
    // public readonly static Ability getBack =
    // new RepositionAllyAbility(CombatActionSettings.build(getBackName,
    //                                                         DescriptionParams.build(name: getBackName,
    //                                                                                 icon: IconType.GetBack,
    //                                                                                 useDescription: getBackUseDescription),
    //
    //                                                         DamageParams.build(damageFormula: getBackDamageFormula,
    //                                                                             critFormula: "0"),
    //
    //                                                         FrequencyParams.build(maximumSlots: 1,
    //                                                                                 maximumCooldown: 5),
    //
    //                                                         CostParams.build(new ActionCostType[] { ActionCostType.RedKnife, ActionCostType.YellowThorn },
    //                                                                             new int[] { 1, 1 }),
    //
    //                                                         requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Charisma,
    //                                                                                                     statRequirement: 3),
    //
    //                                                         targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.Single)),
    //
    //                                                         requiresAction: false);
    #endregion

    #region Isolate
    // public const string isolateName = "Isolate";
    // public const string isolateUseDescription = "Direct the flow of battle to sideline a single enemy. This enemy " +
    //                                             "cannot act until it returns to the fray. Taking damage will remove " +
    //                                             "this effect. Only one enemy can be isolated at a time. Costs 1 Red " +
    //                                             "Knife stack and 1 Green Leaf stack.";
    // public readonly static Ability isolate =
    // new Ability(CombatActionSettings.build(isolateName,
    //                                         DescriptionParams.build(name: isolateName,
    //                                                                 icon: IconType.Isolate,
    //                                                                 useDescription: isolateUseDescription),
    //
    //                                         frequencyParams: FrequencyParams.build(maximumSlots: 1,
    //                                                                                 maximumCooldown: 5),
    //
    //                                         costParams: CostParams.build(new ActionCostType[] { ActionCostType.RedKnife, ActionCostType.GreenLeaf },
    //                                                                         new int[] { 1, 1 }),
    //
    //                                         targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.Single),
    //
    //                                         traitParams: TraitParams.build(TraitList.isolated)));
    #endregion

    #region Versatile
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string versatileName = "Versatile";
    // public const int versatileStackBonus = 1;
    // public readonly static string versatileUseDescription = "Your companions have come to rely on you in a variety of " +
    //                                                         "situations. Gain " + versatileStackBonus + " stack of each " +
    //                                                         "Exuberance type at the start of every Combat.";
    // public readonly static Ability versatile =
    // new ExuberanceEquippedPassive(CombatActionSettings.build(versatileName,
    //                                                             DescriptionParams.build(name: versatileName,
    //                                                                                     icon: IconType.BlueShield,
    //                                                                                     useDescription: versatileUseDescription),
    //
    //                                                             requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Charisma,
    //                                                                                                         statRequirement: 3)),
    //
    //                                                             new MultiStackProcType[] {
    //                                                                                         MultiStackProcType.RedKnife,
    //                                                                                         MultiStackProcType.BlueShield,
    //                                                                                         MultiStackProcType.YellowThorn,
    //                                                                                         MultiStackProcType.GreenLeaf
    //                                                                                     },
    //
    //                                                             new int[] { 1, 1, 1, 1 });
    #endregion

    #region Demoralize
    public const string demoralizeName = "Demoralize";
    public readonly static string demoralizeUseDescription = "Break the enemy's will to fight. All enemies take " +
                                                                TraitList.demoralizeExtraDamage + " extra damage and " +
                                                                "act last in the action order.";
    public readonly static Ability demoralize =
    new Ability(CombatActionSettings.build(demoralizeName,
                                            DescriptionParams.build(name: demoralizeName,
                                                                    icon: IconType.Demoralize,
                                                                    useDescription: demoralizeUseDescription),

                                            frequencyParams: FrequencyParams.build(maximumSlots: 1,
                                                                                    maximumCooldown: 7),

                                            costParams: CostParams.build(new ActionCostType[] { ActionCostType.RedKnife, ActionCostType.YellowThorn },
                                                                            new int[] { 2, 2 }),

                                            requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Charisma,
                                                                                        statRequirement: 4),

                                            targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.BoxThree),

                                            traitParams: TraitParams.build(TraitList.demoralized)));
    #endregion

    #region Lay Bare
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string layBareName = "Lay Bare";
    // public const string layBareUseDescription = "Nullify a single Protection Trait.";
    // public readonly static Ability layBare =
    // new PurgeAbility(CombatActionSettings.build(layBareName,
    //                                             DescriptionParams.build(name: layBareName,
    //                                                                     icon: IconType.LayBare,
    //                                                                     useDescription: layBareUseDescription),
    //
    //                                             frequencyParams: FrequencyParams.build(maximumSlots: 1,
    //                                                                                     maximumCooldown: 3),
    //
    //                                             costParams: CostParams.build(new ActionCostType[] { ActionCostType.BlueShield, ActionCostType.YellowThorn },
    //                                                                             new int[] { 2, 2 }),
    //
    //                                             requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Charisma,
    //                                                                                         statRequirement: 4),
    //
    //                                             targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.Single)));
    #endregion

    #region Barrage
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string barrageName = "Barrage";
    // public const string barrageUseDescription = "Order all companions to rain missiles on a single foe. Delivers " +
    //                                             "an extra attack per Companion on the battlefield.";
    // public const string barrageDamageFormula = "4C";
    // public const string barrageCritFormula = "2C + D";
    // public readonly static Ability barrage =
    // new RepetitionPerCompanionAbility(CombatActionSettings.build(barrageName,
    //                                                                 DescriptionParams.build(name: barrageName,
    //                                                                                         icon: IconType.Barrage,
    //                                                                                         useDescription: barrageUseDescription),
    //
    //                                                                 DamageParams.build(damageFormula: barrageDamageFormula,
    //                                                                                     critFormula: barrageCritFormula),
    //
    //                                                                 FrequencyParams.build(maximumSlots: 1,
    //                                                                                         maximumCooldown: 5),
    //
    //                                                                 CostParams.build(new ActionCostType[] {
    //                                                                                                         ActionCostType.RedKnife,
    //                                                                                                         ActionCostType.BlueShield,
    //                                                                                                         ActionCostType.YellowThorn,
    //                                                                                                         ActionCostType.GreenLeaf
    //                                                                                                     },
    //                                                                                     new int[] { 6, 1, 2, 1 }),
    //
    //                                                                 targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.Single)));
    #endregion

}
