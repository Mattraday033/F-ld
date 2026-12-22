using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Linq;
using System.Text.RegularExpressions;

public static class UseDescriptionConstants
{
    public const string healsTargets = "Heals target(s).";
    public const string repositionsTargets = "Repositions target(s).";

    public const string appliesTraitDescStart = "Applies the ";
    public const string appliesTraitDescEnd = " Trait to all targets.";

    public const string removesAllTraitsDescStart = "Removes all ";
    public const string removesSomeTraitsDescStart = "Removes ";
    public const string removesTraitsDescEnd = " Trait(s) from target(s).";

    public const string activatesTimesDescStart = "Activates ";
    public const string activatesTimesDescEnd = " times.";
}

public abstract class UseDescriptionLogicModule
{
    protected CombatAction combatAction;
    public abstract string useDescription
    {
        get;
    }

    public UseDescriptionLogicModule(CombatAction combatAction)
    {
        this.combatAction = combatAction;
    }
}

public class SpecificUseDescription : UseDescriptionLogicModule
{
    private string _UseDescription;
    public override string useDescription
    {
        get
        {
            return _UseDescription;
        }
    }

    public SpecificUseDescription(string description): 
    base(null)
    {
        _UseDescription = description;
    }
}

public class ConstructedUseDescription : UseDescriptionLogicModule
{
    public override string useDescription
    {
        get
        {
            List<string> allDescriptionLines = new List<string>();

            if(!string.IsNullOrEmpty(combatAction.critLogic.useDescriptionAddition)) allDescriptionLines.Add(combatAction.critLogic.useDescriptionAddition);

            int reps = CombatActionUtil.countRepetitions(combatAction);
            if(reps > 1) allDescriptionLines.Add(UseDescriptionConstants.activatesTimesDescStart + reps + UseDescriptionConstants.activatesTimesDescEnd);

            if(combatAction.healsTarget) allDescriptionLines.Add(UseDescriptionConstants.healsTargets);

            if(combatAction.movesTarget) allDescriptionLines.Add(UseDescriptionConstants.repositionsTargets);

            foreach(TargetingLogic logic in combatAction.traitRemovingLogics)
            {
                string start = logic.removedTraitCount < 0 ? UseDescriptionConstants.removesAllTraitsDescStart :
                                                             UseDescriptionConstants.removesSomeTraitsDescStart + logic.removedTraitCount + " ";

                allDescriptionLines.Add(start + logic.removedTraitType.Value + UseDescriptionConstants.removesTraitsDescEnd);
            }

            Trait appliedTrait = combatAction.appliedTrait;

            if(combatAction.appliedTrait != null)
            {
                allDescriptionLines.Add(UseDescriptionConstants.appliesTraitDescStart + appliedTrait.displayName + UseDescriptionConstants.appliesTraitDescEnd);
            }

            string output = "";

            if(allDescriptionLines.Count <= 0) return output;

            for(int i = 0; i < allDescriptionLines.Count; i++)
            {
                output += i < allDescriptionLines.Count - 1 ? allDescriptionLines[i] + "\n" : allDescriptionLines[i];
            }

            return output;
        }
    }

    public ConstructedUseDescription(CombatAction combatAction):
    base(combatAction)
    {

    }

}

public class StartingExuberanceUseDescription : UseDescriptionLogicModule
{
    public override string useDescription
    {
        get
        {

            string output = "";

            output += combatAction.redStacksAtStart > 0 ? combatAction.redStacksAtStart + " " + Constants.redKnifeTextEmbed + " " : "";
            output += combatAction.blueStacksAtStart > 0 ? combatAction.blueStacksAtStart + " " + Constants.blueShieldTextEmbed + " " : "";
            output += combatAction.yellowStacksAtStart > 0 ? combatAction.yellowStacksAtStart + " " + Constants.yellowThornTextEmbed + " " : "";
            output += combatAction.greenStacksAtStart > 0 ? combatAction.greenStacksAtStart + " " + Constants.greenLeafTextEmbed + " " : "";

            return "Gain " + output + " at the start of Combat.";
        }
    }

    public StartingExuberanceUseDescription(CombatAction combatAction): 
    base(combatAction)
    {
        
    }
}

public class TraitUseDescription : UseDescriptionLogicModule
{
    public override string useDescription
    {
        get
        {
            return combatAction?.appliedTrait != null ? combatAction.appliedTrait.getApplicationDescription() : "";
        }
    }

    public TraitUseDescription(CombatAction combatAction): 
    base(combatAction)
    {
        
    }
}

public class ItemUseDescription : UseDescriptionLogicModule
{
    public override string useDescription
    {
        get
        {
            return combatAction?.sourceItem as UsableItem != null ? (combatAction.sourceItem as UsableItem).getUseDescription() : "";
        }
    }

    public ItemUseDescription(CombatAction combatAction): 
    base(combatAction)
    {
        
    }
}

public class EquippedPassiveUseDescription : UseDescriptionLogicModule
{
    public override string useDescription
    {
        get
        {
            return "Applies the " + combatAction.appliedTrait.displayName + " Trait at the start of Combat to whoever equips this Ability to their Action Wheel.";
        }
    }

    public EquippedPassiveUseDescription(CombatAction combatAction): 
    base(combatAction)
    {
        
    }
}