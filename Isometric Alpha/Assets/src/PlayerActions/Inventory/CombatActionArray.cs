using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public enum CombatActionSlot
{
	FirstSlot = 0,
	SecondSlot = 1,
	ThirdSlot = 2,
	FourthSlot = 3,
	FifthSlot = 4,
	SixthSlot = 5,
	SeventhSlot = 6,
	EighthSlot = 7,
	FirstPassiveSlot = 8,
	SecondPassiveSlot = 9,
	ThirdPassiveSlot = 10,
	FourthPassiveSlot = 11,
}

public class CombatActionArray : StatBoostSourceCombiner
{
    public const int numberOfActivatablePlayerCombatActions = 8;
    public const int maxPlayerCombatActions = 12;

    public readonly static UnityEvent OnCombatActionArrayChange = new UnityEvent(); 

    private Weapon firstWeaponInArray => combatActions.Select(combatAction => combatAction?.sourceItem as Weapon)
                                        .FirstOrDefault(weapon => weapon != null);

    private Weapon _LastUsedWeapon;

    public Weapon lastUsedWeapon
    {
        get
        {
            if(_LastUsedWeapon == null)
            {
                _LastUsedWeapon = firstWeaponInArray;
            }

            return _LastUsedWeapon;
        }
        set
        {
            _LastUsedWeapon = value;
        }
    }

    public MaterialType weaponMaterial
    {
        get
        {
            switch(PlayerStateManager.currentActivity)
            {
                // case CurrentActivity.Intimidating:
                // case CurrentActivity.Cunning:
                // case CurrentActivity.Observing:
                //     return WeaponAppearanceType.Special;
                default:
                
                    return lastUsedWeapon != null ?
                            lastUsedWeapon.materialType :
                            MaterialType.Bronze;
            }
        }
    }

    public WeaponAppearanceType weaponAppearanceType
    {
        get
        {
            switch(PlayerStateManager.currentActivity)
            {
                // case CurrentActivity.Intimidating:
                // case CurrentActivity.Cunning:
                // case CurrentActivity.Observing:
                //     return WeaponAppearanceType.Special;
                default:
                
                    return lastUsedWeapon != null ?
                            lastUsedWeapon.weaponAppearanceType :
                            WeaponAppearanceType.Unarmed;
            }
        }
    }

    private Stats actor;
    private CombatAction[] combatActions;

    public CombatActionArray(AllyStats actor)
    {
        this.actor = actor;
        combatActions = new CombatAction[maxPlayerCombatActions];
    }

    public CombatActionArray(AllyStats actor, CombatAction[] combatActions)
    {
        this.actor = actor;
        this.combatActions = new CombatAction[maxPlayerCombatActions];

        for (int index = 0; index < this.combatActions.Length &&
                            index < combatActions.Length; index++)
        {
            if (combatActions[index] != null)
            {
                equipCombatAction(index, combatActions[index], removeItem: false, skipUIUpdate: true);
            }

        }
    }

    public CombatAction[] getActions()
    {
        return combatActions;
    }

    public CombatAction getActionInSlot(int slotIndex)
    {
        return combatActions[slotIndex];
    }

    public int findFirstAttackSlot()
    {
        int index = 0;

        foreach(CombatAction action in combatActions)
        {
            if(action is Attack)
            {
                return index;
            }

            index++;
        }

        return -1;
    }

    public int calculateBonusAbilityDamage()
    {
        int highestBonusAbilityDamage = 0;

        int offHandBonusDamage = calculateAllStatFormulas(getStatSource().allStatBoosts,
                                                          b => b.getBonusDamageFormula());

        foreach (CombatAction action in combatActions)
        {
            if (action != null && action.sourceItem != null && action.sourceItem.isEquippable())
            {
                int currentBonusDamage = DamageCalculator.calculateBonusDamage(action.getDamageFormula());

                Weapon sourceWeapon = action.sourceItem as Weapon;

                if(sourceWeapon != null && sourceWeapon.getIsTwoHanded() && currentBonusDamage > highestBonusAbilityDamage)
                {
                    highestBonusAbilityDamage = currentBonusDamage;
                } else if(currentBonusDamage + offHandBonusDamage > highestBonusAbilityDamage)
                {
                    highestBonusAbilityDamage = currentBonusDamage + offHandBonusDamage;
                }
            }
        }

        if(highestBonusAbilityDamage < offHandBonusDamage)
        {
            return offHandBonusDamage;
        } else
        {
            return highestBonusAbilityDamage;
        }
    }

    public void unequipCombatAction(string actionName)
    {
        int slotIndex = 0;
        foreach (CombatAction action in combatActions)
        {
            if (action != null && action.uniqueName.Equals(actionName))
            {
                unequipCombatAction(slotIndex);
                return;
            }

            slotIndex++;
        }
    }

