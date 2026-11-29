using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public delegate bool CritLogic(int critChance, Stats statsSource);

public static class CritLogicList
{
    public readonly static CritLogic rollAgainstCritFormula = (critChance, stats) =>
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

    public readonly static CritLogic guaranteedCritInSurpriseRound = (critChance, stats) =>
    {
        return CombatStateManager.isPlayerSurpriseRound() ? true : rollAgainstCritFormula(critChance, stats);
    };
}