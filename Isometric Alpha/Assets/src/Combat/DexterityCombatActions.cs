using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DexterityCombatActions
{

    private readonly static List<Ability> dexterityAbilities;

    public static List<Ability> allAbilities => new List<Ability>(dexterityAbilities);
    public static List<CombatAction> allCombatActions => new List<CombatAction>(dexterityAbilities);

    static DexterityCombatActions()
    {
        dexterityAbilities = new List<Ability>()
        {
            waylay,
            devastatingCriticals,
            cripple,
            flense,
            exitStrategy,
            predation,
            twiceSlice
        };

        dexterityAbilities.Sort(new LevelComparer());
    }

    #region Waylay
    public const string waylayName = "Waylay";
    public const string waylayUseDescription = "Guaranteed to Crit in the Surprise Round. " +
                                                "Waylay has a long Cooldown.";
    public const string waylayLoreDescription = "You strike at the perfect moment, bypassing " +
                                                "your opponent's unlevied defenses.";
    public const string waylayDamageFormula = "5D + S";
    public const string waylayCritFormula = "2D+5";
    public readonly static Ability waylay =
    new Ability(CombatActionSettings.build(waylayName,
                                            DescriptionParams.build(name: waylayName,
                                                                    icon: IconType.Waylay,
                                                                    useDescription: waylayUseDescription,
                                                                    loreDescription: waylayLoreDescription),

                                            DamageParams.build(damageFormula: waylayDamageFormula,
                                                                critFormula: waylayCritFormula,
                                                                critLogic: CritLogicList.critInSurpriseRound),

                                            FrequencyParams.build(maximumSlots: 1,
                                                                    maximumCooldown: 10),

                                            animationParams: AnimationParams.build(effectAnimationType: EffectAnimationType.Pierce),

                                            requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Dexterity,
                                                                                        statRequirement: 2),

                                            targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.VerticalThree)),

                                            targetingLogics: new List<TargetingLogic>() {
                                                                                            TargetingLogicList.modifyHealth
                                                                                        });
    #endregion

    #region Devastating Criticals
    public const string devastatingCriticalsName = StatSourceNameList.devastatingCriticalsKey;
    public readonly static Ability devastatingCriticals =
    new EquippedPassive(CombatActionSettings.build(devastatingCriticalsName,
                                                    requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Dexterity,
                                                                                                statRequirement: 2),

                                                    traitParams: TraitParams.build(TraitList.devastatingCriticals, relatedTraits: new List<Trait> { TraitList.afraid })));
    #endregion

    #region Cripple
    public const string crippleName = "Cripple";
    public const string crippleLoreDescription = "Your attack leaves permanent damage.";
    public const string crippleDamageFormula = "3D + W";
    public const string crippleCritFormula = "2D";
    public readonly static Ability cripple =
    new Ability(CombatActionSettings.build(crippleName,
                                            DescriptionParams.build(name: crippleName,
                                                                    icon: IconType.Cripple,
                                                                    loreDescription: crippleLoreDescription),

                                            DamageParams.build(damageFormula: crippleDamageFormula,
                                                                critFormula: crippleCritFormula),

                                            frequencyParams: FrequencyParams.build(maximumSlots: 2,
                                                                                    maximumCooldown: 6),

                                            requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Dexterity,
                                                                                        statRequirement: 3),

                                            traitParams: TraitParams.build(TraitList.crippled)));
    #endregion

    #region Flense
    public const string flenseName = "Flense";
    public const string flenseDamageFormula = "4D + 2S";
    public const string flenseCritFormula = "2D";
    public readonly static Ability flense =
    new Ability(CombatActionSettings.build(flenseName,
                                            DescriptionParams.build(name: flenseName,
                                                                    icon: IconType.Flense),

                                            DamageParams.build(damageFormula: flenseDamageFormula,
                                                                critFormula: flenseCritFormula),

                                            frequencyParams: FrequencyParams.build(maximumSlots: 2,
                                                                                    maximumCooldown: 5),

                                            requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Dexterity,
                                                                                        statRequirement: 3),

                                            traitParams: TraitParams.build(TraitList.flensed)));
    #endregion

    #region Exit Strategy
    public const string exitStrategyName = StatSourceNameList.exitStrategyKey;
    public readonly static Ability exitStrategy =
    new PassiveAbility(exitStrategyName,
                        TraitList.exitStrategy,
                        RequirementParams.build(requiredStat: PrimaryStat.Dexterity,
                                                statRequirement: 3));
    #endregion

    #region Predation
    public const string predationName = StatSourceNameList.predationKey;
    public readonly static Ability predation =
    new EquippedPassive(CombatActionSettings.build(predationName,
                                                    requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Dexterity,
                                                                                                statRequirement: 4),

                                                    traitParams: TraitParams.build(TraitList.predation)));
    #endregion

    #region Twice Slice

    public const string secondarySliceName = "Secondary Slice";
    private readonly static Ability secondarySlice =
    new Ability(CombatActionSettings.build(secondarySliceName,
                                                        DescriptionParams.build(name: secondarySliceName,
                                                                                icon: IconType.TwiceSlice,
                                                                                useDescription: twiceSliceUseDescription),
    
                                                        DamageParams.build(damageFormula: twiceSliceDamageFormula,
                                                                            critFormula: twiceSliceCritFormula),
    
                                                        targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.VerticalThree)));

    public const string twiceSliceName = "Twice Slice";
    public const string twiceSliceUseDescription = "You perform two attacks across a large area.";
    public const string twiceSliceDamageFormula = "4D + 2S";
    public const string twiceSliceCritFormula = "3D";
    public readonly static Ability twiceSlice =
    new Ability(CombatActionSettings.build(twiceSliceName,
                                                        DescriptionParams.build(name: twiceSliceName,
                                                                                icon: IconType.TwiceSlice,
                                                                                useDescription: twiceSliceUseDescription),
    
                                                        DamageParams.build(damageFormula: twiceSliceDamageFormula,
                                                                            critFormula: twiceSliceCritFormula),
    
                                                        FrequencyParams.build(maximumSlots: 1,
                                                                                maximumCooldown: 9),
    
                                                        // CostParams.build(ActionCostType.Predation, 1),
    
                                                        requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Dexterity,
                                                                                                    statRequirement: 4),
    
                                                        targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.HorizontalThree)),
                                                        followUpAction: secondarySlice);

    #endregion

}
