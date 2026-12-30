using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;

[System.Serializable]
public abstract class Armor : EquippableItem, IJSONConvertable
{
	public const string subtypeName = "Armor";

	public const int trinketBaseWorthWithoutArmor = 75;

	public const int offHandSlotIndex = 0;  
	public const int headSlotIndex = 1;     
	public const int bodySlotIndex = 2;     
	public const int handsSlotIndex = 3;
	public const int feetSlotIndex = 4;
	public const int trinketSlotIndex = 5;

	private const double maximumArmorDamageReduction = 99.0;
    protected readonly static Stats worthStatsSource = new AllyStats("Worth Stats Calc", Constants.sizeFour, Constants.sizeFour, Constants.sizeFour, Constants.sizeFour);

    private int armorTier;
    private int slotID;

	public Armor(ItemListID listID, 
                    string key, 
                    string loreDescription, 
                    int slotID, 
                    int armorTier, 
                    string damageFormula = Constants.zeroRating, 
                    string critFormula = Constants.zeroRating,
                    BodyType bodyType = BodyType.LovashiArmor,
                    MaterialType materialType = MaterialType.Bronze,
                    CloakType cloakType = CloakType.None,
                    MaterialType secondaryArmorMaterial = MaterialType.Bronze) :
    base(listID, key, loreDescription, damageFormula, critFormula, subtypeName, materialType: materialType, secondaryArmorMaterial: secondaryArmorMaterial)
    {
        this.slotID = slotID;
        this.armorTier = armorTier;
        this._Worth = calculateWorth(DamageCalculator.calculateFormula(getArmorFormula(), worthStatsSource), slotID);

        this.bodyType = bodyType;
        this.cloakType = cloakType;
    }

    public override IconType getIcon()
    {
        return getSlotIcon();
    }

	protected static int calculateWorth(int armorRating, int slotID)
	{
		if (slotID == trinketSlotIndex && armorRating * 2 <= trinketBaseWorthWithoutArmor)
		{
			return trinketBaseWorthWithoutArmor;
		}

		return (armorRating * 2);
	}

	public static double getDamageReduction(int armorRating)
	{
        if(armorRating < 0)
        {
            armorRating = 0;
        }

		double damageReduction = (double) armorRating;

		if (damageReduction > maximumArmorDamageReduction)
		{
			damageReduction = maximumArmorDamageReduction;
		}

		return (damageReduction / 100.0);
	}

    public int getTier()
    {
        return armorTier;
    }
    
    public override string getBonusWoundResistanceFormula()
    {
        string resistanceFormula = base.getBonusWoundResistanceFormula();

        if(resistanceFormula.Equals(Constants.zeroRating) && (getSlotID() != headSlotIndex || getSlotID() == offHandSlotIndex))
        {
            return (Constants.resistanceBonusPerTier*getTier()) + "";
        } else
        {
            return resistanceFormula;
        }
    }
     public override string getBonusMentalResistanceFormula()
    {
        string resistanceFormula = base.getBonusMentalResistanceFormula();

        if(resistanceFormula.Equals(Constants.zeroRating) && (getSlotID() == headSlotIndex || getSlotID() == offHandSlotIndex))
        {
            return (Constants.resistanceBonusPerTier*getTier()) + "";
        } else
        {
            return resistanceFormula;
        }
    }

    public override string getInvulnerableFormula()
    {
        if(!base.getInvulnerableFormula().Equals(Constants.zeroRating))
        {
            return base.getInvulnerableFormula();
        }

        int slotMod;

        switch(getSlotID())
        {
            case offHandSlotIndex:
                slotMod = 2;
                break;
            case trinketSlotIndex:
                slotMod = 0;
                break; 
            default:
                slotMod = 1;
                break;
        }

        return ((getTier() + 1)*slotMod).ToString();
    }

	public override void describeSelfFull(DescriptionPanel panel)
	{
		base.describeSelfFull(panel);

        DescriptionPanel.setText(panel.armorRatingText, getArmorRating() + "%");
        DescriptionPanel.setText(panel.invulnerabilityText, getInvulnerabilityForDisplay());
        DescriptionPanel.setText(panel.slotText, getSlotIDForDisplay());
        DescriptionPanel.setImage(panel.typeIconPanel, IconSpriteList.getSprite(getTypeIcon()));
        DescriptionPanel.setImage(panel.iconPanel, IconSpriteList.getSprite(getIcon()));
        DescriptionPanel.setImageColor(panel.typeIconBackgroundPanel, getTypeIconBackgroundColor());
	}

	public override IconType getTypeIcon()
	{
		return getSlotIcon();
	}

	public override IconType getSlotIcon()
	{
        return getSlotIcon(getSlotID());
	}

    public override int getSlotID()
    {
        return slotID;
    }
    
    public static IconType getSlotIcon(int slotIndex)
	{
		switch (slotIndex)
		{
			case offHandSlotIndex:
				return IconType.OffHandSlot;

			case headSlotIndex:
				return IconType.HeadSlot;

			case bodySlotIndex:
				return IconType.BodySlot;

			case handsSlotIndex:
				return IconType.HandsSlot;

			case feetSlotIndex:
				return IconType.FeetSlot;

			case trinketSlotIndex:
				return IconType.TrinketSlot;

			default:
				throw new IOException("Unexpected slotID: " + slotIndex);
		}
	}

	//IBuildableWithBlocks methods
    public override List<DescriptionPanelBuildingBlock> getDescriptionBuildingBlocks()
    {
        List<DescriptionPanelBuildingBlock> buildingBlocks = new List<DescriptionPanelBuildingBlock>();

        buildingBlocks.AddRange(getStatBoostDescriptionBuildingBlocks(getStatSource(), this));
        
        buildingBlocks.AddRange(base.getDescriptionBuildingBlocks());

        return buildingBlocks;
    }
}
