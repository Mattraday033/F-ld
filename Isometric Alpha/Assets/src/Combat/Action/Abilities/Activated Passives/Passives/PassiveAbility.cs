using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassiveAbility : EquippedPassive //passives are (currently) mostly used to explain to the player some mechanic that happens naturally,
{                                              //like regeneration

    public override bool canBePlacedInActionSlot => false;

    //EquippedPassive describes its applied trait, which a passive doesn't have
    public override string useDescription => _UseDescription;

    public override int maximumSlots => CombatActionList.zeroSlotMax;

    public PassiveAbility(CombatActionSettings settings) :
    base(settings)
    {

    }

    //the trait only supplies the name, icon and description. It isn't applied by the passive
    public PassiveAbility(string key, Trait trait, RequirementParams requirementParams = null) :
    base(CombatActionSettings.build(key,
                                    DescriptionParams.build(name: trait.displayName,
                                                            icon: trait.getIcon(),
                                                            useDescription: trait.getDescription()),

                                    frequencyParams: FrequencyParams.build(maximumSlots: CombatActionList.zeroSlotMax,
                                                                            maximumCooldown: CombatActionList.noCooldown),

                                    requirementParams: requirementParams))
    {

    }

    #region IDescribable
    public override bool ineligible => true;   
    public override void addSlotsTextToRow(DescriptionPanel panel)
    {
        DescriptionPanel.setText(panel.slotsUsedText, "Passive");
    }
    #endregion
    
    #region ISortable
    public override string displayType => CombatActionList.passiveActionTypeName;

    public override string type => displayType;
    #endregion
}
