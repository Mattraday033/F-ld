using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class EquippedPassive : Ability
{
	private const int mustBeUnique = 1;
	private const int noCooldown = 1;
	private const string personalRangeTitle = "Personal";

	private List<Trait> relatedTraits = new List<Trait>();
	public override List<Trait> nonAppliedRelatedTraits => relatedTraits;
	public override Trait appliedTraitForDescription => null;

	public override bool unactivatable => true;
	public override bool autoApply => true;
	public override bool canBePlacedInPassiveSlot => true;

	public override string type => "Equipped Passive";
	public override string displayType => CombatActionList.equippedPassiveActionTypeName;
	public override string rangeTitle => personalRangeTitle;
    public override string useDescription
    {
        get
        {
            if(appliedTrait == null)
            {
                Debug.LogError("Null applied Trait in Equipped Passive: " + uniqueName);
            }

            return "Applies the " + appliedTrait.displayName + " Trait at the start of Combat to whoever equips this Ability to their Action Wheel.";
        }
    }

	public EquippedPassive(CombatActionSettings settings) :
	base(settings)
	{

	}

	public override void applySettings(CombatActionSettings settings)
	{
		if (settings.appliedTrait != null)
		{
			settings.descriptionParams = DescriptionParams.build(settings.appliedTrait.displayName, settings.appliedTrait.getIcon(), useDescription: settings.appliedTrait.getDescription());
			settings.frequencyParams = FrequencyParams.build(mustBeUnique, noCooldown);
		}

		if (settings.relatedTraits != null)
		{
			relatedTraits.AddRange(settings.relatedTraits);
		}

		base.applySettings(settings);
	}

	//IDescribableInBlocks methods
	public override List<DescriptionPanelBuildingBlock> getDescriptionBuildingBlocks()
	{
		List<DescriptionPanelBuildingBlock> buildingBlocks = new List<DescriptionPanelBuildingBlock>();

		buildingBlocks.Add(DescriptionPanelBuildingBlock.getNameBlock(displayName));

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getActionTypeBlock(type, HoverMessageList.actionTypePrefix + type));

		buildingBlocks.Add(DescriptionPanelBuildingBlock.getDescriptionBlock(useDescription));

		buildingBlocks.Add(new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Icon, icon: icon));

        buildingBlocks.AddRange(getStatBoostDescriptionBuildingBlocks(getStatSource(), this));

		return buildingBlocks;
	}

    public override List<IDescribable> getRelatedDescribables()
    {
        List<IDescribable> relatedDescribables = base.getRelatedDescribables();

        if(appliedTrait != null)
        {
            relatedDescribables.Add(appliedTrait);
        }

        return relatedDescribables;
    }
}
