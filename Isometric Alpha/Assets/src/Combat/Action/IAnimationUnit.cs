using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public interface IAnimationUnit
{
    public readonly static Type[] executionOrder =  { 
                                                        typeof(StartAnimation), 
                                                        typeof(QueueDamageAnimation),
                                                        typeof(CreateEffect)
                                                    };

    public void perform();

    public void halt();
}

public static class AnimationUnitUtil
{
    public readonly static UnityEvent haltAllAnimationUnits = new UnityEvent();

    public static void retireAllAnimationUnits()
    {
        haltAllAnimationUnits.RemoveAllListeners();
    }

    public static void AddToCatalog(this IAnimationUnit unit, Catalog<IAnimationUnit> catalog)
    {
        catalog.Add(unit);
    }
}

public class StartAnimation : IAnimationUnit
{
    public Combatant target;
    public CharacterAnimationType animationType;

    public StartAnimation(Combatant target, CharacterAnimationType animationType)
    {
        this.target = target;
        this.animationType = animationType;

        AnimationUnitUtil.haltAllAnimationUnits.AddListener(halt);
    }

    public void perform()
    {
        target.animationManager.playAnimation(animationType);
    }

    public void halt()
    {
        target.animationManager.haltAnimation();
    }
}

//queues the results of a hit, to be shown when the attack's animation reaches its effect index
public class QueueDamageAnimation : IAnimationUnit
{
    private readonly Stats target;
    //where the target stood when it was hit, since dying can take it off the grid
    private readonly List<GridCoords> positions;
    private readonly string message;
    private readonly bool crit;
    private readonly bool healsTarget;
    private readonly EffectAnimationType? effectType;
    private readonly CharacterAnimationType animationType;

    private DamageAnimationBundle bundle;

    public QueueDamageAnimation(Stats target,
                                List<GridCoords> positions,
                                string message,
                                bool crit = false,
                                bool healsTarget = false,
                                EffectAnimationType? effectType = null,
                                CharacterAnimationType animationType = CharacterAnimationType.None)
    {
        this.target = target;
        this.positions = positions;
        this.message = message;
        this.crit = crit;
        this.healsTarget = healsTarget;
        this.effectType = effectType;
        this.animationType = animationType;

        AnimationUnitUtil.haltAllAnimationUnits.AddListener(halt);
    }

    //the pop up is made here rather than with the unit, since damage previews make units but never perform them
    public void perform()
    {
        DamageNumberPopup popUp = null;
        GridCoords? coords = null;

        if(positions.Count > 0)
        {
            coords = positions[0];

            popUp = DamageNumberPopup.createHidden(message,
                                                    CombatGrid.getAveragePositionAt(positions),
                                                    DamageNumberPopup.getDirectionByTargetCoords(positions[0]),
                                                    AnimationTracker.getInstance().damageNumberCanvas, crit, healsTarget);
        }

        bundle = new DamageAnimationBundle(target, popUp, effectType, animationType, coords);

        DamageResultsAnimationQueue.add(bundle);
    }

    public void halt()
    {
        if(bundle != null)
        {
            bundle.discard();
            bundle = null;
        }
    }
}

public class CreateEffect : IAnimationUnit
{

    public EffectAnimationType animationType;
    public GridCoords targetLocation;
    private GameObject gameObject;

    public CreateEffect(EffectAnimationType animationType, GridCoords targetLocation)
    {
        this.animationType = animationType;
        this.targetLocation = targetLocation;

        AnimationUnitUtil.haltAllAnimationUnits.AddListener(halt);
    }

    public void perform()
    {
        AnimationData animationData = AnimationDataList.getAnimationData(animationType);

        if(animationData == null)
        {
            return;
        }

        gameObject = EffectAnimationManager.createEffect(targetLocation, animationType, animationData).gameObject;
    }

    public void halt()
    {
        //an effect destroys itself when it finishes, which Unity's null check already counts as null
        if(gameObject != null)
        {
            GameObject.Destroy(gameObject);
        }

        gameObject = null;
    }

}