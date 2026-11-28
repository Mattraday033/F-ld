using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class Formula
{
	public const char strChar = 'S';
	public const char dexChar = 'D';
	public const char wisChar = 'W';
	public const char chaChar = 'C';
	public const char plusChar = '+';
	public const char minusChar = '-';

    private Dictionary<PrimaryStat, int> formulaDict = new Dictionary<PrimaryStat, int>();

    //true when a section couldn't be read and an error was logged
    public bool hadParseError { get; private set; }

    public Formula(string formula)
    {
        formula = formula.ToUpper().Replace(" ","");

        if(formula.Length <= 0 ||
           formula.Equals(Constants.zeroBonus)||
           formula.Equals(Constants.zeroRating))
        {
            return;
        }

        List<string> sections = new List<string>();

        for(int i = 0; i < formula.Length; i++)
        {
            if(characterIsStatMarker(formula[i]) || 
                ((i+1) < formula.Length && characterIsSectionBreak(formula[i+1])))
            {
                sections.Add(formula.Substring(0, i+1));
                formula = formula.Substring(i+1, formula.Length-(i+1));
                i = -1;
            }
        }

        if(formula.Length > 0) //Capturing final portion if there is anything left
        {
            sections.Add(formula);
        }

        foreach(string section in sections)
        {
            if(section.Length <= 0)
            {
                continue;
            }

            PrimaryStat key = PrimaryStat.None;
            int value = 0;

            switch(section[section.Length-1])
            {
                case strChar:
                    key = PrimaryStat.Strength;
                    break;
                case dexChar:
                    key = PrimaryStat.Dexterity;
                    break;
                case wisChar:
                    key = PrimaryStat.Wisdom;
                    break;
                case chaChar:
                    key = PrimaryStat.Charisma;
                    break;
            }

            if(key == PrimaryStat.None)
            {
                try
                {
                    value = int.Parse(section);
                } catch(Exception e)
                {
                    Debug.LogError("Exception found: " + section);
                    hadParseError = true;
                }
                
            } else if(section.Length == 1 || (section.Split(plusChar).Length > 1 && 
                        section.Split(plusChar)[Constants.indexOne].Length == 1))
            {
                value = 1;
            } else if(section.Split(minusChar).Length > 1 && 
                        section.Split(minusChar)[Constants.indexOne].Length == 1)
            {
                value = -1;
            } else
            {
                value = int.Parse(section.Substring(0, section.Length-1));
            }

            addSectionToDict(key, value);
        }
    }
    
    private void addSectionToDict(PrimaryStat key, int value)
    {
        if(!formulaDict.ContainsKey(key))
        {
            formulaDict.Add(key, value);
            return;
        }

        formulaDict[key] += value;
    }

    public void combine(Formula other)
    {
        foreach(KeyValuePair<PrimaryStat, int> kvp in other.formulaDict)
        {
            addSectionToDict(kvp.Key, kvp.Value);
        }
    }

    public string getFormula()
    {
        string output = Constants.emptyString;

        output += getSectionOfFormula(PrimaryStat.Strength, output.Length > 0);
        output += getSectionOfFormula(PrimaryStat.Dexterity, output.Length > 0);
        output += getSectionOfFormula(PrimaryStat.Wisdom, output.Length > 0);
        output += getSectionOfFormula(PrimaryStat.Charisma, output.Length > 0);
        output += getSectionOfFormula(PrimaryStat.None, output.Length > 0);

        if(output.Equals(Constants.emptyString))
        {
            output = Constants.zeroRating;
        }
        
        return output;
    }

    public string getFormulaInverted()
    {
        string output = Constants.emptyString;

        output += getSectionOfFormula(PrimaryStat.Strength, output.Length > 0);

        if(output.Length > 0 && !output.Contains(plusChar) && !output.Contains(minusChar))
        {
            output = minusChar + output;
        } else if(output.Contains(minusChar))
        {
            output = output.Replace(minusChar+"", "");
        }

        string dexSection = getSectionOfFormula(PrimaryStat.Dexterity, output.Length > 0);

        if((dexSection.Length > 0 && !dexSection.Contains(plusChar) && !dexSection.Contains(minusChar)) || dexSection.Contains(plusChar))
        {
            output += minusChar + dexSection.Replace(plusChar+"", "");
        } else if(dexSection.Contains(minusChar) && output.Length > 0)
        {
            output += plusChar + dexSection.Replace(minusChar+"", "");
        } else if(dexSection.Contains(minusChar) && output.Length <= 0)
        {
            output += dexSection.Replace(minusChar+"", "");
        }

        string wisSection = getSectionOfFormula(PrimaryStat.Wisdom, output.Length > 0);

        if(wisSection.Length > 0 && ((!wisSection.Contains(plusChar) && !wisSection.Contains(minusChar)) || wisSection.Contains(plusChar)))
        {
            output += minusChar + wisSection.Replace(plusChar+"", "");
        } else if(wisSection.Contains(minusChar) && output.Length > 0)
        {
            output += plusChar + wisSection.Replace(minusChar+"", "");
        } else if(wisSection.Contains(minusChar) && output.Length <= 0)
        {
            output += wisSection.Replace(minusChar+"", "");
        }

        string chaSection = getSectionOfFormula(PrimaryStat.Charisma, output.Length > 0);

        if(chaSection.Length > 0 && ((!chaSection.Contains(plusChar) && !chaSection.Contains(minusChar)) || chaSection.Contains(plusChar)))
        {
            output += minusChar + chaSection.Replace(plusChar+"", "");
        } else if(chaSection.Contains(minusChar) && output.Length > 0)
        {
            output += plusChar + chaSection.Replace(minusChar+"", "");
        } else if(chaSection.Contains(minusChar) && output.Length <= 0)
        {
            output += chaSection.Replace(minusChar+"", "");
        }

        string bonusSection = getSectionOfFormula(PrimaryStat.None, output.Length > 0);

        if(bonusSection.Length > 0 && ((!bonusSection.Contains(plusChar) && !bonusSection.Contains(minusChar)) || bonusSection.Contains(plusChar)))
        {
            output += minusChar + bonusSection.Replace(plusChar+"", "");
        } else if(bonusSection.Contains(minusChar) && output.Length > 0)
        {
            output += plusChar + bonusSection.Replace(minusChar+"", "");
        } else if(bonusSection.Contains(minusChar) && output.Length <= 0)
        {
            output += bonusSection.Replace(minusChar+"", "");
        }

        if(output.Equals(Constants.emptyString))
        {
            output = Constants.zeroRating;
        }

        return output;
    }

    private string getSectionOfFormula(PrimaryStat key, bool sectionAdded)
    {
        string output = Constants.emptyString;

        if(formulaDict.ContainsKey(key) && 
            formulaDict[key] != 0)
        {
            if(formulaDict[key] < 0)
            {
                // output += minusChar;
            } else if(sectionAdded && formulaDict[key] > 0)
            {
                output += plusChar;
            }

            if((formulaDict[key] != 1 && 
                formulaDict[key] != -1) || key == PrimaryStat.None)
            {
                output += formulaDict[key];
            }

            output += convertKeyToChar(key);
        }

        return output;
    }

    private string convertKeyToChar(PrimaryStat stat)
    {
        switch(stat)
        {
            case PrimaryStat.Strength:
                return strChar.ToString();
            case PrimaryStat.Dexterity:
                return dexChar.ToString();
            case PrimaryStat.Wisdom:
                return wisChar.ToString();
            case PrimaryStat.Charisma:
                return chaChar.ToString();
            default:
                return "";
        }
    }


    public int calculateFormula(Stats source)
    {
        int output = 0;

        foreach(KeyValuePair<PrimaryStat, int> kvp in formulaDict)
        {
            switch(kvp.Key)
            {
                case PrimaryStat.Strength:

                    if(source == null) continue;

                    output += kvp.Value * source.totalStrength;
                    break;

                case PrimaryStat.Dexterity:

                    if(source == null) continue;

                    output += kvp.Value * source.totalDexterity;
                    break;

                case PrimaryStat.Wisdom:
                    if(source == null) continue;

                    output += kvp.Value * source.totalWisdom;
                    break;

                case PrimaryStat.Charisma:

                    if(source == null) continue;

                    output += kvp.Value * source.totalCharisma;
                    break;

                case PrimaryStat.None:

                    output += kvp.Value;
                    break;
            }
        }

        return output;
    }

    public int calculateBonusDamage()
    {
        if(!formulaDict.ContainsKey(PrimaryStat.None))
        {
            return 0;
        }

        return formulaDict[PrimaryStat.None];
    }

    public string multiplyFormula(int multiplier)
    {
        Dictionary<PrimaryStat, int> newFormulaDict = new Dictionary<PrimaryStat, int>();

        foreach(KeyValuePair<PrimaryStat, int> kvp in formulaDict)
        {
            newFormulaDict[kvp.Key] = formulaDict[kvp.Key] * multiplier;
        }

        formulaDict = newFormulaDict;

        return getFormula();
    }

    private static bool characterIsStatMarker(char character)
    {
        switch(character)
        {
            case strChar:
            case dexChar:
            case wisChar:
            case chaChar:
                return true;
            default:
                return false;
        }
    }

    private static bool characterIsSectionBreak(char character)
    {
        switch(character)
        {
            case plusChar:
            case minusChar:
                return true;
            default:
                return false;
        }
    }
}

