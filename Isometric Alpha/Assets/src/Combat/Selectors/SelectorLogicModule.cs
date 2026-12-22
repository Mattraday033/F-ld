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
    #region Variables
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

    public readonly bool requiresTargeting;
    public readonly bool canMoveSelector;
    
    public readonly bool targetsOnlyEmptySpace;
    public readonly bool targetMustBeDead;

    public readonly bool targetsOnlyAlliedSection;

    protected readonly SelectorTemplate _RangeTemplate;
    public virtual SelectorTemplate rangeTemplate
    {
        get
        {
            return _RangeTemplate;
        }
    }
    public virtual GridCoords selectorStartingCoords => selector.startingCoords;

    #endregion

    public SelectorLogicModule(SelectorTemplate rangeTemplate,
                                    bool canMoveSelector = true,
                                    bool requiresTargeting = true,
                                    bool targetsOnlyEmptySpace = false,
                                    bool targetsOnlyAlliedSection = false)
    {
        this._RangeTemplate = rangeTemplate;

        this.canMoveSelector = canMoveSelector;
        this.requiresTargeting = requiresTargeting;
        this.targetsOnlyEmptySpace = targetsOnlyEmptySpace;
        this.targetsOnlyAlliedSection = targetsOnlyAlliedSection;
        
    }

    public bool hasValidSelector()
    {
        if(_Selector == null)
        {
            return false;
        }

        List<SelectorAssessmentLogic> selectorAssessmentLogics = new List<SelectorAssessmentLogic>();

        if(targetsOnlyEmptySpace)
        {
            selectorAssessmentLogics.Add(SelectorAssessmentLogicList.spaceEmpty);
        } else
        {
            // selectorAssessmentLogics.Add(healsTarget ? SelectorAssessmentLogicList.isAlly : SelectorAssessmentLogicList.isEnemy);
            selectorAssessmentLogics.Add(targetMustBeDead ? SelectorAssessmentLogicList.isDead : SelectorAssessmentLogicList.isAlive);
            selectorAssessmentLogics.Add(combatAction.movesTarget ? SelectorAssessmentLogicList.canBeMoved : SelectorAssessmentLogicList.spaceFull);
        }

        List<Combatant> combatants = selector.getAllUniqueTargets();
        foreach(SelectorAssessmentLogic assessment in selectorAssessmentLogics)
        {
            if(!assessment(combatants))
            {
                return false;
            }
        }

        return true;
    } 

    protected Selector _Selector;
    public virtual Selector selector
    {
        get
        {
            if(_Selector == null)
            {
                _Selector = SelectorFactory.buildByTemplate(rangeTemplate);
                _Selector.setToLocation(selectorStartingCoords);
            }

            return _Selector;
        } 
        set
        {
            _Selector = value;
        }
    }

    public void resetSelector() { _Selector = null; }

    public SelectorLogicModule clone(CombatAction combatAction, Selector newSelector = null)
    {
        SelectorLogicModule logicModule = MemberwiseClone() as SelectorLogicModule;

        logicModule.combatAction = combatAction;

        if(newSelector != null)
        {
            logicModule._Selector = newSelector;
        } else if(_Selector != null)
        {
            logicModule._Selector = _Selector.clone();
        }

        return logicModule;
    }
}

public class EmptySpaceSelectorLogicModule : SelectorLogicModule
{
    public EmptySpaceSelectorLogicModule(SelectorTemplate rangeTemplate = SelectorTemplate.Single) : 
    base(rangeTemplate: rangeTemplate,
        targetsOnlyEmptySpace: true)
    {
        
    }

    public override GridCoords selectorStartingCoords => combatAction.previousAction != null ? combatAction.previousAction.selector.getCoords() : base.selector.startingCoords;
}

public class AllyTargetingSelectorLogicModule : SelectorLogicModule
{
    public AllyTargetingSelectorLogicModule(SelectorTemplate rangeTemplate = SelectorTemplate.Single,
                                            bool canMoveSelector = true,
                                            bool requiresTargeting = true
                                            ):
    base(rangeTemplate,
        canMoveSelector: canMoveSelector,
        requiresTargeting: requiresTargeting,
        targetsOnlyAlliedSection: true)
    {
    }


    //centred on the actor, then kept inside the actor's half of the grid. Selector.getAllSelectorCoords only keeps the cells in the
    //same half as the selector's top-left corner, so a box over the dividing line would lose the actor's own cells
    public override GridCoords selectorStartingCoords
    {
        get
        {
            Stats actor = combatAction?.actorStats;

            if(actor == null || actor.positions.Count == 0)
            {
                return base.selectorStartingCoords;
            }

            //only its size is read, so a fresh copy of the template will do while this module has no selector yet
            Selector sizeSource = _Selector ?? SelectorFactory.buildByTemplate(rangeTemplate);
            int selectorHeight = sizeSource.lowerBounds - sizeSource.upperBounds + 1;
            int selectorWidth = sizeSource.rightBounds - sizeSource.leftBounds + 1;

            //the actor's whole footprint, so a multi-tile actor is centred too. Integer division leaves an even-sized box
            //one cell further down and right
            int actorTop = actor.positions.Min(p => p.row);
            int actorLeft = actor.positions.Min(p => p.col);
            int actorHeight = actor.positions.Max(p => p.row) - actorTop + 1;
            int actorWidth = actor.positions.Max(p => p.col) - actorLeft + 1;

            int row = actorTop + (actorHeight - selectorHeight) / 2;
            int col = actorLeft + (actorWidth - selectorWidth) / 2;

            bool alliedSide = CombatGrid.positionIsOnAlliedSide(actor.positions[0]);
            int sectionTop = alliedSide ? CombatGrid.allyRowUpperBounds : CombatGrid.enemyRowUpperBounds;
            int sectionBottom = alliedSide ? CombatGrid.allyRowLowerBounds : CombatGrid.enemyRowLowerBounds;

            return new GridCoords(row, col);
        }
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
                _Selector.setToLocation(selectorStartingCoords);

                if(combatAction.actorStats.isAlly)
                {
                    _Selector.visibleSection = CombatGridSection.AllySide;
                } else
                {
                    _Selector.visibleSection = CombatGridSection.EnemySide;
                }
            }

            return _Selector;
        }
    }
}

public class SelfTargetingSelectorLogicModule : AllyTargetingSelectorLogicModule 
{
    public SelfTargetingSelectorLogicModule(SelectorTemplate rangeTemplate,
                                            bool requiresTargeting = true):
    base(rangeTemplate,
        requiresTargeting: requiresTargeting,
        canMoveSelector: false)
    {
    }
}

public class UseFirstCombatActionSelectorLogicModule : SelectorLogicModule
{
    public UseFirstCombatActionSelectorLogicModule(SelectorTemplate rangeTemplate = SelectorTemplate.Generated):
    base(rangeTemplate,
        canMoveSelector: false,
        requiresTargeting: false)
    {
    }

    public override SelectorTemplate rangeTemplate => _RangeTemplate == SelectorTemplate.Generated ? combatAction.firstAction.rangeTemplate : base.rangeTemplate;

    public override Selector selector
    {
        get
        {
            if(_Selector == null)
            {
                _Selector = combatAction.firstAction.selector;
            }

            return _Selector;
        }
    }
}

