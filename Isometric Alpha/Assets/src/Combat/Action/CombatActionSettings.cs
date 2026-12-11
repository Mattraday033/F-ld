using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DescriptionParams
{
    public string name;
    public string useDescription;
    public string loreDescription;
    public IconType icon;

    public static DescriptionParams build()
    {
        return build("", IconType.NoIcon);
    }

    //the icon is required, rather than defaulting to the name, so every action states which icon it shows
    public static DescriptionParams build(string name,
                                         IconType icon = IconType.NoIcon, 
                                         string useDescription = "", 
                                         string loreDescription = "")
    {
        DescriptionParams parameters = new DescriptionParams();

        parameters.name = name;
        parameters.useDescription = useDescription;
        parameters.loreDescription = loreDescription;
        parameters.icon = icon;

        return parameters;
    }
}

public class DamageParams
{
    public string damageFormula;
    public string critFormula;
    public bool cannotDealDamage;
    //the damage formula is healed instead of dealt, and armour doesn't reduce it
    public bool healsTarget;

    public CritLogic critLogic;

    public static DamageParams build(string damageFormula = "0",
                                    string critFormula = "",
                                    bool cannotDealDamage = false,
                                    CritLogic critLogic = null,
                                    bool healsTarget = false)
    {
        critLogic ??= CritLogicList.rollAgainstCritFormula;

        DamageParams damageParams = new DamageParams();

        damageParams.damageFormula = damageFormula;
        damageParams.critFormula = critFormula;
        damageParams.cannotDealDamage = cannotDealDamage;
        damageParams.critLogic = critLogic;
        damageParams.healsTarget = healsTarget;

        return damageParams;
    }
}

public class TargetParams
{
    public SelectorLogicModule selectorLogicModule;
    public static TargetParams build(SelectorLogicModule selectorLogicModule = null, SelectorTemplate rangeTemplate = SelectorTemplate.Single)
    {
        TargetParams parameters = new TargetParams();

        parameters.selectorLogicModule = selectorLogicModule == null ? new SelectorLogicModule(rangeTemplate) : selectorLogicModule;

        return parameters;
    }
}

public class FrequencyParams
{
    public const bool usableOutsideSurpriseRound = false;

    public int maximumSlots;
    public int maximumCooldown;
    public bool onlyUsableDuringSurpriseRound;

    public static FrequencyParams build()
    {
        return build(1, 1);
    }

    public static FrequencyParams build(int maximumSlots, int maximumCooldown)
    {
        return build(maximumSlots,maximumCooldown, usableOutsideSurpriseRound);
    }

    public static FrequencyParams build(int maximumSlots, int maximumCooldown, bool onlyUsableDuringSurpriseRound)
    {
        FrequencyParams parameters = new FrequencyParams();

        parameters.maximumSlots = maximumSlots;
        parameters.maximumCooldown = maximumCooldown;
        parameters.onlyUsableDuringSurpriseRound = onlyUsableDuringSurpriseRound;

        return parameters;
    }
}

public class CostParams
{
    public int[] actionCosts;
    public ActionCostType[] costTypes;

    public static CostParams build()
    {
        return build(ActionCostType.None, 0);
    }

    public static CostParams build(ActionCostType costType)
    {
        return build(new ActionCostType[] { costType }, new int[] { 0 });
    }

    public static CostParams build(int actionCost, ActionCostType costType)
    {
        CostParams parameters = new CostParams();

        parameters.costTypes = new ActionCostType[] { costType };
        parameters.actionCosts = new int[] { actionCost };

        return parameters;
    }

    public static CostParams build(ActionCostType costType, int actionCost)
    {
         return build(actionCost, costType);
    }

    public static CostParams build(int[] actionCosts, ActionCostType[] costTypes)
    {
        return build(costTypes, actionCosts);
    }

    public static CostParams build(ActionCostType[] costTypes, int[] actionCosts)
    {
        CostParams parameters = new CostParams();

        parameters.costTypes = costTypes;
        parameters.actionCosts = actionCosts;

        return parameters;
    }

    //copies another action's costs
    public static CostParams build(CombatAction action)
    {
        ActionCostType[] costTypes = action.actionCostTypes.ToArray();

        if (costTypes.Length == 0)
        {
            return build();
        }

        return build(costTypes, costTypes.Select(costType => action[costType]).ToArray());
    }
}

