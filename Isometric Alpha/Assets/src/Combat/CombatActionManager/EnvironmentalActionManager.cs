using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class EnvironmentalCombatActionManager : MonoBehaviour
{
	
	public static Dictionary<CombatAction,Trait> environmentalCombatActions = new Dictionary<CombatAction,Trait>();
	
	private static EnvironmentalCombatActionManager instance;
	
	public static EnvironmentalCombatActionManager getInstance()
	{
		return instance;
	}
	
	private void Awake()
	{
		instance = this;
	}
	
	public List<CombatAction> getAllEnvironmentalCombatActions(List<CombatAction> actionList)
	{
		foreach(KeyValuePair<CombatAction,Trait> kvp in environmentalCombatActions)
		{
			CombatAction envCombatAction = kvp.Key.clone();
			
			if(!envCombatAction.hasAssignedActor(out Stats actor) 
                || actor.isDead)
			{
				continue;
			}
			
			Trait targetingTrait = kvp.Value.clone();
			List<Stats> listOfTargets;
			
			if(actor.shouldTargetEnemy)
			{
				listOfTargets = CombatGrid.getAllAliveEnemyCombatants();
			} else
			{
				listOfTargets = CombatGrid.getAllAliveAllyCombatants();
			}
			
			Selector envCombatActionSelector = targetingTrait.findTargetLocation(envCombatAction.selector, listOfTargets);
			
			if(envCombatActionSelector == null)
			{
				continue;
			}
			
			// envCombatAction.selector = envCombatActionSelector;

			envCombatAction.autoTargetFollowUps(f => targetingTrait.findTargetLocation(SelectorFactory.buildByTemplate(f.rangeTemplate), listOfTargets));

			actionList.Add(envCombatAction);
		}
	
		return actionList;
	}
	
	public static void instateEnvironmentalCombatAction(Stats actorStats)
	{
        if(actorStats == null)
        {
            return;
        }

        CombatAction envCombatAction;
        Trait targetingTrait;

        switch(actorStats.characterName)
        {
            case NPCNameList.kende:
                envCombatAction = CombatActionList.getCombatAction(actorStats, CombatActionList.turnUpTheHeatKey);
                targetingTrait = TraitList.specificCheckeredLeftAlliedSide.clone();
                break;
            case MonsterNameList.stoneSaint:

                if(actorStats.hasTrait(TraitList.cannotSummon))
                {
                    return;
                }

                envCombatAction = CombatActionList.getCombatAction(actorStats, CombatActionList.stoneSaintMaterialsSummonKey);
                targetingTrait = TraitList.emptyGenerated2;
                break;
            case NPCNameList.chiefTabor:

                if(actorStats.positions.Any(p => CombatGrid.positionIsOnAlliedSide(p)))
                {
                    envCombatAction = CombatActionList.getCombatAction(actorStats, CombatActionList.taborsWhipKey);
                    targetingTrait = TraitList.chaotic;

                    environmentalCombatActions.Add(envCombatAction.clone(actorStats), targetingTrait.clone(actorStats));
                } else
                {
                    envCombatAction = CombatActionList.getCombatAction(actorStats, CombatActionList.frontHandKey);
                    targetingTrait = TraitList.chaotic;

                    environmentalCombatActions.Add(envCombatAction.clone(actorStats), targetingTrait.clone(actorStats));

                    envCombatAction = CombatActionList.getCombatAction(actorStats, CombatActionList.backHandKey);
                    
                    environmentalCombatActions.Add(envCombatAction.clone(actorStats), targetingTrait.clone(actorStats));
                }
                return;
            case NPCNameList.clay:

                envCombatAction = CombatActionList.getCombatAction(actorStats, CombatActionList.swapKey);
                targetingTrait = TraitList.singleTargetBuffer;

                environmentalCombatActions.Add(envCombatAction.clone(actorStats), targetingTrait.clone(actorStats));

                envCombatAction = CombatActionList.getCombatAction(actorStats, CombatActionList.growMobKey);
                targetingTrait = TraitList.emptyGenerated3;
                
                environmentalCombatActions.Add(envCombatAction.clone(actorStats), targetingTrait.clone(actorStats));

                envCombatAction = CombatActionList.getCombatAction(actorStats, CombatActionList.rileKey);
                targetingTrait = TraitList.buffer;
                
                environmentalCombatActions.Add(envCombatAction.clone(actorStats), targetingTrait.clone(actorStats));
                return;
            default:
                return;
        }

        envCombatAction.actorStats = actorStats;
        environmentalCombatActions.Add(envCombatAction, targetingTrait);
	}
	
	public static void deleteAllEnvironmentalCombatActions()
	{
		environmentalCombatActions = new Dictionary<CombatAction,Trait>();
	}
}

public static class EnvironmentalCombatActionList
{
    public static void addTakacsPuppetWaveSummon()
    {
        if(CombatActionManager.critCombatActionQueue.Count > 1)
        {
            return;
        }

        WavesWinCondition.incrementWavesDefeated();

        CombatActionManager.skipWaitBetweenCombatActions = true;

        //uses deprecated combat actions (SummonAbility), see Assets/src/DepricatedCombatActions
        // CombatActionManager.addCritCombatAction(prepareSummonWaveAbility(CombatActionList.summonAxemanPuppetsKey, 3));

        // CombatActionManager.addCritCombatAction(prepareSummonWaveAbility(CombatActionList.summonSpearmanPuppetsKey, 2));

        // CombatActionManager.addCritCombatAction(prepareSummonWaveAbility(CombatActionList.summonDisciplinarianPuppetsKey, 1));

        // CombatActionManager.addCritCombatAction(prepareSummonWaveAbility(CombatActionList.summonJavelineerPuppetsKey, 0));
    }

    //uses deprecated combat actions (SummonAbility), see Assets/src/DepricatedCombatActions
    // private static SummonAbility prepareSummonWaveAbility(string key, int row)
    // {
    //     SummonAbility summonAbility = CombatActionList.getCombatAction(EnemyStatsList.getEnemyStats(NPCNameList.takacs), key) as SummonAbility;
    //     Selector summonSelector = SelectorFactory.buildByTemplate(SelectorTemplate.HorizontalThree).clone();
    //     summonSelector.setToLocation(new GridCoords(row,0));
    //     summonAbility.selector = summonSelector;

    //     return summonAbility;
    // }
}