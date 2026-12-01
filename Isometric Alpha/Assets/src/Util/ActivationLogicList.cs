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
        //a follow up can outlive its actor's GameObjects
        action.animationCatalog.Add(action.actorStats.combatants.Where(c => c != null)
                                                                .Select(c => new StartAnimation(c,
                                                                            action.activationAnimationType)));
                                                                        
        return action.animationCatalog;
    };

}
