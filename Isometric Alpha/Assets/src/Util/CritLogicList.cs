using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public delegate bool CritLogic(int critChance, Stats target);

public static class CritLogicList
{
    public readonly static CritLogic rollAgainstCritFormula = (critChance, target) =>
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
    };

    public readonly static CritLogic critInSurpriseRound = (critChance, target) => CombatStateManager.isPlayerSurpriseRound() ? true : rollAgainstCritFormula(critChance, target);

    public readonly static CritLogic critIfTargetHasCharge = (critChance, target) => target.hasTraitOfType(TraitType.Charge) ? true : rollAgainstCritFormula(critChance, target);

}