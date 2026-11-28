using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public delegate Catalog<IAnimationUnit> ActivationLogic(CombatAction action);

public static class ActivationLogicList
{
    public readonly static ActivationLogic activationAnimation = (action) =>
    {
        action.animationCatalog.Add(action.actorStats.combatants.Select(c => new StartAnimation(c,
                                                                            action.activationAnimationType)));
                                                                        
        return action.animationCatalog;
    };

}
