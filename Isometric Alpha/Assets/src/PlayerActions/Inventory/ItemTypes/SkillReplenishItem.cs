using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class SkillReplenishItem: UsableItem, IJSONConvertable
{
    public const string subtypeName = "SkillReplenish";

	public SkillReplenishItem(ItemListID listId, string key, string loreDescription, string useDescription, IconType icon, int worth, PlaySFXLogic OOCOnUseSFX = null): 
    base(listId, key, loreDescription, useDescription, subtypeName, icon, worth, OOCOnUseSFX) 
	{

	}
	
	public SkillReplenishItem(ItemListID listId, string key, string loreDescription, string useDescription, IconType icon, int worth, int quantity, PlaySFXLogic OOCOnUseSFX = null): 
    base(listId, key, loreDescription, useDescription, subtypeName, icon, worth, quantity, OOCOnUseSFX) 
	{

	}
	
	public override void use(Stats target)
	{
        if (!fitsUseCriteria(target))
        {
            return;
        }

        PlaySFXLogic();

		CunningManager.addCunningsRemaining(Constants.sizeOne);
	}
	
	public override bool usableOnParty()
	{
		return false;
	}
	
	public override bool usableOutOfCombat()
	{
		return true;
	}
	
	public override bool fitsUseCriteria(Stats stats)
	{
		return stats as AllyStats != null && CunningManager.getCunningsRemaining() < PartyStats.getMaxCunningCount();
	}
	
	public override void describeSelfFull(DescriptionPanel panel)
	{
		base.describeSelfFull(panel);
		
		if(panel.damageText != null && !(panel.damageText is null))
		{
			panel.damageText.text = "+1 Cunning Use";
		}
	}
	
}
