using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class EnemyCombatActionManager : MonoBehaviour
{
	public static List<CombatAction> enemyCombatActionQueue = new List<CombatAction>();
    public static List<CombatAction> slowedEnemyCombatActionQueue = new List<CombatAction>();

	
    [RuntimeInitializeOnLoadMethod]
    private static void instantiatePlayerCombatActionManager()
    {
        enemyCombatActionQueue = new List<CombatAction>();
	    slowedEnemyCombatActionQueue = new List<CombatAction>();
    }

	public void decideEnemyCombatActions()
	{
		List<Stats> listOfEnemies = CombatGrid.getAllAliveEnemyCombatants();
		List<CombatAction> lowPriorityAttacks = new List<CombatAction>();
        List<CombatAction> slowedAttacks = new List<CombatAction>();

        foreach (EnemyStats enemy in listOfEnemies)
		{			
			CombatAction enemyCombatAction = enemy.combatAction;

			if(enemyCombatAction == null ||
                Helpers.hasQuality<Trait>(enemy.traitContainer, t => t.isPacifist()) ||
				enemy.positions.Any(p => containsCombatActionFromPosition(p)) || enemy.isPartOfVolley)
			{
				continue; //if enemy failed to find a target, it shouldn't do anything
			}
			enemyCombatAction.actorStats = enemy;
			
			if(enemyCombatAction.selector == null)
			{
				continue; //if enemy failed to find a target, it shouldn't do anything
			}
			
			// enemyCombatAction.selector = selector;
			
			enemyCombatAction.performAllQueuingUnits();
			enemyCombatAction.autoTargetFollowUps(performQueuingUnits: true);

			if (enemyCombatAction.actorIsSlowed)
			{
				slowedAttacks.Add(enemyCombatAction);

            } else if(enemyCombatAction.actorIsPriorityAttacker)
			{
				enemyCombatActionQueue.Insert(0, enemyCombatAction);

			} else if(enemyCombatAction.actorIsLowPriorityAttacker)
			{
				lowPriorityAttacks.Add(enemyCombatAction);
			} else
			{
				enemyCombatActionQueue.Add(enemyCombatAction);
			}
		}
		
		foreach(CombatAction action in lowPriorityAttacks)
		{
			enemyCombatActionQueue.Add(action);
		}
		
		enemyCombatActionQueue = EnvironmentalCombatActionManager.getInstance().getAllEnvironmentalCombatActions(enemyCombatActionQueue);
		slowedEnemyCombatActionQueue = slowedAttacks;
	}
	
	private bool containsCombatActionFromPosition(GridCoords actorCoords)
	{
		foreach(CombatAction action in enemyCombatActionQueue)
		{
			if(action.actorCoords.Equals(actorCoords))
			{
				return true;
			}
		}

        foreach (CombatAction action in slowedEnemyCombatActionQueue)
        {
            if (action.actorCoords.Equals(actorCoords))
            {
                return true;
            }
        }

        return false;
	}
	
	public static void applyLinkDamage()
	{
		List<Stats> listOfEnemies = CombatGrid.getAllAliveEnemyCombatants();
		
		foreach(EnemyStats enemy in listOfEnemies)
		{
			double linkedPercentage = enemy.linkedPercentage;
			
			if(linkedPercentage > 0.0)
			{
                int linkDamage = (int) ((double) enemy.totalHealth * linkedPercentage);

                foreach (GridCoords enemyCoords in enemy.positions)
                {
                    DamageNumberPopup.create(enemyCoords, linkDamage, enemy.getCombatSprite().transform.position, DamageNumberPopup.getDirectionByTargetCoords(enemyCoords),
                                            AnimationTracker.getInstance().damageNumberCanvas, false, false);
                }
				enemy.modifyCurrentHealth(linkDamage);
			}
		}
	}
}
