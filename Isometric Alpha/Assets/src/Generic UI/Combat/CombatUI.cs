using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CombatUI : CombatUIModule
{

	//public GameObject stateInfoUIBackgroundPanel;

	public PlayerCombatActionCounterManager playerCombatActionCounterManager;
	public ScrollableUIElement actionOrderGrid;

	public Button resolveTurnButton;
	
	public Transform descriptionPanelParent;

	public static Transform selectorParent;
	
	public static CombatResultsPopUpButton combatResultsPopUpButton;
	
	private static CombatUI instance;

	public static Transform getDescriptionPanelParent()
	{
		return getInstance().descriptionPanelParent;
	}
	
	public static void setCombatActionCounterPanelsToDefault()
	{
		getInstance().playerCombatActionCounterManager.setCombatActionCounterPanelsToDefault();
	}
	
	public static void checkAndSetResolveTurnButtonInteractability()
	{
		getInstance().resolveTurnButton.interactable = CombatStateManager.canResolveTurn();
	}

	public static void setResolveTurnButtonInteractable(bool interactable)
	{
		getInstance().resolveTurnButton.interactable = interactable;
	}

    public static void setCurrentActivityText(CurrentActivity currentActivity)
    {
        
	}
	
	public static void setTurnInfoText(WhoseTurn whoseTurn)
	{
        
	}
	
	public static void populateCombatActionPanels()
	{
		//an action whose follow ups are still being targeted is queued, but isn't shown until the last of them is too
		List<CombatAction> actionOrder = CombatActionManager.getCombatActionOrder().Where(a => !FollowUpTargeting.isTargetingChainOf(a)).ToList();

		getInstance().actionOrderGrid.populatePanels(actionOrder);
		
		if(CombatStateManager.whoseTurn == WhoseTurn.Player)
		{	
			getInstance().playerCombatActionCounterManager.updateCombatActionCounterPanels(actionOrder);
		}
	}
	
    public void resolveTurnButtonPress()
    {
        CombatStateManager.resolveTurn();
    }

	public static CombatUI getInstance()
	{
		return instance;
	}

	private void Awake()
	{
		if(instance != null)
		{
			throw new IOException("Another instance of CombatUI was found");
		}
		
		instance = this;
		combatResultsPopUpButton = new CombatResultsPopUpButton();
	}

    protected override void OnEnable()
    {
        base.OnEnable();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}
