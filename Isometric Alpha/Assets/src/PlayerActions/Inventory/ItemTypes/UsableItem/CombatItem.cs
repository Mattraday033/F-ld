using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;


[System.Serializable]
public class CombatItem : UsableItem, IJSONConvertable
{
	public const bool useDoesRequireAnAction = true;
	public const bool useDoesNotRequireAnAction = false;

    private bool targetsEnemySection = false;
    protected bool healsTarget = false;

	public readonly SelectorLogicModule selectorLogicModule;
	private bool itemUseRequiresAnAction;

	public CombatItem(ItemListID listID, 
                        string key, 
                        string loreDescription, 
                        string useDescription, 
                        string subtype, 
                        IconType icon, 
                        int worth, 
                        SelectorTemplate rangeTemplate, 
                        bool useRequiresAnAction, 
                        int quantity = 1, 
                        bool targetsEnemySection = false, 
                        bool healsTarget = false, 
                        PlaySFXLogic OOCOnUseSFX = null) :
    base(listID, key, loreDescription, useDescription, subtype, icon, worth, quantity, OOCOnUseSFX)
	{
		selectorLogicModule = new SelectorLogicModule(rangeTemplate);
		this.itemUseRequiresAnAction = useRequiresAnAction;
		this.targetsEnemySection = targetsEnemySection;		
		this.healsTarget = healsTarget;		
	}

    public override void use(Stats stats)
    {
        //Empty on purpose
    }

	public override SelectorTemplate getRangeTemplate()
	{
		return selectorLogicModule.rangeTemplate;
	}

    public override bool targetsOnlyAllySection()
    {
        return !targetsEnemySection;
    }

	public override bool usableInCombat()
	{
		return true;
	}

	public override bool usableOutOfCombat()
	{
		return false;
	}

	public override bool useRequiresAnAction()
	{
		return itemUseRequiresAnAction;
	}

    public override CombatAction getCombatAction(AllyStats stats)
    {
        return new ItemCombatAction(stats, this);
    }

}
