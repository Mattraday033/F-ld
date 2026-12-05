using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class Ability: CombatAction, IJSONConvertable
{

    #region Constants
	public const string sourceAbilityElementName = "sourceAbility";
    #endregion

    #region Stat Requirements
	private int _RequiredStatLevel = 1;
	public override int requiredStatLevel => _RequiredStatLevel;

	public string statKey = "";
	private PrimaryStat requiredStat = PrimaryStat.None;

    #endregion

    #region Name/Key/Description
	private string _Key;
	public override string key => _Key;
	private string name;
	public override string displayName { get { return name; } }
	public override string uniqueName { get { return _Key; } }

	protected string _UseDescription;
	public override string useDescription
	{
		get
		{
	        if(appliedTrait != null)
	        {
	            if(_UseDescription.Length <= 0)
	            {
	                return appliedTrait.getApplicationDescription();
	            } else
	            {
	                return _UseDescription + " " + appliedTrait.getApplicationDescription();
	            }
	        } else
	        {
			    return _UseDescription;
	        }
		}
	}

	private string _LoreDescription;

	public override string loreDescription
	{
		get
		{
			if(_LoreDescription.Length <= 0)
			{
				return "";
			}

			return "<i>" + _LoreDescription + "</i>";
		}
	}

    #endregion

    #region Damage/Crit
	private string damageFormula;
	private string critFormula;
	#endregion

    #region Bools

    public bool targetsOnlyAllies;
    
    private bool _OnlyUsableDuringSurpriseRound; 
    public override bool onlyUsableDuringSurpriseRound
    {
        get => _OnlyUsableDuringSurpriseRound;
        set
        {
            _OnlyUsableDuringSurpriseRound = value;
        }
    }

    public override bool targetsAllySection => targetsOnlyAllies;

    public override bool meetsStatRequirement
    {
        get
        {
            if ((statKey.Length <= 0 && requiredStat == PrimaryStat.None) || requiredStatLevel < 0)
            {
                return true;
            }

            int currentStat = 0;

            if (statKey.Length <= 0)
            {
                switch(requiredStat)
                {
                    case PrimaryStat.Strength:
                        currentStat = OverallUIManager.getCurrentPartyMember().totalStrength;
                        break;
                    case PrimaryStat.Dexterity:
                        currentStat = OverallUIManager.getCurrentPartyMember().totalDexterity;
                        break;
                    case PrimaryStat.Wisdom:
                        currentStat = OverallUIManager.getCurrentPartyMember().totalWisdom;
                        break;
                    case PrimaryStat.Charisma:
                        currentStat = OverallUIManager.getCurrentPartyMember().totalCharisma;
                        break;
                }

                return requiredStatLevel <= currentStat;
            }

            char statKeyChar = statKey[0];

            switch(statKeyChar)
            {
                case CombatActionList.levelKeyChar:
                    currentStat = OverallUIManager.getCurrentPartyMember().level;
                    break;
                case CombatActionList.strengthKeyChar:
                    currentStat = OverallUIManager.getCurrentPartyMember().totalStrength;
                    break;
                case CombatActionList.dexterityKeyChar:
                    currentStat = OverallUIManager.getCurrentPartyMember().totalDexterity;
                    break;
                case CombatActionList.wisdomKeyChar:
                    currentStat = OverallUIManager.getCurrentPartyMember().totalWisdom;
                    break;
                case CombatActionList.charismaKeyChar:
                    currentStat = OverallUIManager.getCurrentPartyMember().totalCharisma;
                    break;
            }

            return requiredStatLevel <= currentStat;
        }
    }


    #endregion

    #region Animations

    public override EffectAnimationType effectAnimationType
    {
        get
        {
            if(_EffectAnimationType != EffectAnimationType.Default)
            {
                return _EffectAnimationType ;
            }

            if(healsTarget)
            {
                return EffectAnimationType.Healing;
            }

            if(appliedTrait != null && appliedTrait.isDebuff())
            {
                return EffectAnimationType.Negative;
            }

            if(appliedTrait != null && appliedTrait.isBuff())
            {
                return EffectAnimationType.Positive;
            }

            return EffectAnimationType.Slash;
        }
    }

    #endregion

	private int _MaximumSlots;

    public Ability(CombatActionSettings settings, 
                    Catalog<IQueuingUnit> queuingUnits = null, 
                    List<ActivationLogic> activationLogics = null, 
                    List<TargetingLogic> targetingLogics = null,
                    CombatAction followUpAction = null,
                    int repetitions = 0) :
    base(null,
        queuingUnits,
        activationLogics,
        targetingLogics,
        followUpAction)
    {
        applySettings(settings);

        addRepetitions(repetitions);
    }

    public Ability addRepetitions(int reps)
    {
        if(reps <= 0)
        {
            return this;
        }

        setFollowUpAction(null);

        //copied before the chain is built, so it has no follow ups of its own
        Ability repetition = (Ability) clone();
        repetition.clearActionCosts();
        repetition.selectorLogicModule = new UseFirstCombatActionSelectorLogicModule(rangeTemplate);

        Ability current = this;

        for(int i = 0; i < reps; i++)
        {
            //setFollowUpAction copies what it's given, so each link is a separate copy
            current.setFollowUpAction(repetition);
            current = (Ability) current.followUpAction;
        }

        return this;
    }

	public override void applySettings(CombatActionSettings settings)
	{
		_Key = settings.key;

		name = settings.descriptionParams.name;
		_UseDescription = settings.descriptionParams.useDescription;
		_LoreDescription = settings.descriptionParams.loreDescription;
		icon = settings.descriptionParams.icon;

		damageFormula = settings.damageParams.damageFormula;
		critFormula = settings.damageParams.critFormula;
		cannotDealDamage = settings.damageParams.cannotDealDamage;
        critLogic = settings.damageParams.critLogic;

		_MaximumSlots = settings.frequencyParams.maximumSlots;
		_MaximumCooldown = settings.frequencyParams.maximumCooldown;
		_OnlyUsableDuringSurpriseRound = settings.frequencyParams.onlyUsableDuringSurpriseRound;

		for (int index = 0; index < settings.costParams.costTypes.Length && index < settings.costParams.actionCosts.Length; index++)
		{
			this[settings.costParams.costTypes[index]] = settings.costParams.actionCosts[index];
		}

        _EffectAnimationType = settings.animationParams.effectAnimationType;
        _ActivationAnimationType = settings.animationParams.activationAnimationType;

        requiredStat = settings.requirementParams.requiredStat;
        _RequiredStatLevel = settings.requirementParams.statRequirement;

        _AppliedTrait = settings.traitParams.appliedTrait;

        base.applySettings(settings);
    }

    //convertToJson is for save files, you will never need to save an actions coords so actor/target coords are not saved
    public override string convertToJson()
    {
        return "{\"" + sourceAbilityElementName + "\":\"" + key + "\"}";
    }

	public override string getDamageFormula()
	{
		if(cannotDealDamage)
		{
			return Constants.zeroRating;
		}

        return damageFormula;
	}
	
    public override string getFinalDamageFormula()
    {
		if(cannotDealDamage)
		{
			return Constants.zeroRating;
		}

        return DamageCalculator.combineFormulas(gatherAllNonActionFormulas(a => a.getDamageFormula()), "+" + actorStats.bonusAbilityDamage);
    }

    protected override string gatherAllNonActionFormulas(FormulaDelegate<StatBoostSource> getFormula)
    {
        string allStats = getAllOfOneStatFormula<StatBoostSource>(getStatSource().allStatBoosts, t => getFormula(t));

        AllyStats statSource = getStatSource() as AllyStats;

        if(statSource !=  null)
        {
            string invertedOffHandWeaponFormula = DamageCalculator.invertFormula(getFormula(statSource.equippedItems.getOffHand()));

            allStats = DamageCalculator.combineFormulas(invertedOffHandWeaponFormula, allStats);
        }

        return DamageCalculator.combineFormulas(getFormula(this), allStats);
    }

	public override string getCritFormula()
	{
		if(cannotDealDamage)
		{
			return Constants.zeroRating;
		}

        return critFormula;
	}
	
	public override int maximumSlots => _MaximumSlots;
	
	public override string displayType => CombatActionList.abilityActionTypeName;

	public void setStatRequirements(string statKey)
	{
		this.statKey = statKey;
		_RequiredStatLevel = int.Parse(statKey.Split("-")[1]);
	}

    public virtual void setAppliedTrait(Trait trait)
    {
        _AppliedTrait = trait;
    }

    //IDescribable Methods

	public override void describeSelfRow(DescriptionPanel panel)
	{
		base.describeSelfRow(panel);
		
		panel.setObjectBeingDescribed(this);
		
        DescriptionPanel.setText(panel.nameText, displayName);

        DescriptionPanel.setText(panel.statText, "" + getRequiredStatLevelForDisplay());

        addSlotsTextToRow(panel);
	}
	
	public override bool ineligible
	{
		get
		{
			//Debug.LogError("Checking if " + uniqueName + " is ineligible");

			if (CombatStateManager.inCombat)
			{
				if(actorStats.isStunned)
				{
	                return true;
	            } else
				{
	                return false;
	            }
			}
			else
			{
	            return !meetsStatRequirement;
			}
		}
	}

    public override List<DescriptionPanelBuildingBlock> getDescriptionBuildingBlocks()
    {
        List<DescriptionPanelBuildingBlock> buildingBlocks = base.getDescriptionBuildingBlocks();

        if(getCostDescription().Length > 0)
        {
            buildingBlocks.Add(DescriptionPanelBuildingBlock.getDescriptionBlock(getCostDescription()));
        }

        if (loreDescription.Length > 0)
        {
            buildingBlocks.Add(DescriptionPanelBuildingBlock.getDescriptionBlock(loreDescription));
        }

        return buildingBlocks;
    }

    public override List<IDescribable> getRelatedDescribables()
    {
        List<IDescribable> relatedDescribables = base.getRelatedDescribables();

        foreach(ActionCostType costType in actionCostTypes)
        {
            Trait costTrait = costType.getCostTrait();

            if(costTrait != null)
            {
                costTrait.setTraitHolder(getStatSource());
                relatedDescribables.Add(costTrait);
            }
        }

        return relatedDescribables;
    }

    public string getCostDescription()
    {
        return string.Join("\n", actionCostTypes.Select(costType => costType.getCostDescription(this[costType])));
    }

    //ISortable Methods

    public override int level => _RequiredStatLevel;
}