public static class DamageCalculator
{	
	public const int critAutoSuccessThreshold = 100;
	public const int critAutoFailureThreshold = 0;

	public const double baseCriticalDamage = 1.5;

    public static Stats noStatsSource
    {
        get;
        private set;
    }
    private static Stats currentStatSource;

    //each table is a pure function of its key, so nothing in them ever goes out of date
    private static readonly Dictionary<string, Formula> parsedFormulaCache = new Dictionary<string, Formula>();
    private static readonly Dictionary<(string, string), string> combinedFormulaCache = new Dictionary<(string, string), string>();
    private static readonly Dictionary<(string, int), string> multipliedFormulaCache = new Dictionary<(string, int), string>();
    private static readonly Dictionary<string, string> invertedFormulaCache = new Dictionary<string, string>();

    static DamageCalculator()
    {

    }

	public static string combineFormulas(string f1, string f2)
	{
        if(combinedFormulaCache.TryGetValue((f1, f2), out string cachedFormula))
        {
            return cachedFormula;
        }

        Formula formula = new Formula(f1);
        Formula other = new Formula(f2);

        formula.combine(other);

        string combinedFormula = formula.getFormula();

        if(!formula.hadParseError && !other.hadParseError)
        {
            combinedFormulaCache[(f1, f2)] = combinedFormula;
        }

        return combinedFormula;
	}

