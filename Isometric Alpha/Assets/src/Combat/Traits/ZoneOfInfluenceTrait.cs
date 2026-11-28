using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZoneOfInfluenceTrait : Trait
{
	
    public const string zoiTraitName = "'s Influence";
    private const string zoiTraitDescription = "This Character's Zone of Influence provides no benefits... yet.";


	public ZoneOfInfluenceTrait(AllyStats zoneOwner): 
    base(zoneOwner.nameWithoutPlayerMarker + zoiTraitName, TraitType.Influence, icon: IconType.ZOIIcon)
    {
        traitApplier = zoneOwner;
    }
	
    public override string getDescription()
    {
        switch (traitApplier.uniqueName)
        {
            case NPCNameList.thatch:
                return "Allies in this Party Member's Zone of Influence gain extra Armor.";
            case NPCNameList.carter:
                return "Allies in this Party Member's Zone of Influence gain extra Damage during a Surprise Round.";
            case NPCNameList.nandor:
                return "Allies in this Party Member's Zone of Influence gain extra Mental Resistance.";
            case NPCNameList.weft:
                return "Allies in this Party Member's Zone of Influence gain extra Healing.";
            case NPCNameList.gaspar:
                return "Allies in this Party Member's Zone of Influence gain extra Wound Resistance.";
            default:
                return zoiTraitDescription;
        }
    }

	public override bool fromZoneOfInfluence()
	{
		return true;
	}

    public override IconType getIcon()
    {
        string companionName = uniqueName.Replace(zoiTraitName, "");

        switch(companionName)
        {
            case NPCNameList.thatch:
                return IconType.ThatchZOIIcon;
            case NPCNameList.nandor:
                return IconType.NandorZOIIcon;
            case NPCNameList.carter:
                return IconType.CarterZOIIcon;
            case NPCNameList.gaspar:
                return IconType.GasparZOIIcon;
            case NPCNameList.weft:
                return IconType.WeftZOIIcon;
            default:
                return base.getIcon();
        }
    }

    public override List<DescriptionPanelBuildingBlock> getDescriptionBuildingBlocks()
    {
        List<DescriptionPanelBuildingBlock> buildingBlocks = base.getDescriptionBuildingBlocks();

        buildingBlocks.Add(new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Icon, icon: IconType.ZoneofInfluence));

        return buildingBlocks;
    }
}
