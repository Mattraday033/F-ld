using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


//targets comes from Selector.getAllUniqueTargets(), so it has no nulls and is empty when the selector covers no combatants
public delegate bool SelectorAssessmentLogic(List<Combatant> targets);

public static class SelectorAssessmentLogicList
{
    public readonly static SelectorAssessmentLogic spaceEmpty = (targets) =>
    {
        return logResult(nameof(spaceEmpty), targets, targets.Count == 0);
    };

    public readonly static SelectorAssessmentLogic spaceFull = (targets) =>
    {
        return logResult(nameof(spaceFull), targets, targets.Count > 0);
    };

    public readonly static SelectorAssessmentLogic placeHolder = (targets) =>
    {
        return true;
    };

    public readonly static SelectorAssessmentLogic isAlive = (targets) =>
    {
        return logResult(nameof(isAlive), targets, targets.Any(t => t.stats.isAlive));
    };

    public readonly static SelectorAssessmentLogic isDead = (targets) =>
    {
        return logResult(nameof(isDead), targets, targets.Any(t => t.stats.isDead));
    };

    public readonly static SelectorAssessmentLogic isAlly = (targets) =>
    {
        return logResult(nameof(isAlly), targets, targets.Any(t => CombatGrid.positionIsOnAlliedSide(t.stats.positions[0])));
    };

    public readonly static SelectorAssessmentLogic isEnemy = (targets) =>
    {
        return logResult(nameof(isEnemy), targets, targets.Any(t => CombatGrid.positionIsOnEnemySide(t.stats.positions[0])));
    };

    #region Target conditionals

    public readonly static SelectorAssessmentLogic canBeMoved = (targets) =>
    {
        return logResult(nameof(canBeMoved), targets, targets.Any(target => !target.stats.isImmobile && !Helpers.hasQuality<Trait>(target.stats.traitContainer, t => t.isImmobile())));
    };

    public readonly static SelectorAssessmentLogic isMandatoryTarget = (targets) =>
    {
        return logResult(nameof(isMandatoryTarget), targets, targets.Any(t => t.stats.isMandatoryTarget && !RepositionChainLookup.isQueuedToMove(t.stats)));
    };

    #endregion

    #region Action conditionals (ignore targets)

    public readonly static SelectorAssessmentLogic actionMovesTarget = (targets) =>
    {
        return logResult(nameof(actionMovesTarget), targets, loadedCombatAction.movesTarget);
    };

    public readonly static SelectorAssessmentLogic actionTargetsOnlyEmptySpace = (targets) =>
    {
        return logResult(nameof(actionTargetsOnlyEmptySpace), targets, loadedCombatAction.targetsOnlyEmptySpace);
    };

    public readonly static SelectorAssessmentLogic actionTargetMustBeDead = (targets) =>
    {
        return logResult(nameof(actionTargetMustBeDead), targets, loadedCombatAction.targetMustBeDead);
    };

    public readonly static SelectorAssessmentLogic actionTargetsAllySection = (targets) =>
    {
        return logResult(nameof(actionTargetsAllySection), targets, loadedCombatAction.targetsAllySection);
    };

    public readonly static SelectorAssessmentLogic actionIsSelfTargeting = (targets) =>
    {
        return logResult(nameof(actionIsSelfTargeting), targets, loadedCombatAction.selfTargeting);
    };

    public readonly static SelectorAssessmentLogic actionRequiresTertiaryCoords = (targets) =>
    {
        return logResult(nameof(actionRequiresTertiaryCoords), targets, loadedCombatAction.requiresTertiaryCoords);
    };

    public readonly static SelectorAssessmentLogic actionRequiresAnAction = (targets) =>
    {
        return logResult(nameof(actionRequiresAnAction), targets, loadedCombatAction.requiresAnAction);
    };

    public readonly static SelectorAssessmentLogic actionHasPositionedActor = (targets) =>
    {
        return logResult(nameof(actionHasPositionedActor), targets, loadedCombatAction.hasAssignedActor(out Stats actor) && actor.positions.Count > 0);
    };

    public readonly static SelectorAssessmentLogic actionResetsCoordsWhenChoosingTertiary = (targets) =>
    {
        return logResult(nameof(actionResetsCoordsWhenChoosingTertiary), targets, loadedCombatAction.resetCoordsWhenChoosingTertiary);
    };

    public readonly static SelectorAssessmentLogic actionTertiaryCoordsRequiresEmptySpace = (targets) =>
    {
        return logResult(nameof(actionTertiaryCoordsRequiresEmptySpace), targets, loadedCombatAction.tertiaryCoordsRequiresEmptySpace());
    };

    #endregion

    #region Combat state conditionals (ignore targets)

    public readonly static SelectorAssessmentLogic selectorManagerIsMissing = (targets) =>
    {
        return logResult(nameof(selectorManagerIsMissing), targets, SelectorManager.getInstance() == null);
    };

    public readonly static SelectorAssessmentLogic selectorIsMoving = (targets) =>
    {
        return logResult(nameof(selectorIsMoving), targets, SelectorManager.isMoving);
    };

    public readonly static SelectorAssessmentLogic findingEmptySpaceForReposition = (targets) =>
    {
        return logResult(nameof(findingEmptySpaceForReposition), targets, CombatStateManager.findingEmptySpaceForReposition());
    };

    public readonly static SelectorAssessmentLogic enemyHasMandatoryTarget = (targets) =>
    {
        return logResult(nameof(enemyHasMandatoryTarget), targets, CombatGrid.enemyHasMandatoryTarget(out Stats mandatoryTarget));
    };

    public readonly static SelectorAssessmentLogic combatantExistsAtSelectorCoords = (targets) =>
    {
        return logResult(nameof(combatantExistsAtSelectorCoords), targets, CombatGrid.combatantExistsAtCoords(SelectorManager.getCurrentSelectorCoords()));
    };

    #endregion

    //the same action SelectorManager.handleChoosingLocation() loads
    private static CombatAction loadedCombatAction => CombatStateManager.findingEmptySpaceForReposition()
                                                        ? RepositionManager.currentSingleTargetRepositionCombatAction
                                                        : SelectorManager.getActionBeingTargeted();

    private static bool logResult(string logicName, List<Combatant> targets, bool result)
    {        
        return result;

        string targetDescription = "empty space";

        if(targets.Count > 0)
        {
            targetDescription = string.Join("; ", targets.Select(t => t.stats.uniqueName + " at " + string.Join(", ", t.stats.positions)));
        }

        Debug.LogError("SelectorAssessmentLogic " + logicName + " returned " + result + " for targets: " + targetDescription);

        return result;
    }
}
