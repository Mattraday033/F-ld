using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public enum FadeType { Screen, Music };

public class FadeToBlackManager : MonoBehaviour
{
	private static FadeToBlackManager instance;
    public readonly static UnityEvent OnFadeToBlack = new UnityEvent();
    public readonly static UnityEvent OnFadeBackInFinished = new UnityEvent();

    public Camera mainCamera;
    public CinemachineVirtualCamera mainCM; 

    public Canvas fadeToBlackCanvas;

    public Image fadeToBlackImage;

    private readonly static Dictionary<FadeType, IFade> fadeDictionary = new Dictionary<FadeType, IFade>();

    [RuntimeInitializeOnLoadMethod]
    private static void initializeFadeToBlackManager()
    {
        instance = null;
    }

    private void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(LayerAndTagManager.fadeToBlackTag);

        if (objs.Length > 1)
        {
            Destroy(gameObject);
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }    
    
    private void OnSceneUnloaded(Scene scene)
    {
        if(!scene.name.Equals(SceneNameList.loadingScreen))
        {
            return;
        }

        DontDestroyOnLoad(gameObject);
        instance = this;

        setCameras();

        startOnSceneLoadOOCFade();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if(mode == LoadSceneMode.Additive || LoadSaveFile.midLoad)
        {
            return;
        }

        DontDestroyOnLoad(gameObject);
        instance = this;

        setCameras();

        if(CombatStateManager.inCombat && !LoadSaveFile.midLoad)
        {
            instance = this;
            createFade(new CircleTransitionReduce(mainCamera.transform, CurrentActivity.Walking));
        } else
        {
            startOnSceneLoadOOCFade();
        }        
    }

    public void startOnSceneLoadOOCFade()
    {
        StartCoroutine(waitTwoFramesThenStartFadeBackIn(new FadeBackInTransition(exitActivity: PlayerStateManager.currentActivity)));

        //The start menu is its own activity now, so being in walking is already enough to say a game is
        //running - the old check needed the newGame flag because the menu also sat in walking.
        if(PlayerStateManager.currentActivity == CurrentActivity.Walking)
        {
            PlayerStateManager.setCurrentActivity(CurrentActivity.InFade);
        }

        setToMaxOpacity();
    }

