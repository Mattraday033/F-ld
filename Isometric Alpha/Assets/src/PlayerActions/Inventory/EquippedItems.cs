using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using System.Linq;
using System;

public class EquippedItems : StatBoostSourceCombiner, ICloneable, IAppearanceSource
{
    public const int totalEquipmentSlots = 6;
    public readonly static UnityEvent OnEquipmentChange = new UnityEvent();

    public CloakType cloakType
    {
        get
        {
            if(trinket != null && trinket.cloakType != CloakType.None)
            {
                return trinket.cloakType;
            } else if(body != null && body.cloakType != CloakType.None)
            {
                return body.cloakType;
            } else
            {
                return CloakType.None;
            }
        }
    }

    public MaterialType armorMaterial => body != null ? body.materialType : MaterialType.Bronze;
    public MaterialType secondaryArmorMaterial => body != null ? body.secondaryArmorMaterial : MaterialType.Bronze;

    public Stats owner;

    public Armor offHand => equippedItems[Armor.offHandSlotIndex] as Armor;
    public Armor head => equippedItems[Armor.headSlotIndex] as Armor;
    public Armor body => equippedItems[Armor.bodySlotIndex] as Armor;
    public Armor hands => equippedItems[Armor.handsSlotIndex] as Armor;
    public Armor feet => equippedItems[Armor.feetSlotIndex] as Armor;
    public Trinket trinket => equippedItems[Armor.trinketSlotIndex] as Trinket;

    private EquippableItem[] equippedItems = new EquippableItem[totalEquipmentSlots];

    public string[] saveWrappers => SaveBlueprint.convertToJson(equippedItems);

    public IAppearance appearance
    {
        get
        {
            return new Costume  (
                        bodyType: equippedItems[Armor.bodySlotIndex] != null ? equippedItems[Armor.bodySlotIndex].bodyType : BodyType.LovashiArmor,
                        facialFeatureType: equippedItems[Armor.headSlotIndex] != null ? equippedItems[Armor.headSlotIndex].facialFeatureType : FacialFeatureType.None, 
                        hairType: equippedItems[Armor.headSlotIndex] != null ? equippedItems[Armor.headSlotIndex].hairType : HairType.Bald, 
                        cloakType: equippedItems[Armor.bodySlotIndex] != null ? equippedItems[Armor.bodySlotIndex].cloakType : CloakType.None
                    );
        }
    }

    public EquippedItems(Stats owner)
    {
        this.owner = owner;
    }

    public EquippedItems(Stats owner, EquippableItem[] equippedItems)
    {
        this.owner = owner;
        this.equippedItems = equippedItems;

        checkForEmptyOffHandSlot();

        foreach (EquippableItem equippedItem in equippedItems)
        {
            if (equippedItem != null)
            {
                equippedItem.equipTarget = owner;
            }
        }
    }

    public EquippableItem getItemInSlot(int index)
    {
        return equippedItems[index];
    }

    public EquippableItem getOffHand()
    {
        if (equippedItems[Armor.offHandSlotIndex] != null &&
            !(equippedItems[Armor.offHandSlotIndex] is null))
        {
            return equippedItems[Armor.offHandSlotIndex];
        }

        return ItemList.getOffHandFist();
    }

    public void checkForEmptyOffHandSlot()
    {
        if(equippedItems[Armor.offHandSlotIndex] == null)
        {
            equippedItems[Armor.offHandSlotIndex] = ItemList.getOffHandFist();
        }

    }

    public void equipItem(EquippableItem item)
    {

        Dictionary<string, Item> currentPocket;

        if (item.isJunk())
        {
            currentPocket = State.junkPocket;
        }
        else
        {
            currentPocket = State.inventory;
        }

        if (equippedItems[item.getSlotID()] != null && equippedItems[item.getSlotID()].isJunk())
        {
            Inventory.addItem(equippedItems[item.getSlotID()], State.junkPocket);
        }
        else if (equippedItems[item.getSlotID()] != null)
        {
            Inventory.addItem(equippedItems[item.getSlotID()], State.inventory);
        }

        EquippableItem itemToEquip = (EquippableItem) Inventory.removeItem(item, 1, currentPocket);

        itemToEquip.equipTarget = owner;

        equippedItems[item.getSlotID()] = itemToEquip;

        itemToEquip.playEquipSFX();

        OnEquipmentChange.Invoke();
    }

    public void unequipItem(int index)
    {
        if (index >= 0 && index < equippedItems.Length)
        {
            EquippableItem item = equippedItems[index];

            if (item != null)
            {
                unequipItem(item);
            }
        }
    }

