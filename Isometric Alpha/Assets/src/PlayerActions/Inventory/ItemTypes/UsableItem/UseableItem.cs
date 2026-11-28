using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public delegate void PlaySFXLogic();

[System.Serializable]
public abstract class UsableItem : Item, IJSONConvertable
{
    public const string typeName = "Use";

    private string useDescription;
    private IconType icon;

    protected PlaySFXLogic OOCOnUseSFX;

    public UsableItem(ItemListID listID, string key, string loreDescription, string useDescription, string subtype, IconType icon, int worth, PlaySFXLogic OOCOnUseSFX = null) : 
    base(listID, key, loreDescription, typeName, subtype, worth)
    {
        this.useDescription = useDescription;
        this.icon = icon;

        this.OOCOnUseSFX = OOCOnUseSFX;
    }

    public UsableItem(ItemListID listID, string key, string loreDescription, string useDescription, string subtype, IconType icon, int worth, int quantity, PlaySFXLogic OOCOnUseSFX = null) : 
    base(listID, key, loreDescription, Constants.zeroRating, Constants.zeroRating, typeName, subtype, worth, quantity)
    {
        this.useDescription = useDescription;
        this.icon = icon;

        this.OOCOnUseSFX = OOCOnUseSFX;
    }

    public virtual void PlaySFXLogic()
    {
        if(CombatStateManager.inCombat)
        {
            return;
        }

        OOCOnUseSFX();
    }

    public override string getCritFormula()
    {
        return Constants.zeroRating;
    }

    public virtual int getAmountToHeal()
    {
        return -1;
    }

    public override bool usableOnParty()
    {
        return true;
    }

    public virtual IconType getIcon()
    {
        return icon;
    }

    public virtual SelectorTemplate getRangeTemplate()
    {
        return SelectorTemplate.Single;
    }

    public virtual string getRangeTitle()
	{
		return getRangeTemplate().ToFriendlyString();
	}

    public abstract void use(Stats target);

    public virtual string getUseDescription()
    {
        return useDescription + " " + getUseDescriptionAdditions();
    }

    private string getUseDescriptionAdditions()
    {
        string[] useDescriptionAdditions = new string[] { "", "", "" };

        if (usableInCombat() && usableOutOfCombat())
        {
            useDescriptionAdditions[0] = "Usable in/out of combat. ";
        }
        else if (usableInCombat())
        {
            useDescriptionAdditions[0] = "Only usable in combat. ";
        }
        else if (usableOutOfCombat())
        {
            useDescriptionAdditions[0] = "Only usable outside of combat. ";
        }
        else
        {
            useDescriptionAdditions[0] = "";
        }

        if (usableInCombat() && useRequiresAnAction())
        {
            useDescriptionAdditions[1] = "<b>Requires an action.</b> ";
        }
        else if (usableInCombat() && !useRequiresAnAction())
        {
            useDescriptionAdditions[1] = "<b>Does not require an action.</b> ";
        }
        else
        {
            useDescriptionAdditions[1] = "";
        }

        if (infiniteUses())
        {
            useDescriptionAdditions[2] = "Does not deteriorate after use. ";
        }
        else
        {
            useDescriptionAdditions[2] = "";
        }

        return useDescriptionAdditions[0] + useDescriptionAdditions[1] + useDescriptionAdditions[2];
    }

    public override CombatAction getCombatAction(AllyStats stats)
    {
        return new ItemCombatAction(stats, this);
    }

    public override void describeSelfFull(DescriptionPanel panel)
    {
        base.describeSelfFull(panel);

        DescriptionPanel.setText(panel.useDescriptionText, getUseDescription());

        DescriptionPanel.setImageColor(panel.iconBackgroundPanel, Color.black);
        DescriptionPanel.setImage(panel.iconPanel, IconSpriteList.getSprite(getIcon()));
    }

    public override IconType getTypeIcon()
    {
        return IconType.UsableItem;
    }

    //IBuildableWithBlocks methods
    public override List<DescriptionPanelBuildingBlock> getDescriptionBuildingBlocks()
    {
        List<DescriptionPanelBuildingBlock> buildingBlocks = new List<DescriptionPanelBuildingBlock>();

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getNameBlock(displayName));

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getAmountBlock(getQuantityForDisplay()));
        buildingBlocks.Add(DescriptionPanelBuildingBlock.getWorthBlock(getWorthForDisplay()));

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getDescriptionBlock(getUseDescription()));
        buildingBlocks.Add(DescriptionPanelBuildingBlock.getDescriptionBlock(getLoreDescription()));

        if (getIcon() != IconType.NoIcon && getIcon() != getTypeIcon())
        {
            buildingBlocks.Add(new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Icon, icon: getIcon()));
        }

        buildingBlocks.Add(new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Icon, icon: getTypeIcon()));

        return buildingBlocks;
    }

    public override bool fitsUseCriteria(Stats target)
    {
        return true;
    }
}
