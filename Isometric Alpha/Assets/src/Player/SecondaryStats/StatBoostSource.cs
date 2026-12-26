using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class StatBoostSource : INameSource
{
    public abstract string displayName { get; }
    public abstract string uniqueName { get; }

    public abstract Stats getStatSource();

    #region For Display

    public virtual string getDamageTotalForDisplay()
    {
        return "" + getDamageFormulaTotal();
    }

    public virtual string getDamageFormulaForDisplay()
    {
        return getFinalDamageFormula();
    }

    public virtual int getDamageFormulaTotal()
    {
        return 0;
    }

    public virtual string getFinalDamageFormula()
    {
        return "";
    }

    public virtual string getFinalCritFormula()
    {
        return "";
    }

    public virtual int getCritFormulaTotal()
    {
        return 0;
    }

    public virtual string getCritTotalForDisplay()
    {
        return getCritFormulaTotal() + "%";
    }

    public virtual string getCritFormulaForDisplay()
    {
        return "(" + getFinalCritFormula() + ")%";
    }

    #endregion

    #region Generic Stats

    public virtual string getArmorFormula()
    {
        switch (uniqueName)
        {
            case ArmorList.minersHelmetKey:
            case ArmorList.rottenSandalsKey:
            case ArmorList.clothGlovesKey:
            case ArmorList.slaveRagsKey:
            case ArmorList.servantsClothesKey:
                return "1";
            case ArmorList.thatchNecklaceKey:
            case ArmorList.bronzeBadgeKey:
            case ArmorList.delversDreamKey:
            case ArmorList.leatherGlovesKey:
            case ArmorList.leatherBootsKey:
            case ArmorList.salvagedGuardGlovesKey:
            case ArmorList.salvagedGuardBootsKey:
            case ArmorList.cookingPotKey:
                return "2";
            case ArmorList.paddedArmorKey:
            case ArmorList.salvagedGuardHelmKey:
            case ArmorList.bronzeCavalryHelmetKey:
            case ArmorList.leatherArmorKey:
                return "3";
            case ArmorList.potLidKey:
            case ArmorList.salvagedGuardArmorKey:
                return "4";
            case ArmorList.bronzeCuirassKey:
                return "5";
            // case "":
            //     return "6";
            case ArmorList.plumedHelmetKey:
                return "C + 2";
            case ArmorList.wardensShieldKey:
                return "2S+4";
            case ArmorList.martialArtistsBeltKey:
                return "W";
            case ArmorList.priestsShawlKey:
                return "W+C+1";
            case StatSourceNameList.shoredUpKey:
                return "25";
            case StatSourceNameList.exitStrategyKey:
            case StatSourceNameList.shieldedKey:
                return "30";
            case StatSourceNameList.protectedKey:
                return "60";
        }

        return Constants.zeroRating;
    }

    public virtual string getArmorShredFormula()
    {
        switch (uniqueName)
        {
            case ArmorList.unsentLettersKey:
                return "S+4";       
            case CombatActionList.crushingBlowName:
                return "50";
        }

        return Constants.zeroRating;
    }

    public virtual string getCritFormula()
    {
        switch (uniqueName)
        {
            case StatSourceNameList.riledKey:
                return "3";
            case StatSourceNameList.coordinatedKey:
            case StatSourceNameList.chewBuzzKey:
                return "4";
            case ArmorList.salvagedGuardGlovesKey:
                return "D";            
            case ArmorList.luckyTalismanKey:
            case ArmorList.salvagedGuardArmorKey:
            case ArmorList.salvagedGuardBootsKey:
            case ArmorList.salvagedGuardHelmKey:
                return "2";
        }

        return Constants.zeroRating;
    }


    public virtual string getBonusDamageFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getDamageFormula()
    {
        switch (uniqueName)
        {
            case StatSourceNameList.halfHandStanceKey:
            case StatSourceNameList.bloodlustKey:
                return "1";
            case ArmorList.martialArtistsBeltKey:
            case ArmorList.plumedHelmetKey:
                return "2";
            case StatSourceNameList.riledKey:
                return "3";
            case StatSourceNameList.coordinatedKey:
            case StatSourceNameList.predationKey:
            case ArmorList.luckyTalismanKey:
            case StatSourceNameList.chewBuzzKey:
                return "4";
            case StatSourceNameList.cohesionKey:
                return "6";
            case StatSourceNameList.ralliedKey:
            case StatSourceNameList.chewKey:
                return "8";
            case StatSourceNameList.standTogetherKey:
                return "W + C";
            case StatSourceNameList.collectivePunishmentKey:
                return "S + D";
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getInvulnerableFormula()
    {
        switch (uniqueName)
        {
            case StatSourceNameList.halfHandStanceKey:
                return "1";
            case StatSourceNameList.shieldedKey:
                return "5";            
            case StatSourceNameList.shoredUpKey:
            case StatSourceNameList.exitStrategyKey:
                return "10";
            case StatSourceNameList.protectedKey:
                return "15";
            case ArmorList.wardensShieldKey:
                return "S+1";
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getVulnerableFormula()
    {
        switch (uniqueName)
        {
            case StatSourceNameList.roastedKey:
                return "2";
            case StatSourceNameList.acidVomitKey:
                return "4";
            case StatSourceNameList.bristledKey:
            case StatSourceNameList.woundedKey:
                return "5";
            case StatSourceNameList.insecureKey:
            case StatSourceNameList.caveMadnessKey:
                return "7";
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getHealingBoostFormula()
    {
        switch (uniqueName)
        {
            case NPCNameList.weft + ZoneOfInfluenceTrait.zoiTraitName:
                return "2C";
            case ArmorList.priestsShawlKey:
                return "3";
            default:
                return Constants.zeroRating;
        }
    }

    #endregion

    #region PrimaryStats

    public virtual string getBonusStrengthFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusDexterityFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusWisdomFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusCharismaFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    #endregion

    #region Secondary Stats

    //Strength Stats
    public virtual string getBonusWoundResistanceFormula()
    {
        switch (uniqueName)
        {
            case NPCNameList.gaspar + ZoneOfInfluenceTrait.zoiTraitName:
                return Strength.woundResistPerStrength+"C";
            case ArmorList.bronzeBadgeKey:
                return "10";
        }

        return Constants.zeroRating;
    }

    public virtual string getBonusCriticalDamageMultiplierFormula()
    {
        switch (uniqueName)
        {
            case ArmorList.leatherArmorKey:
                return "S+1";
            case ArmorList.leatherGlovesKey:
            case ArmorList.leatherBootsKey:
                return "3";
            case ArmorList.martialArtistsBeltKey:
                return "1";
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusHealthFormula()
    {
        switch (uniqueName)
        {
            case ArmorList.bronzeCavalryHelmetKey:
                return "5";
            case ArmorList.bronzeCuirassKey:
                return "S+4";     
            case ArmorList.unsentLettersKey:
                return "C+4";       
            default:
                return Constants.zeroRating;
        }
    }

    //Dexterity Stats
    public virtual string getBonusSurpriseRoundDamageFormula()
    {
        switch (uniqueName)
        {
            case NPCNameList.carter + ZoneOfInfluenceTrait.zoiTraitName:
                return "5C";
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusArmorFormula()
    {
        switch (uniqueName)
        {
            case NPCNameList.thatch + ZoneOfInfluenceTrait.zoiTraitName:
                int chaArmor = DamageCalculator.calculateFormula(Dexterity.extraArmorMultiplier + "C", PartyManager.getPartyMember(NPCNameList.thatch).stats);
                int strArmor = DamageCalculator.calculateFormula(Dexterity.extraArmorMultiplier + "S", PartyManager.getPartyMember(NPCNameList.thatch).stats);

                if(chaArmor > strArmor)
                {
                    return chaArmor.ToString();
                } else
                {
                    return strArmor.ToString();
                }
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusArmorPenetrationFormula()
    {
        switch (uniqueName)
        {
            case StatSourceNameList.predationKey:
                return "10";
            default:
                return Constants.zeroRating;
        }
    }

    //Wisdom Stats
    public virtual string getBonusPassiveSlotsFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusWeaponSlotsFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusMentalResistanceFormula()
    {
        switch (uniqueName)
        {
            case NPCNameList.nandor + ZoneOfInfluenceTrait.zoiTraitName:
                return Wisdom.mentalResistPerWisdom+"C";
            case ArmorList.delversDreamKey:
                return "10";
            case ArmorList.priestsShawlKey:
                return "5";
        }

        return Constants.zeroRating;
    }

    //Charisma Stats
    public virtual string getBonusSynergyFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusExuberancesFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusZOIPotencyFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    #endregion

    #region Stacks At Start

    public bool givesExuberancesAtStart =>  redStacksAtStart    > 0 || 
                                            blueStacksAtStart   > 0 ||
                                            yellowStacksAtStart > 0 ||
                                            greenStacksAtStart  > 0;

    public virtual int redStacksAtStart
    {
        get
        {
            switch (uniqueName)
            {
                case CharismaCombatActions.unflinchingName:
                    return CharismaCombatActions.unflinchingStackBonus;
                case CharismaCombatActions.versatileName:
                    return CharismaCombatActions.versatileStackBonus;
                default:
                    return Constants.zeroStacksAtStart;
            }
        }
    }

    public virtual int blueStacksAtStart
    {
        get
        {
            switch (uniqueName)
            {
                case CharismaCombatActions.versatileName:
                    return CharismaCombatActions.versatileStackBonus;
                default:
                    return Constants.zeroStacksAtStart;
            }
        }
    }

    public virtual int yellowStacksAtStart
    {
        get
        {
            switch (uniqueName)
            {
                case CharismaCombatActions.versatileName:
                    return CharismaCombatActions.versatileStackBonus;
                default:
                    return Constants.zeroStacksAtStart;
            }
        }
    }

    public virtual int greenStacksAtStart
    {
        get
        {
            switch (uniqueName)
            {
                case CharismaCombatActions.versatileName:
                    return CharismaCombatActions.versatileStackBonus;
                default:
                    return Constants.zeroStacksAtStart;
            }
        }
    }

    #endregion

    #region Party Stats

    public virtual string getBonusRegenFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusSurpriseRoundsFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusRetreatChanceFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusPartyActionsFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusPartySlotsFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusGoldMultiplierFormula()
    {
        switch (uniqueName)
        {
            case ArmorList.silverSpoonKey:
                return "20";
        }

        return Constants.zeroRating;
    }
    
    public virtual string getBonusDiscountFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusVolleyAccuracyFormula()
    {
        switch (uniqueName)
        {
            case ArmorList.signalTorchKey:
                return "20";
            default:
                return Constants.zeroRating;
        }
    }

    #endregion

    #region Skills
    public virtual string getBonusIntimidateChargesFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusCunningChargesFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusObservationLevelFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }

    public virtual string getBonusLeadershipUsesFormula()
    {
        switch (uniqueName)
        {
            default:
                return Constants.zeroRating;
        }
    }
    #endregion

    public delegate string SumFormulaDelegate<T>(T t);

    public static int calculateAllStatFormulas(List<StatBoostSource> statBoostSources, SumFormulaDelegate<StatBoostSource> formulaDelegate)
    {
        int sum = 0;

        foreach(StatBoostSource source in statBoostSources)
        {
            if(source == null || source.getStatSource() == null)
            {
                continue;
            }

            sum += DamageCalculator.calculateFormula(formulaDelegate(source), source.getStatSource());
        }

        return sum;
    }

    public static double calculateAllStatFormulasAsPercentageDouble(List<StatBoostSource> statBoostSources, SumFormulaDelegate<StatBoostSource> formulaDelegate)
    {
        double sum = 0;

        foreach(StatBoostSource source in statBoostSources)
        {
            if(source == null || source.getStatSource() == null)
            {
                continue;
            }

            sum += DamageCalculator.calculateFormula(formulaDelegate(source), source.getStatSource());
        }

        return sum / 100.0;
    }

    public static float calculateAllStatFormulasAsPercentageFloat(List<StatBoostSource> statBoostSources, SumFormulaDelegate<StatBoostSource> formulaDelegate)
    {
        float sum = 0;

        foreach(StatBoostSource source in statBoostSources)
        {
            if(source == null || source.getStatSource() == null)
            {
                continue;
            }

            sum += DamageCalculator.calculateFormula(formulaDelegate(source), source.getStatSource());
        }

        return sum / 100.0f;
    }

    public static List<StatBoostSource> getAllStatBoosts(IEnumerable statBoostList)
    {
        List<StatBoostSource> statBoosts = new List<StatBoostSource>();

        foreach (StatBoostSource statBoost in statBoostList)
        {
            if (statBoost != null)
            {
                statBoosts.Add(statBoost);
            }
        }

        return statBoosts;
    }

    public static string getAllOfOneStatFormula<T>(IEnumerable enumerable, FormulaDelegate<T> getFormula)
    {
        string totalFormula = "+0";

        foreach(T source in enumerable)
        {
            if(source != null)
            {
                totalFormula = DamageCalculator.combineFormulas(totalFormula, getFormula(source));
            }
        }

        return totalFormula;   
    }

    public static List<DescriptionPanelBuildingBlock> getStatBoostDescriptionBuildingBlocks(Stats statsSource, StatBoostSource boostSource)
    {
        List<DescriptionPanelBuildingBlock> blocks = new List<DescriptionPanelBuildingBlock>();

        if(statsSource == null || boostSource == null)
        {
            return blocks;
        }

        #region Generic Stats

        if (!boostSource.getDamageFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getDamageBlock(DamageCalculator.calculateFormula(boostSource.getDamageFormula(), statsSource).ToString(), boostSource.getDamageFormula()));
        }

        if (!boostSource.getBonusDamageFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getBonusDamageBlock(DamageCalculator.calculateFormula(boostSource.getBonusDamageFormula(), statsSource).ToString()), boostSource.getBonusDamageFormula()));
        }

        if (!boostSource.getCritFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getCritBlock(DamageCalculator.calculateFormula(boostSource.getCritFormula(), statsSource).ToString(), boostSource.getCritFormula()));
        }
        
        if (!boostSource.getInvulnerableFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getInvulnerableBlock(DamageCalculator.calculateFormula(boostSource.getInvulnerableFormula(), statsSource).ToString(), boostSource.getInvulnerableFormula()));
        }

        if (!boostSource.getArmorFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getArmorBlock((DamageCalculator.calculateFormula(boostSource.getArmorFormula(), statsSource)).ToString() + "%", boostSource.getArmorFormula()));
        }

        if (!boostSource.getArmorShredFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getArmorShredBlock(DamageCalculator.calculateFormula(boostSource.getArmorShredFormula(), statsSource).ToString() + "%", boostSource.getArmorShredFormula()));
        }

        if (!boostSource.getVulnerableFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getVulnerableBlock(DamageCalculator.calculateFormula(boostSource.getVulnerableFormula(), statsSource).ToString(), boostSource.getVulnerableFormula()));
        }

        if (!boostSource.getHealingBoostFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getHealingBoostBlock(DamageCalculator.calculateFormula(boostSource.getHealingBoostFormula(), statsSource).ToString(), boostSource.getHealingBoostFormula()));
        }

        #endregion

        #region PrimaryStats

        if (!boostSource.getBonusStrengthFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getStrengthBlock(DamageCalculator.calculateFormula(boostSource.getBonusStrengthFormula(), statsSource).ToString()), boostSource.getBonusStrengthFormula()));
        }

        if (!boostSource.getBonusDexterityFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getDexterityBlock(DamageCalculator.calculateFormula(boostSource.getBonusDexterityFormula(), statsSource).ToString()), boostSource.getBonusDexterityFormula()));
        }

        if (!boostSource.getBonusWisdomFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getWisdomBlock(DamageCalculator.calculateFormula(boostSource.getBonusWisdomFormula(), statsSource).ToString()), boostSource.getBonusWisdomFormula()));
        }

        if (!boostSource.getBonusCharismaFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getCharismaBlock(DamageCalculator.calculateFormula(boostSource.getBonusCharismaFormula(), statsSource).ToString()), boostSource.getBonusCharismaFormula()));
        }
        #endregion

        #region Secondary Stats

        //Strength Stats

        if (!boostSource.getBonusHealthFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getBonusHealthBlock(DamageCalculator.calculateFormula(boostSource.getBonusHealthFormula(), statsSource).ToString()), boostSource.getBonusHealthFormula()));
        }

        if (!boostSource.getBonusCriticalDamageMultiplierFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getCriticalHitDamageBlock(DamageCalculator.calculateFormula(boostSource.getBonusCriticalDamageMultiplierFormula(), statsSource).ToString() + "%"), boostSource.getBonusCriticalDamageMultiplierFormula()));
        }

        if (!boostSource.getBonusWoundResistanceFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getWoundResistBlock(DamageCalculator.calculateFormula(boostSource.getBonusWoundResistanceFormula(), statsSource).ToString() + "%"), boostSource.getBonusWoundResistanceFormula()));
        }

        //Dexterity Stats

        if (!boostSource.getBonusSurpriseRoundDamageFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getSurpriseRoundDamageMultiplierBlock(DamageCalculator.calculateFormula(boostSource.getBonusSurpriseRoundDamageFormula(), statsSource).ToString()), boostSource.getBonusSurpriseRoundDamageFormula()));
        }

        if (!boostSource.getBonusArmorFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getArmorBlock(DamageCalculator.calculateFormula(boostSource.getBonusArmorFormula(), statsSource).ToString()), boostSource.getBonusArmorFormula()));
        }

        if (!boostSource.getBonusArmorPenetrationFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getArmorPenetrationBlock(DamageCalculator.calculateFormula(boostSource.getBonusArmorPenetrationFormula(), statsSource).ToString() + "%"), boostSource.getBonusArmorPenetrationFormula()));
        }

        //Wisdom Stats

        if (!boostSource.getBonusPassiveSlotsFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getPassiveSlotsBlock(DamageCalculator.calculateFormula(boostSource.getBonusPassiveSlotsFormula(), statsSource).ToString()), boostSource.getBonusPassiveSlotsFormula()));
        }

        if (!boostSource.getBonusWeaponSlotsFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getBonusWeaponSlotsBlock(DamageCalculator.calculateFormula(boostSource.getBonusWeaponSlotsFormula(), statsSource).ToString()), boostSource.getBonusWeaponSlotsFormula()));
        }

        if (!boostSource.getBonusMentalResistanceFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getMentalResistBlock(DamageCalculator.calculateFormula(boostSource.getBonusMentalResistanceFormula(), statsSource).ToString() + "%"), boostSource.getBonusMentalResistanceFormula()));
        }

        //Charisma Stats

        if (!boostSource.getBonusSynergyFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getSynergyBlock(DamageCalculator.calculateFormula(boostSource.getBonusSynergyFormula(), statsSource).ToString()), boostSource.getBonusSynergyFormula()));
        }

        if (!boostSource.getBonusExuberancesFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getBonusExuberancesBlock(DamageCalculator.calculateFormula(boostSource.getBonusExuberancesFormula(), statsSource).ToString()), boostSource.getBonusExuberancesFormula()));
        }

        // if (!boostSource.getBonusZOIPotencyFormula().Equals(Constants.zeroRating))
        // {
        //     blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getZOIBlock(DamageCalculator.calculateFormula(boostSource.getBonusZOIPotencyFormula(), statsSource).ToString()), boostSource.getBonusZOIPotencyFormula()));
        // }

        #endregion

        #region Party Stats

        if (!boostSource.getBonusRegenFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getRegenBlock(DamageCalculator.calculateFormula(boostSource.getBonusRegenFormula(), statsSource).ToString()), boostSource.getBonusRegenFormula()));
        }

        if (!boostSource.getBonusRetreatChanceFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getRetreatChanceBlock(DamageCalculator.calculateFormula(boostSource.getBonusRetreatChanceFormula(), statsSource).ToString() + "%"), boostSource.getBonusRetreatChanceFormula()));
        }

        if (!boostSource.getBonusSurpriseRoundsFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getSurpriseRoundAmountBlock(DamageCalculator.calculateFormula(boostSource.getBonusSurpriseRoundsFormula(), statsSource).ToString()), boostSource.getBonusSurpriseRoundsFormula()));
        }

        if (!boostSource.getBonusPartySlotsFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getPartySlotsBlock(DamageCalculator.calculateFormula(boostSource.getBonusPartySlotsFormula(), statsSource).ToString()), boostSource.getBonusPartySlotsFormula()));
        }

        if (!boostSource.getBonusPartyActionsFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getPartyActionsBlock(DamageCalculator.calculateFormula(boostSource.getBonusPartyActionsFormula(), statsSource).ToString()), boostSource.getBonusPartyActionsFormula()));
        }

        if (!boostSource.getBonusGoldMultiplierFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getGoldMultiplierBlock(DamageCalculator.calculateFormula(boostSource.getBonusGoldMultiplierFormula(), statsSource).ToString()+"%"), boostSource.getBonusGoldMultiplierFormula()));
        }

        if (!boostSource.getBonusDiscountFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getDiscountBlock(DamageCalculator.calculateFormula(boostSource.getBonusDiscountFormula(), statsSource).ToString()), boostSource.getBonusDiscountFormula()));
        }

        if (!boostSource.getBonusVolleyAccuracyFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getVolleyBlock(DamageCalculator.calculateFormula(boostSource.getBonusVolleyAccuracyFormula(), statsSource).ToString() + "%"), boostSource.getBonusVolleyAccuracyFormula()));
        }

        #endregion

        #region Skills

        if (!boostSource.getBonusIntimidateChargesFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getIntimidateBlock(DamageCalculator.calculateFormula(boostSource.getBonusIntimidateChargesFormula(), statsSource).ToString()), boostSource.getBonusIntimidateChargesFormula()));
        }

        if (!boostSource.getBonusCunningChargesFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getCunningBlock(DamageCalculator.calculateFormula(boostSource.getBonusCunningChargesFormula(), statsSource).ToString()), boostSource.getBonusCunningChargesFormula()));
        }

        if (!boostSource.getBonusObservationLevelFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getObservationBlock(DamageCalculator.calculateFormula(boostSource.getBonusObservationLevelFormula(), statsSource).ToString()), boostSource.getBonusObservationLevelFormula()));
        }

        if (!boostSource.getBonusLeadershipUsesFormula().Equals(Constants.zeroRating))
        {
            blocks.Add(DescriptionPanelBuildingBlock.getBlockWithFormula(DescriptionPanelBuildingBlock.getLeadershipBlock(DamageCalculator.calculateFormula(boostSource.getBonusLeadershipUsesFormula(), statsSource).ToString()), boostSource.getBonusLeadershipUsesFormula()));
        }

        #endregion



        return blocks;
    }
}