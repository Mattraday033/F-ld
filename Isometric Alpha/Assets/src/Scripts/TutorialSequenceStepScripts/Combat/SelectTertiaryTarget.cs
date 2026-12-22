using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SelectTertiaryTarget : TutorialSequenceStepScript
{
    public override void runScript(GameObject target = null)
    {
        Selector currentSelector = SelectorManager.currentSelector;
        CombatAction loadedCombatAction = AbilityMenuManager.getInstance().getCurrentlySelectedAction();


        // loadedCombatAction.setTertiaryCoords(currentSelector.getCoords());

        currentSelector.setToColor();

        // SelectorManager.getInstance().finishChoosingTertiary(loadedCombatAction);

        PlayerStateManager.setCurrentActivity(CurrentActivity.InTutorialSequence);
    }
}
