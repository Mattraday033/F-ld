using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using System;

public enum MaterialType
{
    Leather,
    Bronze,
    Iron
}

[System.Serializable]
public abstract class EquippableItem : Item, IJSONConvertable
{
    public const string offHandSlotText = "Off Hand";
    public const string headSlotText = "Head";
    public const string bodySlotText = "Body";
    public const string handsSlotText = "Hands";
    public const string feetSlotText = "Feet";
    public const string trinketSlotText = "Trinket";
    public const string mainHandSlotText = "Main Hand";

    public BodyType bodyType { get; protected set; } = BodyType.LovashiArmor;
    public WeaponAppearanceType weaponAppearanceType { get; protected set; } = WeaponAppearanceType.Unarmed;
    public FacialFeatureType facialFeatureType { get; protected set; } = FacialFeatureType.None;
    public HairType hairType { get; protected set; } = HairType.Bald;
    public CloakType cloakType { get; protected set; } = CloakType.None;

    public readonly MaterialType materialType;
    public readonly MaterialType secondaryArmorMaterial;

    public const string typeName = "Equip";

    public EquippableItem(ItemListID listId,
                            string key, 
                            string loreDescription, 
                            string damageFormula, 
                            string critFormula, 
                            string subtype, 
                            int worth = 0,
                            MaterialType materialType = MaterialType.Bronze,
                            MaterialType secondaryArmorMaterial = MaterialType.Bronze) :
    base(listId, key, loreDescription, damageFormula, critFormula, typeName, subtype, worth)
    {
        this.materialType = materialType;
        this.secondaryArmorMaterial = secondaryArmorMaterial;
    }

    public int getArmorRating()
    {
        return DamageCalculator.calculateFormula(getArmorFormula(), getStatSource());
    }


    public string getInvulnerabilityForDisplay()
    {
        return DamageCalculator.calculateFormula(getInvulnerableFormula(), getStatSource()) + "";
    }

    public string getArmorRatingForDisplay()
    {
        return "" + getArmorRating();
    }

    public override bool isEquippable()
    {
        return true;
    }

    public override bool isUnequippable()
    {
        return true;
    }

    public override bool isEquipped(AllyStats target)
    {
        if (getSlotID() == Weapon.mainHandSlotIndex)
        {
            return base.isEquipped(target);
        }

        if (target.equippedItems.getItemInSlot(getSlotID()) != null &&
            String.Equals(getKey(), target.equippedItems.getItemInSlot(getSlotID()).getKey(), StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }

    public override void describeSelfFull(DescriptionPanel panel)
    {
        base.describeSelfFull(panel);

        // if (panel.slotIconPanel != null && !(panel.slotIconPanel is null))
        // {
        //     panel.slotIconPanel.sprite = IconSpriteList.getSprite(getSlotIcon());
        // }

        // if (panel.slotIconBackgroundPanel != null && !(panel.slotIconBackgroundPanel is null))
        // {
        //     panel.slotIconBackgroundPanel.color = getSlotIconBackgroundColor();
        // }
    }

    public void playEquipSFX()
    {
        switch (getSlotID())
        {
            case Armor.headSlotIndex:
                AudioManager.playAudioClipAsSingleton(SFXType.Head);
                break;

            case Armor.bodySlotIndex:
                AudioManager.playAudioClipAsSingleton(SFXType.Body);
                break;

            case Armor.handsSlotIndex:
                AudioManager.playAudioClipAsSingleton(SFXType.Hands);
                break;

            case Armor.feetSlotIndex:
                AudioManager.playAudioClipAsSingleton(SFXType.Feet);
                break;

            case Armor.trinketSlotIndex:
                AudioManager.playAudioClipAsSingleton(SFXType.Trinket);
                break;

            default:
                AudioManager.playWeaponChangeSFX();
                break;
        }
    }

    public string getSlotIDForDisplay()
    {
        switch (getSlotID())
        {
            case Armor.offHandSlotIndex:
                return offHandSlotText;

            case Armor.headSlotIndex:
                return headSlotText;

            case Armor.bodySlotIndex:
                return bodySlotText;

            case Armor.handsSlotIndex:
                return handsSlotText;

            case Armor.feetSlotIndex:
                return feetSlotText;

            case Armor.trinketSlotIndex:
                return trinketSlotText;

            case Weapon.mainHandSlotIndex:
                return mainHandSlotText;

            default:
                throw new IOException("Unexpected slotID: " + getSlotID());
        }
    }

    public abstract IconType getIcon();
    public override List<DescriptionPanelBuildingBlock> getDescriptionBuildingBlocks()
    {
        List<DescriptionPanelBuildingBlock> buildingBlocks = new List<DescriptionPanelBuildingBlock>();

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getNameBlock(displayName));

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getWorthBlock(getWorthForDisplay()));

        buildingBlocks.Add(DescriptionPanelBuildingBlock.getDescriptionBlock(getLoreDescription()));

        buildingBlocks.Add(new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Icon, icon: getSlotIcon()));

        return buildingBlocks;
    }

}
