using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;

public class OffHandWeapon : Armor
{
    private IconType icon;

	public OffHandWeapon(ItemListID listID, string key, string loreDescription, string damageFormula, string critFormula, IconType icon,
                    BodyType bodyType = BodyType.LovashiArmor,
                    CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, offHandSlotIndex, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {
        this.icon = icon;
        _Worth = DamageCalculator.calculateFormula(getDamageFormula(), worthStatsSource);
    }

    public override IconType getIcon()
    {
        return icon;
    }

    public override string getInvulnerableFormula()
    {
        return Constants.zeroRating;
    }

    public override string getBonusDamageFormula()
    {
        return DamageCalculator.calculateBonusDamage(getDamageFormula()).ToString();
    }
    
    public override void describeSelfFull(DescriptionPanel panel)
	{
		base.describeSelfFull(panel);

        DescriptionPanel.setText(panel.damageText, getDamageFormulaTotal());
        DescriptionPanel.setText(panel.critRatingText, getCritTotalForDisplay());
	}

    public override List<DescriptionPanelBuildingBlock> getDescriptionBuildingBlocks()
    {
        List<DescriptionPanelBuildingBlock> buildingBlocks = new List<DescriptionPanelBuildingBlock>();

        buildingBlocks.Add(new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Icon, icon: getIcon()));
        
        buildingBlocks.AddRange(base.getDescriptionBuildingBlocks());

        return buildingBlocks;
    }
}

public class OffHandFist : OffHandWeapon
{
	public OffHandFist(ItemListID listID, string key, string loreDescription, string damageFormula, string critFormula,
                    BodyType bodyType = BodyType.LovashiArmor,
                    CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, damageFormula, critFormula, IconType.FistIcon, bodyType, cloakType: cloakType) 
    {

    }

	public override bool isEquipped(AllyStats target)
	{
		if (target.equippedItems.getOffHand() == null)
		{
			return true;
		}

		return false;
	}

	public override bool isUnequippable()
	{
		return false;
	}
}

public class Shield : Armor
{
    public Shield(ItemListID listID, string key, string loreDescription, int armorTier, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, offHandSlotIndex, armorTier, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }

    public override void describeSelfFull(DescriptionPanel panel)
	{
		base.describeSelfFull(panel);

        DescriptionPanel.setText(panel.damageText, getDamageFormulaTotal());
        DescriptionPanel.setText(panel.critRatingText, getCritTotalForDisplay());
	}

    public override void describeSelfRow(DescriptionPanel panel)
	{
		panel.setObjectBeingDescribed(this);
        
        DescriptionPanel.setText(panel.nameText, displayName);

        DescriptionPanel.setImage(panel.iconPanel, IconSpriteList.getSprite(getSlotIcon()));

        DescriptionPanel.setText(panel.damageText, getDamageFormulaTotal());
        DescriptionPanel.setText(panel.critRatingText, getCritTotalForDisplay());
        DescriptionPanel.setText(panel.amountText, quantity);
        DescriptionPanel.setText(panel.worthText, getWorthForDisplay());

        if(PlayerStateManager.currentActivity == CurrentActivity.InUI && 
            AbilityGridSideTab.getDescribableListType() == DescribableList.AllItems)
        {
            DescriptionPanel.disableText(panel.damageText);
            DescriptionPanel.disableText(panel.critRatingText);
            DescriptionPanel.disableText(panel.armorRatingText);
        }
	}
}

public class TierZeroShield : Shield
{
    public TierZeroShield(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierZeroHelmet : Armor
{
    public TierZeroHelmet(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, headSlotIndex, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierZeroBody : Armor
{
    public TierZeroBody(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, bodySlotIndex, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierZeroHands : Armor
{
    public TierZeroHands(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, handsSlotIndex, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierZeroFeet : Armor
{
    public TierZeroFeet(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, feetSlotIndex, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class Trinket : Armor
{
    public Trinket(ItemListID listID, string key, string loreDescription = Constants.zeroRating, string damageFormula = Constants.zeroRating, 
                                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, trinketSlotIndex, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierOneShield : Shield
{
    public TierOneShield(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierOneHelmet : Armor
{
    public TierOneHelmet(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, headSlotIndex, Constants.tierOne, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierOneBody : Armor
{
    public TierOneBody(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, bodySlotIndex, Constants.tierOne, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierOneHands : Armor
{
    public TierOneHands(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, handsSlotIndex, Constants.tierOne, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierOneFeet : Armor
{
    public TierOneFeet(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, feetSlotIndex, Constants.tierOne, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierTwoShield : Shield
{
    public TierTwoShield(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierTwoHelmet : Armor
{
    public TierTwoHelmet(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, headSlotIndex, Constants.tierTwo, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierTwoBody : Armor
{
    public TierTwoBody(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, bodySlotIndex, Constants.tierTwo, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierTwoHands : Armor
{
    public TierTwoHands(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, handsSlotIndex, Constants.tierTwo, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierTwoFeet : Armor
{
    public TierTwoFeet(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, feetSlotIndex, Constants.tierTwo, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierThreeShield : Shield
{
    public TierThreeShield(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierThreeHelmet : Armor
{
    public TierThreeHelmet(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, headSlotIndex, Constants.tierThree, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierThreeBody : Armor
{
    public TierThreeBody(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, bodySlotIndex, Constants.tierThree, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierThreeHands : Armor
{
    public TierThreeHands(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, handsSlotIndex, Constants.tierThree, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierThreeFeet : Armor
{
    public TierThreeFeet(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, feetSlotIndex, Constants.tierThree, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierFourShield : Shield
{
    public TierFourShield(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, Constants.tierZero, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierFourHelmet : Armor
{
    public TierFourHelmet(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, headSlotIndex, Constants.tierFour, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierFourBody : Armor
{
    public TierFourBody(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, bodySlotIndex, Constants.tierFour, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierFourHands : Armor
{
    public TierFourHands(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, handsSlotIndex, Constants.tierFour, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}

public class TierFourFeet : Armor
{
    public TierFourFeet(ItemListID listID, string key, string loreDescription, string damageFormula = Constants.zeroRating, 
                                                                                                      string critFormula = Constants.zeroRating,
                                                                                                      BodyType bodyType = BodyType.LovashiArmor,
                                                                                                      CloakType cloakType = CloakType.None)  : 
    base(listID, key, loreDescription, feetSlotIndex, Constants.tierFour, damageFormula, critFormula, bodyType, cloakType: cloakType) 
    {

    }
}