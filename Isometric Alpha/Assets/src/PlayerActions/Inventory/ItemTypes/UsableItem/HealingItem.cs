using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class HealingItem: CombatItem, IJSONConvertable
{
	public const string subtypeName = "Healing";
	public const bool treatAmountAsHealing = true;
	private int amountToHeal;

	//single target, costs an action, ally section only: what a HealingItem did before it was a CombatItem
	private const SelectorTemplate healingRangeTemplate = SelectorTemplate.Single;

	public HealingItem(ItemListID listId, string key, string loreDescription, IconType icon, int worth, int amountToHeal, PlaySFXLogic OOCOnUseSFX = null):
    this(listId, key, loreDescription, icon, worth, amountToHeal, 1, OOCOnUseSFX)
	{
	}

	public HealingItem(ItemListID listId, string key, string loreDescription, IconType icon, int worth, int amountToHeal, int quantity, PlaySFXLogic OOCOnUseSFX = null):
    base(listId, key, loreDescription, generateUseDescription(amountToHeal), subtypeName, icon, worth, healingRangeTemplate, useDoesRequireAnAction, quantity, healsTarget: true, OOCOnUseSFX: OOCOnUseSFX)
	{
		this.amountToHeal = amountToHeal;
	}
	
	public override int getAmountToHeal()
	{
		return amountToHeal;
	}
	
	public override void use(Stats target)
	{
        if (!fitsUseCriteria(target))
        {
            return;
        }

        PlaySFXLogic();
 
        target.modifyCurrentHealth(getAmountToHeal(), treatAmountAsHealing);
	}
	

	public override EffectAnimationType getEffectAnimationType()
	{
		return EffectAnimationType.Healing;
	}

	//CombatItem is combat-only; food can also be eaten outside of combat
	public override bool usableOutOfCombat()
	{
		return true;
	}

    public override bool fitsUseCriteria(Stats target)
    {
        return target != null && target.currentHealth < target.totalHealth;
    }
	
	public override IconType getTypeIcon() 
	{
		return IconType.HealingItem;
	}

    public override void describeSelfFull(DescriptionPanel panel)
    {
        base.describeSelfFull(panel);

        if (panel.damageText != null && !(panel.damageText is null))
        {
            panel.damageText.text = getDamageFormula();
        }
    }
    
    private static string generateUseDescription(int healingAmount)
    {
        return "Heals " + healingAmount + " hp.";
    }
}
