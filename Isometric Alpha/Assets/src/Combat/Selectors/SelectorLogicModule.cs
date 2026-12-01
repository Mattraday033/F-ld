using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Linq;
using System.Text.RegularExpressions;


public class SelectorLogicModule
{
    public SelectorLogicModule(SelectorTemplate rangeTemplate,
                                    bool canMoveSelector = true,
                                    bool requiresTargeting = true)
    {
        this.rangeTemplate = rangeTemplate;

        this.canMoveSelector = canMoveSelector;
        this.requiresTargeting = requiresTargeting;
    }

    protected CombatAction _CombatAction;
    public CombatAction combatAction
    {
        get
        {
            return _CombatAction;
        }
        protected set
        {
            _CombatAction = value;
        }
    }

    public readonly bool canMoveSelector;
    public readonly bool requiresTargeting;

    public readonly SelectorTemplate rangeTemplate;

    protected Selector _Selector;
    public virtual Selector selector
    {
        get
        {
            if(_Selector == null)
            {
                _Selector = SelectorFactory.buildByTemplate(rangeTemplate);
            }

            return _Selector;
        }
    }

    public void resetSelector() { _Selector = null; }

    public SelectorLogicModule clone(CombatAction combatAction)
    {
        SelectorLogicModule logicModule = MemberwiseClone() as SelectorLogicModule;

        logicModule.combatAction = combatAction;

        if(_Selector != null)
        {
            logicModule._Selector = _Selector.clone();
        }

        return logicModule;
    }
}

public class AllyTargetingSelectorLogicModule : SelectorLogicModule
{
    public AllyTargetingSelectorLogicModule(SelectorTemplate rangeTemplate,
                                            bool canMoveSelector = true
                                            ):
    base(rangeTemplate,
        canMoveSelector: canMoveSelector,
        requiresTargeting: true)
    {
    }

    public override Selector selector
    {
        get
        {
            if(_Selector == null && 
                combatAction.actorStats != null && 
                CombatStateManager.inCombat)
            {
                _Selector = SelectorFactory.buildByTemplate(rangeTemplate);
                _Selector.setToLocation(combatAction.actorStats.positions[0]);
            }

            return _Selector;
        }
    }
}

public class SelfTargetingSelectorLogicModule : AllyTargetingSelectorLogicModule 
{
    public SelfTargetingSelectorLogicModule(SelectorTemplate rangeTemplate
                                            ):
    base(rangeTemplate,
        canMoveSelector: false)
    {
    }
}

public class UseFirstCombatActionSelectorLogicModule : SelectorLogicModule
{
    public UseFirstCombatActionSelectorLogicModule(SelectorTemplate rangeTemplate):
    base(rangeTemplate,
        canMoveSelector: false,
        requiresTargeting: false)
    {
    }

    public override Selector selector
    {
        get
        {
            if(_Selector == null)
            {
                CombatAction current = combatAction;

                while(current.previousAction != null)
                {
                    current = current.previousAction;
                }

                _Selector = current.selector;
            }

            return _Selector;
        }
    }
}

