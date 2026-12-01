using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnDeathEffectTrait : Trait
{
	private string abilityKey;
	protected TargetPriorityTrait targetPriority;
	public bool deleteIfIsDead {private get; set;}
    private bool usedEffect = false;
	
	public OnDeathEffectTrait(string traitName, string traitDescription, IconType icon, string abilityKey, TargetPriorityTrait targetPriority, TraitType traitType = TraitType.OnDeath):
	base(traitName, traitType, traitDescription, icon)
	{
		this.abilityKey = abilityKey;
		this.targetPriority = targetPriority;
	}
	
	public override void onDeathEffect(Stats actor)
	{
        if(usedEffect)
        {
            return;
        }

		CombatAction actionOnDeath = CombatActionList.enemyAbilityDictionary[abilityKey].clone();
		actionOnDeath.actorStats = actor;
        actor.inOnDeathEffect = true;
		Selector actionSelector = SelectorFactory.buildByTemplate(actionOnDeath.rangeTemplate);
		
		List<Stats> listOfTargets;
		
		if(actor.shouldTargetEnemy)
		{
			listOfTargets = CombatGrid.getAllAliveEnemyCombatants();
		} else
		{
			listOfTargets = CombatGrid.getAllAliveAllyCombatants();
		}
		
		if(actionOnDeath.selfTargeting)
		{
			actionOnDeath.selector = actionOnDeath.selector;
			if (actor.positions.Count > 0)
			{
				actionOnDeath.selector.setToLocation(GridCoords.sum(actor.positions[0], GridCoords.getDefaultCoords()));
			}
			//actionOnDeath.setTargetCoords(actor.position);
		} else
		{
            Selector targetSelector = targetPriority.findTargetLocation(actionSelector, listOfTargets);

            if(targetSelector == null)
            {
                return;
            }

			actionOnDeath.selector = targetSelector.clone();
		}
		
		actionOnDeath.autoTargetFollowUps(f => targetPriority?.findTargetLocation(SelectorFactory.buildByTemplate(f.rangeTemplate), listOfTargets)?.clone());

		CombatActionManager.addOnDeathCombatAction(actionOnDeath);
        usedEffect = true;
	}
	
    public override bool hasUnusedOnDeathEffect()
    {
        return !usedEffect;
    }

	public override bool deleteIfDead()
	{
		return deleteIfIsDead;
	}

}