    private IEnumerator waitTwoFramesThenStartFadeBackIn(ScreenFade fade)
    {
        yield return null;
        yield return null;

        //the start menu's save screen is built here, while the screen is still black, so the pause it makes can't be seen
        if(PlayerStateManager.inMainMenu())
        {
            yield return PrebuiltScreenManager.buildStartMenuScreens();
        }

        instance = this;

        if(!isMidScreenFade())
        {
            createFade(fade);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

	public static FadeToBlackManager getInstance()
	{
		return instance;
	}

	public void setCameras()
    {
		mainCamera = Camera.main;

        GameObject mainCMObject = GameObject.FindWithTag(LayerAndTagManager.mainVirtualCameraTag);

        if(mainCMObject != null)
        {
		    mainCM = mainCMObject.GetComponent<CinemachineVirtualCamera>(); //no mainCM in Loading Screen Scene
        }

		fadeToBlackCanvas.worldCamera = mainCamera;
	}

	public static bool isBlack()
	{
		return instance != null && instance.fadeToBlackImage.color.a >= 1f;
	}

	public static bool isMidScreenFade()
	{
        return fadeDictionary.ContainsKey(FadeType.Screen) && 
                fadeDictionary[FadeType.Screen] != null && 
                !fadeDictionary[FadeType.Screen].isFinished();
	}

	//the circle that grows out to cover the screen before combat; the activity stays Walking while it runs
	public static bool isMidCombatTransition()
	{
        return isMidScreenFade() && fadeDictionary[FadeType.Screen] is CircleTransitionEnlarge;
	}

	public void setAndStartFadeBackIn(float fadeTimeMultiplier = 1f)
	{
		createFade(new FadeBackInTransition(fadeTimeMultiplier));
	}

	public void setAndStartFadeToBlack()
	{
		createFade(new FadeToBlackTransition());
	}
	
	public void quickFadeToBlack()
	{
        FadeToBlackTransition quickFade = new FadeToBlackTransition();

        quickFade.setToQuickFadeTime();

		createFade(quickFade);
	}

    //Fades quickly to black and holds it there, then runs onBlack. For a scene change that blocks for a few frames:
    //the last frame drawn before it is then black rather than a UI half torn down. A screen that's already black,
    //or no fader to cover it with, runs onBlack straight away. The fader isn't unloaded with the scene, so the
    //wait carries on through whatever onBlack starts
    public static void quickFadeToBlackThen(System.Action onBlack)
    {
        if(instance == null || isBlack())
        {
            onBlack();
            return;
        }

        instance.StartCoroutine(quickFadeToBlackThenCoroutine(onBlack));
    }

    private static IEnumerator quickFadeToBlackThenCoroutine(System.Action onBlack)
    {
        StopFade(FadeType.Screen);

        FadeToBlackTransition fadeOut = new FadeToBlackTransition(skipFadeIn: true);
        fadeOut.setToQuickFadeTime();
        createFade(fadeOut);

        while(!fadeOut.isFinished())
        {
            yield return null;
        }

        onBlack();
    }

    public static void startCombatTransition(Transform monsterTransform)
    {
        if(instance == null)
        {
            return;
        }

        createFade(new CircleTransitionEnlarge(monsterTransform, CurrentActivity.PreCombat));
    }

    public static void createFade(ScreenFade fade)
    {
        if(fade == null)
        {
            return;
        }

        fadeDictionary[fade.getFadeType()] = fade;
        fadeDictionary[fade.getFadeType()].setActiveCoroutine(instance.StartCoroutine(fade.getCoroutineTemplate()));
    }

    public static void createFade(BetweenAreaFade newFade)
    {
        if(newFade == null || 
            instance == null)
        {
            return;
        } else if(fadeDictionary.ContainsKey(newFade.getFadeType()) &&
             (fadeDictionary[newFade.getFadeType()] as BetweenAreaFade) != null)
        {
            BetweenAreaFade oldFade = fadeDictionary[newFade.getFadeType()] as BetweenAreaFade;

            if(oldFade.newClip == newFade.newClip)
            {
                return;
            } else if(oldFade.originalClip == newFade.newClip && oldFade.fadeOut)
            {
                newFade.fadeOut = false;
            } 

            newFade.setTimeWaited(oldFade.timeWaited, oldFade.fadeOut);            
            StopFade(newFade.getFadeType());
        }

        fadeDictionary[newFade.getFadeType()] = newFade;
        fadeDictionary[newFade.getFadeType()].setActiveCoroutine(instance.StartCoroutine(newFade.getCoroutineTemplate()));
    }

    public static void createFade(MusicFade newFade)
    {
        if(newFade == null || 
            instance == null)
        {
            return;
        } 

        fadeDictionary[newFade.getFadeType()] = newFade;
        fadeDictionary[newFade.getFadeType()].setActiveCoroutine(instance.StartCoroutine(newFade.getCoroutineTemplate()));
    }

    public static void setToMaxOpacity()
    {
        if(instance == null)
        {
            return;
        }
        
        instance.fadeToBlackImage.color = Color.black;
    }

    public static void setToClear()
    {
        if(instance == null)
        {
            return;
        }

        instance.fadeToBlackImage.color = Color.clear;
    }

    public static void StopFade(FadeType type)
    {
        if(instance != null && 
            fadeDictionary != null && 
            fadeDictionary.ContainsKey(type) &&
            fadeDictionary[type] != null)
        {
            if(fadeDictionary[type].getActiveCoroutine() != null)
            {
                instance.StopCoroutine(fadeDictionary[type].getActiveCoroutine());
            }

            fadeDictionary.Remove(type);
        }
    }
}
