#nullable enable annotations

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

//lets a SpriteRenderer and an Image be used interchangeably, by wrapping either one.
//It lists everything this project does with either of them. A member the wrapped type has no equivalent for does nothing,
//or returns a neutral default, so shared code never has to check which of the two it was given
public abstract class GraphicRenderer
{
    //a wrapper outlives the graphic it wraps, so comparing it to null doesn't notice when Unity has destroyed the graphic
    public static bool exists(GraphicRenderer? renderer)
    {
        return renderer != null && renderer.graphicExists;
    }

    protected abstract bool graphicExists { get; }

    #region Used on both
    public abstract GameObject gameObject { get; }
    public abstract Transform transform { get; }

    public abstract Sprite sprite { get; set; }
    public abstract Color color { get; set; }

    //reading this gives the graphic its own copy of the material, so changing it leaves other graphics alone
    public abstract Material material { get; set; }

    public abstract bool enabled { get; set; }
    #endregion

    #region Used on SpriteRenderers only
    //the material without making a copy, so changing it changes every graphic that shares it
    public abstract Material sharedMaterial { get; set; }

    public abstract bool flipX { get; set; }
    public abstract bool flipY { get; }

    public abstract int sortingLayerID { get; set; }
    public abstract string sortingLayerName { set; }
    public abstract int sortingOrder { get; set; }
    public abstract SpriteSortPoint spriteSortPoint { get; set; }

    public abstract SpriteMaskInteraction maskInteraction { get; set; }
    public abstract bool forceRenderingOff { get; set; }

    //only read through the base Renderer type, by VirtualInputDriver
    public abstract Bounds bounds { get; }

    //SpriteRenderer's own version hands the callback a SpriteRenderer
    public abstract void RegisterSpriteChangeCallback(UnityAction<GraphicRenderer> callback);
    #endregion

    #region Used on Images only
    //null on an object with an ordinary Transform
    public abstract RectTransform? rectTransform { get; }

    public abstract float alphaHitTestMinimumThreshold { set; }

    //overridden by CutOutMaskUI
    public abstract Material materialForRendering { get; }

    public abstract void SetMaterialDirty();

    //only called through the base Graphic type, by MultiTargetButton
    public abstract void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha);
    #endregion
}