    public void unequipItem(EquippableItem item)
    {
        if (!item.isUnequippable())
        {
            return;
        }
        
        if (item.getSlotID() == Weapon.mainHandSlotIndex ||
                item.getSlotID() < Armor.offHandSlotIndex)
        {
            owner.actionArray.unequipCombatAction(item.getKey());
        }
        else
        {
            Dictionary<string, Item> currentPocket;

            if (item.isJunk())
            {
                currentPocket = State.junkPocket;
            }
            else
            {
                currentPocket = State.inventory;
            }

            if (equippedItems[item.getSlotID()] != null)
            {
                Inventory.addItem(equippedItems[item.getSlotID()], currentPocket);
            }


            equippedItems[item.getSlotID()].equipTarget = null;
            equippedItems[item.getSlotID()] = null;
        }

        checkForEmptyOffHandSlot();

        AllyStats equipmentOwner = getStatSource() as AllyStats;

        if(equipmentOwner != null)
        {
            equipmentOwner.checkStatsAfterEquipmentRemoval();
        }

        if(!PlayerStateManager.inMainMenu() &&
            PlayerStateManager.currentActivity == CurrentActivity.InUI)
        {
            item.playEquipSFX();
        }

        OnEquipmentChange.Invoke();
    }

    public void unequipAllItems()
    {
        for(int index = 0; index < totalEquipmentSlots; index++)
        {
            unequipItem(index);
        }
    }

    public IEnumerable<IDescribable> createEquippedItemList()
    {
        List<EquippableItem> allEquippedItems = new List<EquippableItem>();
        List<EquippableItem> equippedMainHandWeapons = new List<EquippableItem>();
        List<EquippableItem> equippedArmorPlusOffHand = new List<EquippableItem>();

        foreach (CombatAction action in owner.actionArray.getActions())
        {
            if (action != null && action.sourceItem != null && action.sourceItem.isEquippable())
            {
                equippedMainHandWeapons.Add(action.sourceItem as EquippableItem);
            }
        }

        while (equippedMainHandWeapons.Count < Wisdom.maxNumberOfWeaponSlots)
        {
            equippedMainHandWeapons.Add(null);
        }

        equippedArmorPlusOffHand.Add(getOffHand());

        foreach (EquippableItem item in equippedItems)
        {
            equippedArmorPlusOffHand.Add(item);
        }

        allEquippedItems.AddRange(equippedMainHandWeapons);
        allEquippedItems.AddRange(equippedArmorPlusOffHand);

        return allEquippedItems;
    }

    //IEnumerable methods

    public override IEnumerator GetEnumerator()
    {
        return equippedItems.GetEnumerator();
    }

    #region ICloneable

    public object Clone()
    {
        return MemberwiseClone();
    }

    public EquippedItems clone()
    {
        EquippedItems clonedObject = Clone() as EquippedItems;
        
        clonedObject.equippedItems = equippedItems;
        clonedObject.owner = owner;

        if(clonedObject.equippedItems[Armor.offHandSlotIndex] == null)
        {
            clonedObject.equippedItems[Armor.offHandSlotIndex] = ItemList.getOffHandFist();
        }

        return clonedObject;
    }

    #endregion

    public override Stats getStatSource()
    {
        return owner;
    }

    #region IDescribable (Unimplemented)

    public override string displayName { get { return owner.displayName + "'s Equipped Items"; } }
    public override string uniqueName { get { return owner.uniqueName + "'s Equipped Items"; } }

	public bool ineligible => false;

	public GameObject getRowType(RowType rowType)
    {
        return null;
    }
	public GameObject getDescriptionPanelFull()
    {
        return null;
    }
	public GameObject getDescriptionPanelFull(PanelType type)
    {
        return null;
    }
    public GameObject getDecisionPanel()
    {
        return null;
    }

	public bool withinFilter(string[] filterParameters)
    {
        return false;
    }

	public void describeSelfFull(DescriptionPanel panel)
    {
        
    }

	public void describeSelfRow(DescriptionPanel panel)
    {
        
    }

	public void setUpDecisionPanel(IDecisionPanel descisionPanel)
    {
        
    }

	public List<IDescribable> getRelatedDescribables()
    {
        return new List<IDescribable>();
    }

	public bool buildableWithBlocks()
    {
        return false;
    }
	public bool buildableWithBlocksRows()
    {
        return false;
    }

    #endregion
}
