using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AnimationManagerExtensions
{
    public static void removeAnimation(this IAnimationManager tracker)
    {
        AnimationTracker.removeAnimation(tracker.key);

        // if(spriteSetByHeartBeat())
        // {
        //     enableExtras();
        // }

        if(tracker.singleFire)
        {
            tracker.gameObject.SetActive(false);
            GameObject.Destroy(tracker.gameObject);
        }

        AnimationTracker.checkAllAnimationsFinished();
    }
}

public class AnimationTracker : MonoBehaviour
{

    public Transform damageNumberCanvas;

    private static Dictionary<int, IAnimationManager> currentAnimations;

    //true when the animations finished while bundles were still queued, so checkAllAnimationsFinished has to run again
    private static bool finishedCheckPending = false;

    private static AnimationTracker instance;

    [RuntimeInitializeOnLoadMethod]
    private static void initializeAnimationTracker()
    {
        finishedCheckPending = false;
        currentAnimations = new Dictionary<int, IAnimationManager>();
        instance = null;
    }

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Found more than one Selector Manager in the scene.");
        }

        instance = this;
    }

    public static AnimationTracker getInstance()
    {
        return instance;
    }

    public static void flushAnimations()
    {
        foreach (KeyValuePair<int, IAnimationManager> kvp in currentAnimations)
        {
            Destroy(kvp.Value.gameObject);
        }

        DamageResultsAnimationQueue.clear();
        finishedCheckPending = false;

        currentAnimations = new Dictionary<int, IAnimationManager>();
    }

    public static void trackAnimation(int key, IAnimationManager tracker)
    {
        if(tracker == null)
        {
            return;
        }

        if(!currentAnimations.ContainsKey(key))
        {
            currentAnimations.Add(key, tracker);
        }
    }

    public static void trackAnimation(int key, IAnimationManager tracker, float animationDuration)
    {
        trackAnimation(key, tracker);

        if(instance != null)
        {
            instance.StartCoroutine(instance.ensureAnimationCleanup(key, animationDuration));
        }
    }

    private IEnumerator ensureAnimationCleanup(int key, float animationDuration)
    {
        yield return new WaitForSeconds(animationDuration + 0.1f);

        if(currentAnimations.ContainsKey(key))
        {
            removeAnimation(key);
            checkAllAnimationsFinished();
        }
    }

    public static void removeAnimation(int key)
    {
        if(currentAnimations.ContainsKey(key))
        {
            currentAnimations.Remove(key);
        }
    }

    //the last bundle may have no animation of its own to run the check once it ends, so it's run here if it's still owed
    public static void runPendingFinishedCheck()
    {
        if(finishedCheckPending)
        {
            checkAllAnimationsFinished();
        }
    }

    public static void checkAllAnimationsFinished()
    {
        if(currentAnimations.Count > 0)
        {
            return;
        }

        //a queued bundle may still have a death to play, so the dead aren't cleaned up and combat doesn't end before it has
        if(DamageResultsAnimationQueue.hasBundles)
        {
            finishedCheckPending = true;
            return;
        }

        finishedCheckPending = false;

        //tracking works anywhere, but finishing every animation only ends a turn in combat
        if(CombatStateManager.inCombat)
        {
            DeadCombatantManager.handleDeadCombatants();

            CombatStateManager.getInstance().checkForWinOrLossStates();

            CombatUI.populateCombatActionPanels();
        }
    }

    public static void loadInstantEffect(EffectAnimationType animationType, GridCoords targetCoords, bool crit, int damageNumber, bool healsTarget, bool targetCanBeDead,  ScriptOnLanding landingScript, GridCoords actorCoords)
    {

        loadInstantEffect(animationType, targetCoords, crit, damageNumber, healsTarget, targetCanBeDead);

        if(landingScript != null)
        {
            ProjectileManager.loadInvisibleProjectile(actorCoords, targetCoords, false, -1, false, true, landingScript);
        }
    }

    public static void loadInstantEffect(EffectAnimationType animationType, GridCoords targetCoords, bool crit, int damageNumber, bool healsTarget, bool targetCanBeDead, bool ignoreMissingTargets = true)
    {
        if(CombatGrid.combatantIsRepositionClone(targetCoords))
        {
            return;
        }


        if(ignoreMissingTargets && 
            (!CombatGrid.tryGetCombatantAt(targetCoords, out Combatant target) || (target.stats.isDead && !targetCanBeDead)))
        {
            return;
        }

        AnimationData animationData = AnimationDataList.getAnimationData(animationType);

        if(animationData == null)
        {
            return;
        }

        EffectAnimationManager currentEffect = EffectAnimationManager.createEffect(targetCoords, animationType, animationData,
                                                    damagePacket: new DamagePacket(damageNumber, crit, healsTarget));

        //the effect isn't tracked yet: its length would come from its AnimationData timings rather than a clip
        // AnimationClip clip = Resources.Load<AnimationClip>(PrefabNames.abilityEffectFolderPath + animationType);
        // float effectDuration = clip != null ? clip.length : 2f;
        // trackAnimation(currentEffect.key, currentEffect, effectDuration);
    }

    public static bool trackerBeingTracked(IAnimationManager tracker)
    {
        return currentAnimations.ContainsValue(tracker);
    }

    public bool hasOngoingAnimations()
    {
        if (currentAnimations.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