    //Formulas handed out here are shared, so only read from them: combine() and multiplyFormula() change the Formula they're called on
    private static Formula getParsedFormula(string formula)
    {
        //a null formula skips the lookup so it throws the same NullReferenceException it always has
        if(formula != null && parsedFormulaCache.TryGetValue(formula, out Formula cachedFormula))
        {
            return cachedFormula;
        }

        Formula parsedFormula = new Formula(formula);

        //a formula that logged a parse error isn't kept, so it logs again every time it's asked for
        if(!parsedFormula.hadParseError)
        {
            parsedFormulaCache[formula] = parsedFormula;
        }

        return parsedFormula;
    }

    private static int calculateFormula(string damageFormula)
    {
        return calculateFormula(damageFormula, currentStatSource);
    }

    public static int calculateFormula(string damageFormula, Stats statSource)
    {
        Formula formula = getParsedFormula(damageFormula);

        return formula.calculateFormula(statSource);
    }
	
	public static int calculateBonusDamage(string damageFormula)
    {
        Formula formula = getParsedFormula(damageFormula);

        return formula.calculateBonusDamage();
	}
	
	public static bool rollCritChance(CombatAction action)
	{
        return isACrit(action.getCritFormula(), action.uniqueName);
    }

	public static bool isACrit(string critFormula, string critKey)
	{
		bool isCrit = false;

		if(isGuaranteedCrit(critKey))
		{
            isCrit = true;
		} else
		{
            int critChance = calculateFormula(critFormula);

			if (critChance >= critAutoSuccessThreshold)
			{
				isCrit = true;
			}
			else if (critChance <= critAutoFailureThreshold)
			{
                isCrit = false;
			}
			else
			{
                int critRoll = UnityEngine.Random.Range(1, 100);

                if (critRoll <= critChance)
                {
                    isCrit = true;
                }
                else
                {
                    isCrit = false;
                }
            }
        }

		if(isCrit)
		{
			queueCritCombatAction(critKey);

        }

		return isCrit;
    }