public class RequirementParams
{
    //PrimaryStat.None means there is no stat to check, so the action is always usable
    public PrimaryStat requiredStat;
    public int statRequirement;

    public static RequirementParams build(int statRequirement = 1)
    {
        return build(PrimaryStat.None, statRequirement);
    }

    public static RequirementParams build(PrimaryStat requiredStat, int statRequirement)
    {
        RequirementParams requirementParams = new RequirementParams();

        requirementParams.requiredStat = requiredStat;
        requirementParams.statRequirement = statRequirement;

        return requirementParams;
    }
}

public class AnimationParams
{
    public EffectAnimationType effectAnimationType;
    //the animation the actor plays when the action is used
    public CharacterAnimationType activationAnimationType = CharacterAnimationType.Attack_Normal;


    public static AnimationParams build()
    {
        return build(EffectAnimationType.Default);
    }

    public static AnimationParams build(CharacterAnimationType activationAnimationType)
    {
        return build(EffectAnimationType.Default, activationAnimationType);
    }

    public static AnimationParams build(EffectAnimationType effectAnimationType, CharacterAnimationType activationAnimationType = CharacterAnimationType.Attack_Normal)
    {
        AnimationParams animationParams = new AnimationParams();

        animationParams.effectAnimationType = effectAnimationType;
        animationParams.activationAnimationType = activationAnimationType;

        return animationParams;
    }
}

public class TraitParams
{
    public Trait appliedTrait;

    public List<Trait> relatedTraits;

    public TraitLogic traitLogic;

    public static TraitParams build(Trait appliedTrait = null,
                                    List<Trait> relatedTraits = null,
                                    TraitLogic traitLogic = null)
    {
        relatedTraits ??= new List<Trait>();

        TraitParams traitParams = new TraitParams();

        traitParams.appliedTrait = appliedTrait;
        traitParams.relatedTraits = relatedTraits;
        traitParams.traitLogic = traitLogic;

        return traitParams;
    }
}

public class ExuberanceParams
{
    
}

public class CombatActionSettings
{
    public string key;

    public DescriptionParams descriptionParams;
    public DamageParams damageParams;
    public FrequencyParams frequencyParams;
    public CostParams costParams;
    public AnimationParams animationParams;
    public RequirementParams requirementParams;

    public SelectorLogicModule selectorLogicModule;

    public TraitParams traitParams;

    public static CombatActionSettings build(DescriptionParams descriptionParams,
                                                DamageParams damageParams = null,
                                                FrequencyParams frequencyParams = null,
                                                CostParams costParams = null,
                                                AnimationParams animationParams = null,
                                                RequirementParams requirementParams = null,
                                                TargetParams targetParams = null,
                                                TraitParams traitParams = null)
    {
        return build(descriptionParams.name,
                        descriptionParams,
                        damageParams,
                        frequencyParams,
                        costParams,
                        animationParams,
                        requirementParams,
                        targetParams,
                        traitParams);
    }

    public static CombatActionSettings build(string key, 
                                                DescriptionParams descriptionParams = null,
                                                DamageParams damageParams = null,
                                                FrequencyParams frequencyParams = null,
                                                CostParams costParams = null,
                                                AnimationParams animationParams = null,
                                                RequirementParams requirementParams = null,
                                                TargetParams targetParams = null,
                                                TraitParams traitParams = null)
    {

        descriptionParams ??= DescriptionParams.build();
        //an action given no DamageParams deals no damage and can't crit
        damageParams ??= DamageParams.build(critFormula: "" + DamageCalculator.critAutoFailureThreshold,
                                            cannotDealDamage: true);
        frequencyParams ??= FrequencyParams.build();
        costParams ??= CostParams.build();
        animationParams ??= AnimationParams.build();
        requirementParams ??= RequirementParams.build();
        traitParams ??= TraitParams.build();

        CombatActionSettings parameters = new CombatActionSettings();

        parameters.key = key;

        parameters.descriptionParams = descriptionParams;
        parameters.damageParams = damageParams;
        parameters.selectorLogicModule = targetParams == null ? new SelectorLogicModule(SelectorTemplate.Single) : targetParams.selectorLogicModule;;
        parameters.frequencyParams = frequencyParams;
        parameters.costParams = costParams;
        parameters.animationParams = animationParams;
        parameters.requirementParams = requirementParams;

        parameters.traitParams = traitParams;

        return parameters;
    }
}
