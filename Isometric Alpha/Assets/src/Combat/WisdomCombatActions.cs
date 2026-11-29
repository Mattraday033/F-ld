using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class WisdomCombatActions
{

    private readonly static List<Ability> wisdomAbilities;

    public static List<Ability> allAbilities => new List<Ability>(wisdomAbilities);
    public static List<CombatAction> allCombatActions => new List<CombatAction>(wisdomAbilities);

    static WisdomCombatActions()
    {
        wisdomAbilities = new List<Ability>()
        {
            // halfHandStance,
            // rollingThrow,
            // throatJab,
            // doubleStrike,
            // improvedStrikes,
            crushingBlow,
            // battleMeditation
        };

        wisdomAbilities.Sort(new LevelComparer());
    }

    #region Half Hand Stance
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string halfHandStanceName = StatSourceNameList.halfHandStanceKey;
    // public readonly static Ability halfHandStance =
    // new Stance(CombatActionSettings.build(halfHandStanceName,
    //                                         costParams: CostParams.build(ActionCostType.Stance),
    //
    //                                         requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Wisdom,
    //                                                                                     statRequirement: 2),
    //
    //                                         appliedTrait: TraitList.halfHandStance));
    #endregion

    #region Rolling Throw
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string rollingThrowName = "Rolling Throw";
    // public const string rollingThrowUseDescription = "Throw an Enemy to a location of your choice.";
    // public const string rollingThrowDamageFormula = "W + D";
    // public const string rollingThrowCritFormula = "2W + 2D";
    // public readonly static Ability rollingThrow =
    // new RepositionEnemyAbility(CombatActionSettings.build(rollingThrowName,
    //                                                         DescriptionParams.build(name: rollingThrowName,
    //                                                                                 icon: IconType.Trip,
    //                                                                                 useDescription: rollingThrowUseDescription),
    //
    //                                                         DamageParams.build(damageFormula: rollingThrowDamageFormula,
    //                                                                             critFormula: rollingThrowCritFormula),
    //
    //                                                         frequencyParams: FrequencyParams.build(maximumSlots: 2,
    //                                                                                                 maximumCooldown: 4),
    //
    //                                                         costParams: CostParams.build(ActionCostType.Stance, 2),
    //
    //                                                         animationParams: AnimationParams.build(effectAnimationType: EffectAnimationType.Blunt),
    //
    //                                                         requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Wisdom,
    //                                                                                                     statRequirement: 2),
    //
    //                                                         appliedTrait: TraitList.tripped));
    #endregion

    #region Throat Jab
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string throatJabName = "Throat Jab";
    // public readonly static string throatJabUseDescription = "Guaranteed to critically hit if used on an enemy with a '" +
    //                                                         TraitType.Charge.ToString() + "' type trait. Removes 1 '" +
    //                                                         TraitType.Charge.ToString() + "' type trait from the target. " +
    //                                                         "If a Trait is removed in this way, the target has the " +
    //                                                         "Countered Trait applied to them.";
    // public const string throatJabLoreDescription = "A swift jab to the throat that interrupts the enemy's plans.";
    // public const string throatJabDamageFormula = "4W + 2S + 2D";
    // public readonly static Ability throatJab =
    // new InterruptAbility(CombatActionSettings.build(throatJabName,
    //                                                 DescriptionParams.build(name: throatJabName,
    //                                                                         icon: IconType.ThroatJab,
    //                                                                         useDescription: throatJabUseDescription,
    //                                                                         loreDescription: throatJabLoreDescription),
    //
    //                                                 DamageParams.build(damageFormula: throatJabDamageFormula,
    //                                                                     critFormula: "0"),
    //
    //                                                 frequencyParams: FrequencyParams.build(maximumSlots: 1,
    //                                                                                         maximumCooldown: 7),
    //
    //                                                 animationParams: AnimationParams.build(effectAnimationType: EffectAnimationType.Blunt),
    //
    //                                                 requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Wisdom,
    //                                                                                             statRequirement: 3)),
    //
    //                                                 TraitType.Charge);
    #endregion

    #region Double Strike
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string doubleStrikeName = "Double Strike";
    // public const string doubleStrikeUseDescription = "The Caster Damages their opponent twice.";
    // public const string doubleStrikeLoreDescription = "Two quick taps to the gut, one right after the other.";
    // public const string doubleStrikeDamageFormula = "3W";
    // public const int doubleStrikeRepetitions = 2;
    // public readonly static Ability doubleStrike =
    // new RepetitionAbility(CombatActionSettings.build(doubleStrikeName,
    //                                                     DescriptionParams.build(name: doubleStrikeName,
    //                                                                             icon: IconType.DoubleStrike,
    //                                                                             useDescription: doubleStrikeUseDescription,
    //                                                                             loreDescription: doubleStrikeLoreDescription),
    //
    //                                                     DamageParams.build(damageFormula: doubleStrikeDamageFormula,
    //                                                                         critFormula: "0"),
    //
    //                                                     frequencyParams: FrequencyParams.build(maximumSlots: 2,
    //                                                                                             maximumCooldown: 5),
    //
    //                                                     costParams: CostParams.build(ActionCostType.Stance, 1),
    //
    //                                                     animationParams: AnimationParams.build(effectAnimationType: EffectAnimationType.Blunt),
    //
    //                                                     requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Wisdom,
    //                                                                                                 statRequirement: 3)),
    //
    //                                                     doubleStrikeRepetitions);
    #endregion

    #region Improved Strikes
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string improvedStrikesName = "Improved Strikes";
    // public const string improvedStrikesUseDescription = "Your Fist weapon is replaced with an improved version " +
    //                                                     "which deals more damage, crits more often, and hits a " +
    //                                                     "larger area than the previous version.";
    // public readonly static Ability improvedStrikes =
    // new FistUpgradePassiveAbility(CombatActionSettings.build(improvedStrikesName,
    //                                                             DescriptionParams.build(name: improvedStrikesName,
    //                                                                                     icon: IconType.ImprovedFistIcon,
    //                                                                                     useDescription: improvedStrikesUseDescription),
    //
    //                                                             requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Wisdom,
    //                                                                                                         statRequirement: 3)));
    #endregion

    #region Crushing Blow
    public const string crushingBlowName = "Crushing Blow";
    public const string crushingBlowDamageFormula = "4W + 2S";
    public const string crushingBlowCritFormula = "W + D";
    public readonly static Ability crushingBlow =
    new Ability(CombatActionSettings.build(crushingBlowName,
                                            DescriptionParams.build(name: crushingBlowName,
                                                                    icon: IconType.CrushingBlow),

                                            DamageParams.build(damageFormula: crushingBlowDamageFormula,
                                                                critFormula: crushingBlowCritFormula),

                                            TargetParams.build(rangeTemplate: SelectorTemplate.HorizontalTwo),

                                            FrequencyParams.build(maximumSlots: 1,
                                                                    maximumCooldown: 8),

                                            CostParams.build(ActionCostType.Stance, 5),

                                            AnimationParams.build(effectAnimationType: EffectAnimationType.Blunt),

                                            RequirementParams.build(requiredStat: PrimaryStat.Wisdom,
                                                                    statRequirement: 4),

                                            TraitList.crushingBlow));
    #endregion

    #region Battle Meditation
    //uses deprecated combat actions, see Assets/src/DepricatedCombatActions
    // public const string battleMeditationName = "Battle Meditation";
    // public const string battleMeditationUseDescription = "Heal yourself and your allies, and spread your " +
    //                                                         "Stance to everyone within range.";
    // public const string battleMeditationDamageFormula = "W";
    // public readonly static Ability battleMeditation =
    // new StanceReapplicationAbility(CombatActionSettings.build(battleMeditationName,
    //                                                             DescriptionParams.build(name: battleMeditationName,
    //                                                                                     icon: IconType.BattleMeditation,
    //                                                                                     useDescription: battleMeditationUseDescription),
    //
    //                                                             DamageParams.build(damageFormula: battleMeditationDamageFormula,
    //                                                                                     critFormula: "0"),
    //
    //                                                             TargetParams.build(rangeTemplate: SelectorTemplate.BoxTwo,
    //                                                                                 selfTargeting: true),
    //
    //                                                             FrequencyParams.build(maximumSlots: 1,
    //                                                                                     maximumCooldown: 9),
    //
    //                                                             requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Wisdom,
    //                                                                                                         statRequirement: 4)));
    #endregion

}
