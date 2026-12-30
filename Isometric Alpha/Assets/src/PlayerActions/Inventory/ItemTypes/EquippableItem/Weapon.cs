using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;

[System.Serializable]
public class Weapon : EquippableItem, IJSONConvertable
{
	public const string subtypeName = "Weapon";
	public const int mainHandSlotIndex = 6;

    private SelectorTemplate rangeTemplate;
    private IconType icon;
    private bool isTwoHanded;
    private EffectAnimationType effectAnimationType;

    public readonly SelectorLogicModule selectorLogicModule;

    public Trait traitToApply;

	public Weapon(ItemListID listId, 
                    string key, 
                    string loreDescription, 
                    string damageFormula, 
                    string critFormula, 
                    IconType icon, 
                    SelectorTemplate rangeTemplate, 
                    int worth, 
                    bool isTwoHanded, 
                    EffectAnimationType effectAnimationType = EffectAnimationType.Slash,
                    Trait traitToApply = null,
                    WeaponAppearanceType weaponAppearanceType = WeaponAppearanceType.Unarmed,
                    MaterialType materialType = MaterialType.Bronze) :
    base(listId, key, loreDescription, damageFormula, critFormula, subtypeName, worth, materialType)
	{
		this.isTwoHanded = isTwoHanded;
		this.icon = icon;
		this.rangeTemplate = rangeTemplate;
        this.effectAnimationType = effectAnimationType;
        this.traitToApply = traitToApply;

        this.weaponAppearanceType = weaponAppearanceType;

        this.selectorLogicModule = new SelectorLogicModule(rangeTemplate);
	}

	public override string convertToJson()
	{
        if(quantity <= 0)
        {
            Debug.LogError("Quantiy = " + quantity);
        }

		return "{\"listIndex\":\"" + listID.listIndex + "\"," +
				"\"itemIndex\":\"" + listID.itemIndex + "\"," +
				"\"quantity\":\"" + quantity + "\"" +
				"}";

	}

    public override int getSlotID()
    {
        return mainHandSlotIndex;
    }

	public bool getIsTwoHanded()
	{
		return isTwoHanded;
	}

	public override IconType getIcon()
	{
		return icon;
	}

	public string getRange()
	{
		return getRangeTemplate().ToFriendlyString();
	}

	public SelectorTemplate getRangeTemplate()
	{
		return rangeTemplate;
	}

	public override bool removeFromInventoryWhenCreatingCombatAction()
	{
		return true;
	}

	public override bool isUnequippable()
	{
		return true;
	}

    public override Trait getAppliedTrait()
    {
        if(traitToApply == null)
        {
            return null;
        }

        Trait traitClone = traitToApply.clone();

        return traitClone;
    }

	public override CombatAction getCombatAction(AllyStats stats)
	{
		return new Attack(stats, this);
	}

	public override EffectAnimationType getEffectAnimationType()
	{
		return effectAnimationType;
	}

	public override void describeSelfFull(DescriptionPanel panel)
	{
		base.describeSelfFull(panel);

		DescriptionPanel.setText(panel.slotText, getSlotIDForDisplay());

		if (!CombatStateManager.inCombat) //will use the Attack class damage/crit display methods in combat
		{
			DescriptionPanel.setText(panel.damageText, getDamageTotalForDisplay());
			DescriptionPanel.setText(panel.critRatingText, getCritTotalForDisplay());
		}

		DescriptionPanel.setText(panel.rangeText, getRange());
		DescriptionPanel.setImage(panel.iconPanel, IconSpriteList.getSprite(getIcon()));
	}

	public override void describeSelfRow(DescriptionPanel panel)
	{
		base.describeSelfRow(panel);

		DescriptionPanel.setText(panel.slotText, getSlotIDForDisplay());
		DescriptionPanel.setText(panel.damageText, getDamageFormulaTotal());
		DescriptionPanel.setText(panel.critRatingText, getCritTotalForDisplay());

		DescriptionPanel.setImage(panel.iconPanel, IconSpriteList.getSprite(getIcon()));

	}

	public override IconType getTypeIcon()
	{
        if (isTwoHanded)
        {
            return IconType.TwoHanded;
        }
        else
        {
            return IconType.OneHanded;
        }
	}

	public override IconType getSlotIcon()
	{
        return IconType.MainHandSlot;
	}

    public override string getBonusDamageFormula()
    {
        return DamageCalculator.calculateBonusDamage(getDamageFormula()).ToString();
    }

	//IBuildableWithBlocks methods

    public override List<DescriptionPanelBuildingBlock> getDescriptionBuildingBlocks()
    {
        List<DescriptionPanelBuildingBlock> buildingBlocks = new List<DescriptionPanelBuildingBlock>();

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getNameBlock(displayName));

        buildingBlocks.AddRange(getStatBoostDescriptionBuildingBlocks(getStatSource(), this));

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getRangeBlock(getRange()));

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getWorthBlock(getWorthForDisplay()));

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getDescriptionBlock(getLoreDescription()));

        buildingBlocks.Add(new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Icon, icon: getIcon()));

        buildingBlocks.Add(new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Icon, icon: getSlotIcon()));
        
        buildingBlocks.Add(new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Icon, icon: getTypeIcon()));

        if (appliesStanceStacks())
        {
            buildingBlocks.Add(new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Icon, icon: IconType.StanceWeapon));
        }

        return buildingBlocks;
    }
}