    public static bool isGuaranteedCrit(string key)
    {
        bool critStatus = false;

        switch (key)
        {
            case CombatActionList.waylayName:
                if (CombatStateManager.isPlayerSurpriseRound())
                {
                    critStatus = true;
                }
                break;
            default:
                critStatus = false;
                break;
        }

        return critStatus;
    }

	private static void queueCritCombatAction(string critKey)
	{
        switch (critKey)
        {
            case CombatActionList.crippleName:

				CombatAction fear = CombatActionList.getCombatAction(currentStatSource, CombatActionList.fearName);

				Selector targetSelector = TraitList.chaotic.findTargetLocation(SelectorFactory.buildByTemplate(fear.getRangeTemplate()), CombatGrid.getAllAliveEnemyCombatants());

				if (currentStatSource.positions.Count > 0)
				{
					fear.actorStats = currentStatSource;
				} else
                {
                    return;
                }
				fear.selector = targetSelector;
				//fear.setTargetCoords(targetSelector.getCoords());

				CombatActionManager.addCritCombatAction(fear);

				return;
        }
    }
	
    public static string invertFormula(string f1)
    {
        //a null formula skips the lookup, as it does in getParsedFormula()
        if(f1 != null && invertedFormulaCache.TryGetValue(f1, out string cachedFormula))
        {
            return cachedFormula;
        }

        Formula formula = getParsedFormula(f1);

        string invertedFormula = formula.getFormulaInverted();

        if(!formula.hadParseError)
        {
            invertedFormulaCache[f1] = invertedFormula;
        }

        return invertedFormula;
    }

    public static string multiplyFormula(string f1, int multiplier)
    {
        if(multipliedFormulaCache.TryGetValue((f1, multiplier), out string cachedFormula))
        {
            return cachedFormula;
        }

        Formula formula = new Formula(f1);

        string multipliedFormula = formula.multiplyFormula(multiplier);

        if(!formula.hadParseError)
        {
            multipliedFormulaCache[(f1, multiplier)] = multipliedFormula;
        }

        return multipliedFormula;
    }

	/* idea for universal findFinalDamage, may not use
    public static int findFinalDamage(Stats actor, Stats target, string damageFormula, bool isCrit)
    {
        if (actor == null)
        {
			throw new IOException("actor == null");
        } else if(target == null)
		{
            throw new IOException("target == null");
        }

		int baseDamage = DamageCalculator.calculateFormula(damageFormula);
		int damageAfterActorMods = actor.modifyOutgoingDamage(baseDamage);

		int damageAfterCritCalc;

        if (isCrit)
        {
            damageAfterCritCalc = (int)(damageAfterActorMods * actor.getCritDamageMultiplier());
            damageAfterCritCalc += (int)((float)target.getTotalHealth() * actor.getDevastatingCriticalPercentage()); //will return 0f if not a devastatingCritical
        } else
		{
			damageAfterCritCalc = damageAfterActorMods;
        }

		int damageAfterSurpriseModifier;

		if (CombatStateManager.isPlayerSurpriseRound() && actor == currentStatSource)
		{
            damageAfterSurpriseModifier = (int)((float)damageAfterCritCalc * actor.getSurpriseDamageMultiplier());
		} else
		{
			damageAfterSurpriseModifier = damageAfterCritCalc;
        }

		int finalDamage = target.modifyIncomingDamage(damageAfterSurpriseModifier);

        return new int[] { finalDamage };
    } */
}
