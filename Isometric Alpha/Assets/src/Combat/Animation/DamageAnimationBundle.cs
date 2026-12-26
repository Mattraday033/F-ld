using UnityEngine;

//everything shown when one hit lands. Any part can be left out, and only the parts it was given are played
public class DamageAnimationBundle
{
    public readonly Stats target;
    public readonly DamageNumberPopup popUp;
    public readonly EffectAnimationType? effectType;
    public readonly CharacterAnimationType animationType;

    //stored up front, since the target may be off the grid by the time this is played. Null when there's no cell to use
    public readonly GridCoords? coords;

    //popUp should come from DamageNumberPopup.createHidden, so it doesn't start moving before this is played
    public DamageAnimationBundle(Stats target,
                                    DamageNumberPopup popUp = null,
                                    EffectAnimationType? effectType = null,
                                    CharacterAnimationType animationType = CharacterAnimationType.None,
                                    GridCoords? coords = null)
    {
        this.target = target;
        this.popUp = popUp;
        this.effectType = effectType;
        this.animationType = animationType;

        if(coords.HasValue)
        {
            this.coords = coords;
        } else if(target != null && target.positions != null && target.positions.Count > 0)
        {
            this.coords = target.positions[0];
        }
    }

    private bool discarded = false;

    public void play()
    {
        if(discarded)
        {
            return;
        }

        deployPopUp();
        createEffect();
        playCharacterAnimation();
    }

    private void deployPopUp()
    {
        if(popUp != null)
        {
            popUp.setToVisible();
        }
    }

    private void createEffect()
    {
        if(!effectType.HasValue || !coords.HasValue)
        {
            return;
        }

        //null for Default, and for any type without an animation
        AnimationData animationData = AnimationDataList.getAnimationData(effectType.Value);

        if(animationData == null)
        {
            return;
        }

        EffectAnimationManager.createEffect(coords.Value, effectType.Value, animationData, skipLeadIn: true);
    }

    private void playCharacterAnimation()
    {
        if(animationType == CharacterAnimationType.None || target == null)
        {
            return;
        }

        //copied, since each Combatant takes itself out of the list as it's destroyed
        foreach(Combatant combatant in target.combatants.ToArray())
        {
            if(combatant != null && combatant.animationManager != null)
            {
                combatant.animationManager.playAnimation(animationType);
            }
        }
    }

    //stops the bundle from being played, and destroys its pop up, which would otherwise stay hidden on the canvas
    public void discard()
    {
        discarded = true;

        if(popUp != null)
        {
            Object.Destroy(popUp.gameObject);
        }
    }
}