    public void unequipCombatAction(int slotIndex)
    {
        if (slotIndex >= combatActions.Length)
        {
            Debug.LogError("SlotIndex(" + slotIndex + ") >= " + combatActions.Length);
            return;
        }

        if (combatActions[slotIndex] == null)
        {
            return;
        }

        Item oldItem = combatActions[slotIndex].sourceItem;

        if (oldItem != null && oldItem.quantity > 0 && !oldItem.usableInCombat())
        {
            Inventory.addItem(oldItem, ignoreEvent: true);
            // EquippedItems.OnEquipmentChange.Invoke();
        }

        if(!PlayerStateManager.inMainMenu() && !LoadSaveFile.midLoad && 
            PlayerStateManager.currentActivity == CurrentActivity.InUI)
        {
            combatActions[slotIndex].playUnequipSFX();
        }

        combatActions[slotIndex] = null;

        //once the last used weapon is gone, weaponAppearanceType picks a new one the next time it's read.
        //Compared by key, as some actions hand back a new copy of their weapon each time
        if(_LastUsedWeapon != null &&
            !combatActions.Any(action => action?.sourceItem is Weapon weapon && weapon.getKey().Equals(_LastUsedWeapon.getKey())))
        {
            _LastUsedWeapon = null;
        }

        if(!LoadSaveFile.midLoad &&
            (PlayerStateManager.currentActivity == CurrentActivity.InUI || 
                PlayerStateManager.currentActivity == CurrentActivity.InTutorialSequence))
        {
            MouseHoverManager.OnHoverPanelCreation.Invoke();
            OnCombatActionArrayChange.Invoke();
        }
    }

    public void unequipAllActions()
    {
        for(int index = 0; index < maxPlayerCombatActions; index++)
        {
            unequipCombatAction(index);
        }
    }

    private bool actionIsAttack(CombatAction action)
    {
        return action.sourceItem != null && action.sourceItem.isEquippable();
    }

