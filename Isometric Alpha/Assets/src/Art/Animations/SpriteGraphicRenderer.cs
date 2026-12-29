#nullable enable annotations

using UnityEngine;
using UnityEngine.Events;

public class SpriteGraphicRenderer : GraphicRenderer
{
    private readonly SpriteRenderer _SpriteRenderer;

    //for code that only works on world sprites
    public SpriteRenderer spriteRenderer => _SpriteRenderer;

    public SpriteGraphicRenderer(SpriteRenderer renderer)
    {
        _SpriteRenderer = renderer;
    }

    protected override bool graphicExists { get { return spriteRenderer != null; } }

    #region Used on both
    public override GameObject gameObject { get { return spriteRenderer.gameObject; } }
    public override Transform transform { get { return spriteRenderer.transform; } }

    public override Sprite sprite
    {
        get { return spriteRenderer.sprite; }
        set { spriteRenderer.sprite = value; }
    }

    public override Color color
    {
        get { return spriteRenderer.color; }
        set { spriteRenderer.color = value; }
    }

    public override Material material
    {
        get { return spriteRenderer.material; }
        set { spriteRenderer.material = value; }
    }

    public override bool enabled
    {
        get { return spriteRenderer.enabled; }
        set { spriteRenderer.enabled = value; }
    }
    #endregion

    #region Used on SpriteRenderers only
    public override Material sharedMaterial
    {
        get { return spriteRenderer.sharedMaterial; }
        set { spriteRenderer.sharedMaterial = value; }
    }

    public override bool flipX
    {
        get { return spriteRenderer.flipX; }
        set { spriteRenderer.flipX = value; }
    }

    public override bool flipY { get { return spriteRenderer.flipY; } }

    public override int sortingLayerID
    {
        get { return spriteRenderer.sortingLayerID; }
        set { spriteRenderer.sortingLayerID = value; }
    }

    public override string sortingLayerName { set { spriteRenderer.sortingLayerName = value; } }

    public override int sortingOrder
    {
        get { return spriteRenderer.sortingOrder; }
        set { spriteRenderer.sortingOrder = value; }
    }

    public override SpriteSortPoint spriteSortPoint
    {
        get { return spriteRenderer.spriteSortPoint; }
        set { spriteRenderer.spriteSortPoint = value; }
    }

    public override SpriteMaskInteraction maskInteraction
    {
        get { return spriteRenderer.maskInteraction; }
        set { spriteRenderer.maskInteraction = value; }
    }

    public override bool forceRenderingOff
    {
        get { return spriteRenderer.forceRenderingOff; }
        set { spriteRenderer.forceRenderingOff = value; }
    }

    public override Bounds bounds { get { return spriteRenderer.bounds; } }

    public override void RegisterSpriteChangeCallback(UnityAction<GraphicRenderer> callback)
    {
        spriteRenderer.RegisterSpriteChangeCallback(changedRenderer => callback(this));
    }
    #endregion

    #region Used on Images only
    public override RectTransform? rectTransform { get { return spriteRenderer.transform as RectTransform; } }

    //sprites aren't clicked through the UI, so there is no hit test to adjust
    public override float alphaHitTestMinimumThreshold { set { } }

    public override Material materialForRendering { get { return spriteRenderer.sharedMaterial; } }

    public override void SetMaterialDirty()
    {
        //Empty on purpose, a SpriteRenderer picks up changes to its material on its own
    }

    public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
    {
        //Empty on purpose, only UI graphics have a second color to fade
    }
    #endregion
}
