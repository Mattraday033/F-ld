using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public delegate bool CritLogicDelegate(int critChance, Stats target);

//a crit delegate plus when it guarantees a crit, so use descriptions can ask without rolling on a dummy target
public class CritLogic
{
    public readonly CritLogicDelegate logic;

    //null when the target's traits don't guarantee a crit
    public readonly TraitType? guaranteedCritTraitType;

    public readonly string useDescriptionAddition;

    public CritLogic(CritLogicDelegate logic, TraitType? guaranteedCritTraitType = null, string useDescriptionAddition = "")
    {
        this.logic = logic;
        this.guaranteedCritTraitType = guaranteedCritTraitType;

        this.useDescriptionAddition = useDescriptionAddition;
    }

    public bool Invoke(int critChance, Stats target) => logic(critChance, target);
}

public static class CritLogicList
{
    public readonly static CritLogic rollAgainstCritFormula = new CritLogic((critChance, target) =>
    {
        if (critChance >= DamageCalculator.critAutoSuccessThreshold)
        {
            return true;
        }

        if (critChance <= DamageCalculator.critAutoFailureThreshold)
        {
            return false;
        }

        int critRoll = UnityEngine.Random.Range(1, 100);

        return critRoll <= critChance;
    });

    public readonly static CritLogic critInSurpriseRound = new CritLogic((critChance, target) => CombatStateManager.isPlayerSurpriseRound() ? true : rollAgainstCritFormula.Invoke(critChance, target),
                                                                            useDescriptionAddition: "Guaranteed to crit during the Surprise Round.");

    //always crits a target holding a trait of the type, otherwise rolls as normal
    public static CritLogic critIfTargetHasTraitOfType(TraitType traitType) =>
        new CritLogic((critChance, target) => target.hasTraitOfType(traitType) ? true : rollAgainstCritFormula.Invoke(critChance, target),
                      guaranteedCritTraitType: traitType,
                      useDescriptionAddition: "Guaranteed to crit if target(s) has a " + traitType.ToFriendlyString() + "Type Trait.");

    public readonly static CritLogic critIfTargetHasCharge = critIfTargetHasTraitOfType(TraitType.Charge);

}
