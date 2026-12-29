#nullable enable annotations

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

//wraps an Image, and with its helper fills in what a SpriteRenderer does that an Image doesn't
public class ImageGraphicRenderer : GraphicRenderer
{
    private readonly Image _Image;

    //for code that only works on the UI
    public Image image => _Image;

    private readonly ImageGraphicHelper helper;

    public ImageGraphicRenderer(Image image)
    {
        _Image = image;
        helper = ImageGraphicHelper.getHelper(image);
    }

    protected override bool graphicExists { get { return image != null; } }

    #region Used on both
    public override GameObject gameObject { get { return image.gameObject; } }
    public override Transform transform { get { return image.transform; } }

    private UnityAction<GraphicRenderer> onSpriteChange;

    public override Sprite sprite
    {
        get { return image.sprite; }
        set
        {
            bool spriteChanged = image.sprite != value;

            image.sprite = value;
            helper.spriteCleared = value == null;

            if(spriteChanged)
            {
                matchRectToSprite();
                onSpriteChange?.Invoke(this);
            }
        }
    }

    //a SpriteRenderer takes its size and pivot from its sprite, where an Image stretches the sprite over whatever rect it has.
    //The size is in world units like a SpriteRenderer's, so a character on a canvas is resized by scaling its root
    private void matchRectToSprite()
    {
        Sprite newSprite = image.sprite;

        if(newSprite == null)
        {
            return;
        }

        Vector2 spriteSize = newSprite.rect.size;
        RectTransform imageRect = image.rectTransform;

        imageRect.pivot = newSprite.pivot / spriteSize;
        imageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, spriteSize.x / newSprite.pixelsPerUnit);
        imageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, spriteSize.y / newSprite.pixelsPerUnit);
    }

    public override Color color
    {
        get { return image.color; }
        set { image.color = value; }
    }

    public override Material material
    {
        get { return helper.getOwnMaterial(); }
        set { image.material = value; }
    }

    public override bool enabled
    {
        get { return image.enabled; }
        set { image.enabled = value; }
    }
    #endregion

    #region Used on SpriteRenderers only
    public override Material sharedMaterial
    {
        get { return image.material; }
        set { image.material = value; }
    }

    public override bool flipX
    {
        get { return helper.flipX; }
        set { helper.flipX = value; }
    }

    public override bool flipY { get { return false; } }

    //the UI is drawn in hierarchy order, so the sorting settings are ignored
    public override int sortingLayerID { get { return 0; } set { } }
    public override string sortingLayerName { set { } }
    public override int sortingOrder { get { return 0; } set { } }
    public override SpriteSortPoint spriteSortPoint { get { return SpriteSortPoint.Center; } set { } }

    //sprite masks don't affect the UI
    public override SpriteMaskInteraction maskInteraction { get { return SpriteMaskInteraction.None; } set { } }

    public override bool forceRenderingOff
    {
        get { return helper.forceRenderingOff; }
        set { helper.forceRenderingOff = value; }
    }

    private static readonly Vector3[] worldCorners = new Vector3[4];

    public override Bounds bounds
    {
        get
        {
            image.rectTransform.GetWorldCorners(worldCorners);

            Bounds worldBounds = new Bounds(worldCorners[0], Vector3.zero);

            foreach(Vector3 corner in worldCorners)
            {
                worldBounds.Encapsulate(corner);
            }

            return worldBounds;
        }
    }

    //Image has no event for this, so only sprites set through this wrapper are noticed
    public override void RegisterSpriteChangeCallback(UnityAction<GraphicRenderer> callback)
    {
        onSpriteChange += callback;
    }
    #endregion

    #region Used on Images only
    public override RectTransform? rectTransform { get { return image.rectTransform; } }

    public override float alphaHitTestMinimumThreshold { set { image.alphaHitTestMinimumThreshold = value; } }

    public override Material materialForRendering { get { return image.materialForRendering; } }

    public override void SetMaterialDirty()
    {
        image.SetMaterialDirty();
    }

    public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
    {
        image.CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha);
    }
    #endregion
}