    private bool indexIsUnlocked(int index)
    {
        if (index < numberOfActivatablePlayerCombatActions + actor.passiveSlotsUnlocked)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void equipCombatAction(CombatAction newCombatAction)
    {
        if (newCombatAction == null)
        {
            return;
        }

        int firstAvailableSlotIndex = -1;

        if (newCombatAction.canBePlacedInPassiveSlot && !actionIsAttack(newCombatAction))
        {
            for (int index = (combatActions.Length - 1); index >= 0; index--)
            {
                if (indexIsUnlocked(index) && combatActions[index] == null)
                {
                    firstAvailableSlotIndex = index;
                    break;
                }
            }
        }
        else
        {
            int maxIndex = numberOfActivatablePlayerCombatActions;

            if (actionIsAttack(newCombatAction))
            {
                maxIndex += actor.passiveSlotsUnlocked;
            }

            for (int index = 0; index < maxIndex; index++)
            {
                if (combatActions[index] == null)
                {
                    firstAvailableSlotIndex = index;
                    break;
                }
            }
        }

        equipCombatAction(newCombatAction, firstAvailableSlotIndex);
    }

    public void equipCombatAction(int slotIndex, CombatAction newCombatAction, bool removeItem = true, bool skipUIUpdate = false)
    {
        equipCombatAction(newCombatAction, slotIndex, removeItem, skipUIUpdate);
    }

    public void equipCombatAction(CombatAction newCombatAction, int slotIndex, bool removeItem = true, bool skipUIUpdate = false)
    {
        if (slotIndex >= combatActions.Length || slotIndex < 0)
        {
            return;
        }

        if (combatActions[slotIndex] != null)
        {
            unequipCombatAction(slotIndex);
        }

        if (newCombatAction != null)
        {
            Item newItem = newCombatAction.sourceItem;

            if (removeItem && newItem != null && !newItem.usableInCombat() &&
                !newItem.getKey().Equals(ItemList.getMainHandFist(actor as AllyStats).getKey()) &&
                !newItem.getKey().Equals(ItemList.getOffHandFist().getKey()))
            {
                Inventory.removeItem(newItem, 1, ignoreEvent: true);
            }

            combatActions[slotIndex] = newCombatAction.clone();
            combatActions[slotIndex].actorStats = actor;
        }
        else
        {
            combatActions[slotIndex] = null;
        }

        if(!LoadSaveFile.midLoad)
        {
            if(!PlayerStateManager.inMainMenu() &&
                PlayerStateManager.currentActivity == CurrentActivity.InUI && 
                OverallUIManager.lastScreenType != ScreenType.SaveAndLoad)
            {
                newCombatAction.playEquipSFX();
            }

            if(!skipUIUpdate &&             
                (PlayerStateManager.currentActivity == CurrentActivity.InUI || 
                PlayerStateManager.currentActivity == CurrentActivity.InTutorialSequence))
            {
                MouseHoverManager.OnHoverPanelCreation.Invoke();
                OnCombatActionArrayChange.Invoke();
            }
        }
    }

    public bool hasAvailableSlots(CombatAction newAction)
    {
        int actionSlots = 0;

        foreach (CombatAction action in combatActions)
        {
            if (action == null)
            {
                continue;
            }

            if (String.Equals(newAction.key, action.key, StringComparison.OrdinalIgnoreCase))
            {
                actionSlots++;
            }

            if (actionSlots >= newAction.maximumSlots)
            {
                return false;
            }
        }

        return true;
    }

    public int getSlotsUsedOnAction(CombatAction newAction)
    {
        int actionSlots = 0;

        foreach (CombatAction action in combatActions)
        {
            if (action == null)
            {
                continue;
            }

            if (String.Equals(newAction.key, action.key, StringComparison.OrdinalIgnoreCase))
            {
                actionSlots++;
            }
        }

        return actionSlots;
    }

    public bool hasAvailableWeaponSlots()
    {
        return getAmountOfWeaponCombatActions() < actor.weaponSlots;
    }

    public int getAmountOfWeaponCombatActions()
    {
        int amountOfWeapons = 0;

        foreach (CombatAction action in combatActions)
        {
            if (action == null)
            {
                continue;
            }

            if (action.takesAWeaponSlot)
            {
                amountOfWeapons++;
            }
        }

        return amountOfWeapons;
    }

    public bool everyAvailableCombatActionSlotFilled()
    {
        for (int index = 0; index < numberOfActivatablePlayerCombatActions + actor.passiveSlotsUnlocked; index++)
        {
            if (combatActions[index] == null)
            {
                return false;
            }
        }

        return true;
    }

    public List<Trait> getAllEquippedPassiveTraits()
    {
        List<Trait> equippedPassiveTraits = new List<Trait>();

        foreach (CombatAction action in combatActions)
        {
            if (action == null)
            {
                continue;
            }

            if (action.autoApply)
            {
                action.appliedTrait.resetStacksToStartingAmount();

                equippedPassiveTraits.Add(action.appliedTrait);
            }
        }

        return equippedPassiveTraits;
    }

    public bool alreadyHasStance()
    {
        //uses deprecated combat actions (Stance), see Assets/src/DepricatedCombatActions
        // foreach (CombatAction action in combatActions)
        // {
        //     if (action != null && action.uniqueName.Contains(Stance.stanceNameFragment))
        //     {
        //         return true;
        //     }
        // }

        return false;
    }

    public int getActionIndex(CombatAction action)
    {
        for (int index = 0; index < maxPlayerCombatActions; index++)
        {
            if (combatActions[index] != null && combatActions[index].key.Equals(action.key))
            {
                return index;
            }
        }

        return -1;
    }

    public void resetAllCooldowns()
    {
        foreach (CombatAction action in this)
        {
            if (action != null)
            {
                action.takeOffCooldown();;
            }
        }
    }

    public int getTotalRedStacksAtStart()
    {
        return Helpers.sum<CombatAction>(this, t => t.redStacksAtStart) + actor.bonusExuberances;
    }

    public int getTotalBlueStacksAtStart()
    {
        return Helpers.sum<CombatAction>(this, t => t.blueStacksAtStart) + actor.bonusExuberances;
    }

    public int getTotalYellowStacksAtStart()
    {
        return Helpers.sum<CombatAction>(this, t => t.yellowStacksAtStart) + actor.bonusExuberances;
    }

    public int getTotalGreenStacksAtStart()
    {
        return Helpers.sum<CombatAction>(this, t => t.greenStacksAtStart) + actor.bonusExuberances;
    }

    public override string displayName { get { return actor.displayName + "'s Combat Action Array"; } }
    public override string uniqueName { get { return actor.uniqueName + "'s Combat Action Array"; } }

    public override Stats getStatSource()
    {
        return actor;
    }

    public override IEnumerator GetEnumerator()
    {
        return combatActions.GetEnumerator();
    }

    public string getCombinedWeaponFormula(FormulaDelegate<StatBoostSource> getFormula)
    {
        List<CombatAction> attacksInCombatArray = Helpers.getAllObjectsWithQuality<CombatAction>(combatActions, a => a as Attack != null);

        string combinedFormula = Constants.zeroBonus;

        foreach(Attack attack in attacksInCombatArray)
        {
            combinedFormula = DamageCalculator.combineFormulas(combinedFormula, getFormula(attack));
        }

        return combinedFormula;
    }

    public bool allActionSlotsFull()
    {
        for (int index = 0; index < numberOfActivatablePlayerCombatActions + actor.passiveSlotsUnlocked; index++)
        {
            if(getActions()[index] == null)
            {
                return false;
            }
        }

        return true;
    }

}
