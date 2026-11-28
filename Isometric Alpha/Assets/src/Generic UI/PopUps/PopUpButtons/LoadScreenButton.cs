using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScreenButton : PopUpButton
{

	public LoadScreenButton():
	base(PopUpType.LoadOnlyScreen)
	{
		
	}

    //Clears the key debounce on the start menu and Game Over screen, where nothing else does. The back and
    //settings keys there are the MainMenu actions and the GameOver overlay.
    void Update()
    {
		KeyPressManager.updateKeyBools();
    }
	
	private void Awake()
	{
        SceneChange.addOOCUIScene();
	}

    private void OnDestroy()
    {
        EscapeStack.escapeAll();

        OverallUIManager.setCurrentScreenType(null);
    }

    public override void spawnPopUp()
	{
        if (CombatStateManager.inCombat && CombatStateManager.whoseTurn == WhoseTurn.Lost)
        {
            SceneManager.UnloadSceneAsync("Combat UI"); 
        } else
        {
            AudioManager.playChangeScreenSFX();
        }

        if(!CombatStateManager.inCombat && PlayerStateManager.currentActivity != CurrentActivity.Defeat)
        {
		    OverallUIManager.UIParentPanel.SetActive(true); 
        }

        // Transform parent;

        // if(CombatStateManager.inCombat || PlayerStateManager.inMainMenu())
        // {
        //     GameObject outline = Instantiate(Resources.Load<GameObject>(PrefabNames.screenOutline), PopUpScreenBlockerManager.getPopUpParent(PopUpType.LoadOnlyScreen));
        //     parent = outline.transform;
        // } else
        // {
        //     parent = PopUpScreenBlockerManager.getPopUpParent(PopUpType.LoadOnlyScreen);
        // }
		
		Transform parent = PopUpScreenBlockerManager.getPopUpParent(PopUpType.LoadOnlyScreen);

		//the start menu builds its save screen while it fades in, so there opening it is only showing it
		if (PrebuiltScreenManager.showStartMenuSaveScreen(parent) == null)
		{
			Instantiate(Resources.Load<GameObject>(PrefabNames.saveScreen), parent);
		}

		OverallUIManager.setCurrentScreenType(getCurrentPopUpGameObject().GetComponent<SaveHandler>());
		
		EscapeStack.addEscapableObject(getCurrentPopUpGameObject().GetComponent<SaveHandler>()); 
	}

    public override GameObject getCurrentPopUpGameObject()
    {
        if (SaveHandler.getInstance() != null && !(SaveHandler.getInstance() is null))
        {
            return SaveHandler.getInstance().gameObject;
        }
        else
        {
            return null;
        }
    }
}
