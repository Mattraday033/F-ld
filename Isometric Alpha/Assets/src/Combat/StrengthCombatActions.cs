using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class StrengthCombatActions
{

    private readonly static List<Ability> strengthAbilities;

    public static List<Ability> allAbilities => new List<Ability>(strengthAbilities);
    public static List<CombatAction> allCombatActions => new List<CombatAction>(strengthAbilities);

    static StrengthCombatActions()
    {
        strengthAbilities = new List<Ability>()
        {
            sendFlying,
            intimidatingPressence,
            protectTheWeak,
            makeItBleed,
            bloodlust,
            powerSlam,
            ripApart
        };

        strengthAbilities.Sort(new LevelComparer());
    }

    #region Send Flying
    public const string sendFlyingName = "Send Flying";
    public const string sendFlyingUseDescription = "Knocks the enemy back. The farther moved, " + 
                                                    "the more damage is dealt. Collisions hurt both enemies.";
    public const string sendFlyingLoreDescription = "A powerful blow that throws the target backwards.";
    public const string sendFlyingDamageFormula = "3S";
    public const string sendFlyingCritFormula = "D + S";
    public readonly static Ability sendFlying = 
    new Ability(CombatActionSettings.build(sendFlyingName, 
                                            DescriptionParams.build(name: sendFlyingName,
                                                                    icon: IconType.SendFlying,
                                                                    useDescription: sendFlyingUseDescription,
                                                                    loreDescription: sendFlyingLoreDescription),

                                            DamageParams.build(damageFormula: sendFlyingDamageFormula, 
                                                                critFormula: sendFlyingCritFormula),

                                            frequencyParams: FrequencyParams.build(maximumSlots: 2,
                                                                                    maximumCooldown: 5),

                                            requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Strength,
                                                                                        statRequirement: 2)),

                                            queuingUnits: new Catalog<IQueuingUnit>(new List<IQueuingUnit>() {
                                                                                                                new PushBack(),
                                                                                                                new GeneratePlaceholder()
                                                                                                            }),

                                            targetingLogics: new List<TargetingLogic>() {
                                                                                            TargetingLogicList.damageFromPushback,
                                                                                            TargetingLogicList.applyTraitToAllDamaged
                                                                                        });
    #endregion

    #region Intimidating Pressence
    public const string intimidatingPressenceName = StatSourceNameList.intimidatingPressenceKey;
    public readonly static Ability intimidatingPressence =
    new EquippedPassive(CombatActionSettings.build(intimidatingPressenceName,
                                                    requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Strength,
                                                                                                statRequirement: 2),

                                                    traitParams: TraitParams.build(TraitList.intimidatingPressence)));
    #endregion

    #region Protect the Weak
    public const string protectTheWeakName = StatSourceNameList.protectTheWeakKey;
    public readonly static Ability protectTheWeak =
    new EquippedPassive(CombatActionSettings.build(protectTheWeakName,
                                                    requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Strength,
                                                                                                statRequirement: 2),

                                                    traitParams: TraitParams.build(TraitList.protectTheWeak)));
    #endregion

    #region Make It Bleed
    public const string makeItBleedName = "Make It Bleed";
    public const string makeItBleedUseDescription = "The enemy takes initial damage and every hit the enemy " +
                                                    "takes for the rest of Combat deals additional damage.";
    public const string makeItBleedLoreDescription = "You impale, bludgeon, or slash your enemy to the point " +
                                                        "of massive hemorrhaging.";
    public const string makeItBleedDamageFormula = "3S + D";
    public const string makeItBleedCritFormula = "D";
    public readonly static Ability makeItBleed =
    new Ability(CombatActionSettings.build(makeItBleedName,
                                            DescriptionParams.build(name: makeItBleedName,
                                                                    icon: IconType.MakeItBleed,
                                                                    useDescription: makeItBleedUseDescription,
                                                                    loreDescription: makeItBleedLoreDescription),

                                            DamageParams.build(damageFormula: makeItBleedDamageFormula,
                                                                critFormula: makeItBleedCritFormula),

                                            FrequencyParams.build(maximumSlots: 2,
                                                                    maximumCooldown: 6),

                                            animationParams: AnimationParams.build(effectAnimationType: EffectAnimationType.Blunt),

                                            requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Strength,
                                                                                        statRequirement: 3),

                                            targetParams: TargetParams.build(rangeTemplate: SelectorTemplate.BoxOne),

                                            traitParams: TraitParams.build(TraitList.wounded)));
    #endregion

    #region Bloodlust
    public const string bloodlustName = StatSourceNameList.bloodlustKey;
    public readonly static Ability bloodlust =
    new EquippedPassive(CombatActionSettings.build(bloodlustName,
                                                    requirementParams: RequirementParams.build(requiredStat: PrimaryStat.Strength,
                                                                                                statRequirement: 3),

                                                    traitParams: TraitParams.build(TraitList.bloodlust)));
    #endregion

    #region Power Slam
    public const string powerSlamName = "Power Slam";
    public const string powerSlamLoreDescription = "A potent assault that hits a wide area.";
    public const string powerSlamDamageFormula = "5S + 2D";
    public const string powerSlamCritFormula = "2S + D";
    public readonly static Ability powerSlam =
    new Ability(CombatActionSettings.build(powerSlamName,
                                            DescriptionParams.build(name: powerSlamName,
                                                                    icon: IconType.PowerSlam,
                                                                    loreDescription: powerSlamLoreDescription),

                                            DamageParams.build(damageFormula: powerSlamDamageFormula,
                                                                critFormula: powerSlamCritFormula),

                                            FrequencyParams.build(maximumSlots: 1,
                                                                    maximumCooldown: 7),

                                            CostParams.build(ActionCostType.Bloodlust, 4),

                                            AnimationParams.build(effectAnimationType: EffectAnimationType.Blunt),

                                            RequirementParams.build(requiredStat: PrimaryStat.Strength,
                                                                    statRequirement: 4),

                                            TargetParams.build(rangeTemplate: SelectorTemplate.HorizontalFour)),

                                            targetingLogics: new List<TargetingLogic>() {
                                                                                            TargetingLogicList.modifyHealth
                                                                                        });
    #endregion

    #region Rip Apart
        public const string ripApartName = "Rip Apart";
        public const string ripApartUseDescription = "Deals massive damage. If the target survives, " +
                                                        "they cannot act until the next turn.";
        public const string ripApartDamageFormula = "9S+D+W";
        public const string ripApartCritFormula = "10S";
        public readonly static Ability ripApart =
        new Ability(CombatActionSettings.build(ripApartName,
                                                DescriptionParams.build(name: ripApartName,
                                                                        icon: IconType.RipApart,
                                                                        useDescription: ripApartUseDescription),

                                                DamageParams.build(damageFormula: ripApartDamageFormula,
                                                                    critFormula: ripApartCritFormula),

                                                FrequencyParams.build(maximumSlots: 1,
                                                                        maximumCooldown: 8),

                                                CostParams.build(ActionCostType.Bloodlust, 5),

                                                AnimationParams.build(effectAnimationType: EffectAnimationType.Slash),

                                                RequirementParams.build(requiredStat: PrimaryStat.Strength,
                                                                        statRequirement: 4),

                                                TargetParams.build(rangeTemplate: SelectorTemplate.Single),

                                                TraitParams.build(TraitList.aliveBarely)));
        #endregion


}
