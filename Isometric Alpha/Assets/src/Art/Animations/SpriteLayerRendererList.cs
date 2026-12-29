using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class SpriteLayerRendererList : MonoBehaviour, IColorSchemaTarget
{
    private static readonly int blackBorderSizeXID = Shader.PropertyToID("_BlackBorderSizeX");
    private static readonly int blackBorderSizeYID = Shader.PropertyToID("_BlackBorderSizeY");
    private static readonly int colorOutlineSizeXID = Shader.PropertyToID("_ColorOutlineSizeX");
    private static readonly int colorOutlineSizeYID = Shader.PropertyToID("_ColorOutlineSizeY");

    private static readonly int blackBorderColorID = Shader.PropertyToID("_BlackBorderColor");
    private static readonly int outlineColorID = Shader.PropertyToID("_OutlineColor");

    private static readonly int mainTextureID = Shader.PropertyToID("_MainTex");

    //the outline shader has one texture slot per character layer, named after the layer
    private static readonly Dictionary<SpriteLayer, int> layerTextureIDs = getLayerTextureIDs();

    private static Dictionary<SpriteLayer, int> getLayerTextureIDs()
    {
        Dictionary<SpriteLayer, int> textureIDs = new Dictionary<SpriteLayer, int>();

        foreach(SpriteLayer layer in EnumUtil.CharacterSpriteLayers)
        {
            textureIDs[layer] = Shader.PropertyToID("_" + layer.ToString());
        }

        return textureIDs;
    }

    //each layer is drawn by an Image or a SpriteRenderer, and the Image is used when both are given.
    //Prefabs saved before the SpriteRenderers were renamed still hold the former names
    #region SpriteRenderers
    [Header("Sprite Renderers (world prefabs)")]
    [SerializeField,FormerlySerializedAs("outlineRenderer")]
    private SpriteRenderer outlineSpriteRenderer;
    [SerializeField, FormerlySerializedAs("shieldBackRenderer")]
    private SpriteRenderer shieldBackSpriteRenderer;
    [SerializeField, FormerlySerializedAs("weaponBackRenderer"), FormerlySerializedAs("weaponRenderer")]
    private SpriteRenderer weaponBackSpriteRenderer;
    [SerializeField, FormerlySerializedAs("cloakBackRenderer")]
    private SpriteRenderer cloakBackSpriteRenderer;
    [SerializeField, FormerlySerializedAs("bodyRenderer")]
    private SpriteRenderer bodySpriteRenderer;
    [SerializeField, FormerlySerializedAs("cloakFrontRenderer"), FormerlySerializedAs("cloakRenderer")]
    private SpriteRenderer cloakFrontSpriteRenderer;
    [SerializeField, FormerlySerializedAs("faceRenderer")]
    private SpriteRenderer faceSpriteRenderer;
    [SerializeField, FormerlySerializedAs("hairRenderer")]
    private SpriteRenderer hairSpriteRenderer;
    [SerializeField, FormerlySerializedAs("weaponFrontRenderer")]
    private SpriteRenderer weaponFrontSpriteRenderer;
    [SerializeField, FormerlySerializedAs("shieldFrontRenderer")]
    private SpriteRenderer shieldFrontSpriteRenderer;
    //optional, and deliberately never falls back to the body: only prefabs that sit in the terrain have one
    [SerializeField, FormerlySerializedAs("terrainRenderer")]
    private SpriteRenderer terrainSpriteRenderer;
    #endregion

    #region Images
    [Space(30, order = 0)]
    [Header("Images (UI prefabs, used over a Sprite Renderer if both are set)", order = 1)]
    [SerializeField]
    private Image outlineImage;
    [SerializeField]
    private Image shieldBackImage;
    [SerializeField]
    private Image weaponBackImage;
    [SerializeField]
    private Image cloakBackImage;
    [SerializeField]
    private Image bodyImage;
    [SerializeField]
    private Image cloakFrontImage;
    [SerializeField]
    private Image faceImage;
    [SerializeField]
    private Image hairImage;
    [SerializeField]
    private Image weaponFrontImage;
    [SerializeField]
    private Image shieldFrontImage;
    [SerializeField]
    private Image terrainImage;
    #endregion

    //wrappers around whichever graphic each of these was given, made in Awake. The outline and terrain are null without one
    private GraphicRenderer outlineRenderer;
    private GraphicRenderer bodyRenderer;
    private GraphicRenderer terrainRenderer;

    private bool instantiated = false;
    private Dictionary<SpriteLayer, GraphicRenderer> spriteLayers;

    [Space(30, order = 0)]
    [Header("Collider", order = 1)]
    public PolygonCollider2D bodyCollider;

    public void Awake()
    {
        if(instantiated)
        {
            return;
        }

        outlineRenderer = createGraphicRenderer(outlineImage, outlineSpriteRenderer);
        bodyRenderer = createGraphicRenderer(bodyImage, bodySpriteRenderer);
        terrainRenderer = createGraphicRenderer(terrainImage, terrainSpriteRenderer);

        spriteLayers = new Dictionary<SpriteLayer, GraphicRenderer>()
        {
            [SpriteLayer.Body] = bodyRenderer,

            [SpriteLayer.Shield_Back] = orBody(shieldBackImage, shieldBackSpriteRenderer),
            [SpriteLayer.Weapon_Back] = orBody(weaponBackImage, weaponBackSpriteRenderer),
            [SpriteLayer.Cloak_Back] = orBody(cloakBackImage, cloakBackSpriteRenderer),
            [SpriteLayer.Cloak_Front] = orBody(cloakFrontImage, cloakFrontSpriteRenderer),
            [SpriteLayer.Face] = orBody(faceImage, faceSpriteRenderer),
            [SpriteLayer.Hair] = orBody(hairImage, hairSpriteRenderer),
            [SpriteLayer.Weapon_Front] = orBody(weaponFrontImage, weaponFrontSpriteRenderer),
            [SpriteLayer.Shield_Front] = orBody(shieldFrontImage, shieldFrontSpriteRenderer),

            [SpriteLayer.Terrain] = terrainRenderer
        };

        foreach(GraphicRenderer renderer in allRenderers)
        {
            renderer.RegisterSpriteChangeCallback(onSpriteChange);
        }


        foreach(GraphicRenderer renderer in allRenderers)
        {
            registeredBehaviours[renderer] = new Dictionary<Component, List<RegisterBehaviour>>();
        }

        if(bodyCollider != null)
        {
            registerBehaviour(SpriteLayer.Body, this, () => RendererUtil.updatePolygonCollider(bodyRenderer, bodyCollider));
        }

        if(GraphicRenderer.exists(outlineRenderer))
        {
            //the prefab's outline renderer starts enabled, which would run the outline shader for nothing until the first removeOutline
            outlineRenderer.enabled = false;

            foreach(SpriteLayer layer in EnumUtil.CharacterSpriteLayers)
            {
                GraphicRenderer renderer = spriteLayers[layer];

                if(!outlineTextureIDs.ContainsKey(renderer))
                {
                    outlineTextureIDs[renderer] = new List<int>();
                }

                outlineTextureIDs[renderer].Add(layerTextureIDs[layer]);
            }
        }

        instantiated = true;
    }

    //null when neither is given
    private static GraphicRenderer createGraphicRenderer(Image image, SpriteRenderer spriteRenderer)
    {
        if(image != null)
        {
            return new ImageGraphicRenderer(image);
        }

        if(spriteRenderer != null)
        {
            return new SpriteGraphicRenderer(spriteRenderer);
        }

        return null;
    }

    //a missing layer shares the body's own wrapper, as layers are compared by wrapper to tell when one is standing in
    private GraphicRenderer orBody(Image image, SpriteRenderer spriteRenderer)
    {
        return createGraphicRenderer(image, spriteRenderer) ?? bodyRenderer;
    }

    //null when the prefab has no terrain renderer
    public GraphicRenderer this[SpriteLayer layer]
    {
        get {
                return spriteLayers[layer];
            }
    }

    public bool hasTerrainRenderer { get { return GraphicRenderer.exists(terrainRenderer); } }

    //the renderers that make up the character's appearance, which leaves out the terrain renderer
    private IEnumerable<GraphicRenderer> characterRenderers
    {
        get
        {
            foreach(SpriteLayer layer in EnumUtil.CharacterSpriteLayers)
            {
                yield return spriteLayers[layer];
            }
        }
    }

    private IEnumerable<GraphicRenderer> allRenderers
    {
        get
        {
            foreach(GraphicRenderer renderer in characterRenderers)
            {
                yield return renderer;
            }

            if(GraphicRenderer.exists(terrainRenderer))
            {
                yield return terrainRenderer;
            }
        }
    }

    public void setFlipX(bool flip)
    {
        //flipping doesn't fire the sprite change callback, so the collider has to be rebuilt here
        bool bodyFlipChanged = bodyRenderer.flipX != flip;

        //the terrain sprite belongs to the map rather than the character, so it keeps its own facing
        foreach(GraphicRenderer renderer in characterRenderers)
        {
            renderer.flipX = flip;
        }

        if(GraphicRenderer.exists(outlineRenderer))
        {
            outlineRenderer.flipX = flip;
        }

        if(bodyFlipChanged && bodyCollider != null)
        {
            RendererUtil.updatePolygonCollider(bodyRenderer, bodyCollider);
        }
    }

    //the terrain renderer's visibility is owned by the terrain state, so these leave it alone
    public void setToSingleLayer(SpriteLayer spriteLayer)
    {
        GraphicRenderer singleRenderer = spriteLayers[spriteLayer];

        foreach(SpriteLayer layer in EnumUtil.CharacterSpriteLayers)
        {
            GraphicRenderer renderer = spriteLayers[layer];

            //compared by renderer, as a missing layer stands in on the body's
            if(renderer == singleRenderer)
            {
                renderer.enabled = true;
                continue;
            }

            renderer.enabled = false;

            //a disabled layer still hands its sprite to the outline, so whatever an earlier appearance left on it is dropped
            renderer.sprite = null;
        }
    }

    //pushing the body back on z lets the colliders of anything overlapping it win the mouse hover
    public void decreaseBodyColliderPriority()
    {
        Vector3 localPosition = bodyRenderer.transform.localPosition;

        localPosition.z = lowBodyColliderPriorityZ;

        bodyRenderer.transform.localPosition = localPosition;
    }

    private const float lowBodyColliderPriorityZ = 1f;

    public void enableAllLayers()
    {
        setAllLayersEnabled(true);
    }

    public void disableAllLayers()
    {
        setAllLayersEnabled(false);
    }

    private void setAllLayersEnabled(bool enabled)
    {
        foreach(GraphicRenderer renderer in characterRenderers)
        {
            renderer.enabled = enabled;
        }
    }

    public void setBodyColliderEnabled(bool enabled)
    {
        if(bodyCollider != null)
        {
            bodyCollider.enabled = enabled;
        }
    }

    //hands the character layers to another parent and Unity layer, so they can be drawn somewhere other than where the character stands.
    //Their local positions and scales are kept, so they stack the same way under the new parent.
    //The outline and terrain renderers stay where they are
    public void moveCharacterLayers(Transform parent, int layer)
    {
        //a missing layer stands in on the body's renderer, so the body would otherwise be moved more than once
        HashSet<GraphicRenderer> moved = new HashSet<GraphicRenderer>();

        foreach(GraphicRenderer renderer in characterRenderers)
        {
            if(moved.Add(renderer))
            {
                renderer.transform.SetParent(parent, false);
                renderer.gameObject.layer = layer;
            }
        }
    }

    public void setAlpha(float alpha)
    {
        foreach(GraphicRenderer renderer in characterRenderers)
        {
            Color color = renderer.color;
            color.a = alpha;
            renderer.color = color;
        }
    }

    #region IColorSchemaTarget
    //a missing layer stands in on the body's renderer, and is left out so its colors don't overwrite the body's
    public Material getColorSchemaMaterial(SpriteLayer layer)
    {
        GraphicRenderer renderer = spriteLayers[layer];

        if(!GraphicRenderer.exists(renderer) || (layer != SpriteLayer.Body && renderer == bodyRenderer))
        {
            return null;
        }

        return renderer.material;
    }

    //changing a material's values doesn't tell a canvas to redraw
    public void onColorSchemaMaterialsChanged()
    {
        foreach(GraphicRenderer renderer in characterRenderers)
        {
            renderer.SetMaterialDirty();
        }
    }
    #endregion

    #region Canvas
    //where each renderer's sprite sits on the body frame. A renderer that was never placed isn't in here, and fills the frame
    private readonly Dictionary<GraphicRenderer, CanvasPlacement> placements = new();

    private CanvasPlacement getPlacement(GraphicRenderer renderer)
    {
        return placements.TryGetValue(renderer, out CanvasPlacement placement) ? placement : CanvasPlacement.identity;
    }

    //sets a layer's sprite along with where it sits on the body frame, for layers that may be drawn on a small canvas
    public void setLayerSprite(SpriteLayer layer, Sprite sprite, CanvasPlacement placement)
    {
        GraphicRenderer renderer = spriteLayers[layer];

        //a layer standing in on the body renderer is drawn as the body, which always fills its own frame
        if(renderer == bodyRenderer)
        {
            renderer.sprite = sprite;
            return;
        }

        bool spriteChanged = renderer.sprite != sprite;
        bool placementChanged = !placement.Equals(getPlacement(renderer));

        //animations set their sprites on every rendered frame, so most calls change nothing
        if(!spriteChanged && !placementChanged)
        {
            return;
        }

        //a layer that only ever fills the frame never gets here, so it isn't given its own material for nothing
        if(placementChanged)
        {
            placements[renderer] = placement;

            renderer.transform.localScale = placement.scale;

            Material material = renderer.material;

            material.SetTextureScale(mainTextureID, placement.layerTiling);
            material.SetTextureOffset(mainTextureID, placement.layerOffset);

            renderer.SetMaterialDirty();
        }

        if(spriteChanged)
        {
            renderer.sprite = sprite;
        } else
        {
            //moving the same sprite doesn't fire the sprite change callback, so the outline is told here
            updateOutlineLayer(renderer);
        }
    }
    #endregion


    #region Outline
    //which of the outline shader's texture slots each renderer fills. A renderer standing in for missing layers fills several
    private readonly Dictionary<GraphicRenderer, List<int>> outlineTextureIDs = new();

    //fetched on the first createOutline, so a character that's never outlined doesn't get its own material instance
    private Material outlineMaterial;
    private Color outlineColor;
    private float outlineSizeMod;

    //true while the outline is showing, which is when each sprite change has to be copied onto it
    private bool outlineActive = false;
    //false once a sprite changes while the outline is hidden, so the next createOutline knows to copy every layer again
    private bool outlineSynced = false;

    public void createOutline(Color color, float sizeMod = 4f)
    {
        if(!GraphicRenderer.exists(outlineRenderer) || bodyRenderer.sprite == null)
        {
            return;
        }

        if(outlineMaterial == null)
        {
            outlineMaterial = outlineRenderer.material;
        }

        if(!outlineSynced || sizeMod != outlineSizeMod)
        {
            outlineSizeMod = sizeMod;

            matchOutlineToBodySprite();

            foreach(KeyValuePair<GraphicRenderer, List<int>> kvp in outlineTextureIDs)
            {
                setOutlineTextures(kvp.Key, kvp.Value);
            }

            outlineMaterial.SetColor(blackBorderColorID, Color.black);

            outlineSynced = true;
        }

        outlineColor = color;
        outlineMaterial.SetColor(outlineColorID, color);

        //neither of these fires the sprite change callback when changed directly on the body, so they're copied on every call
        outlineRenderer.flipX = bodyRenderer.flipX;
        outlineRenderer.sortingLayerID = bodyRenderer.sortingLayerID;
        outlineRenderer.sortingOrder = bodyRenderer.sortingOrder;

        outlineRenderer.enabled = true;
        outlineActive = true;
    }

    public void removeOutline()
    {
        if(!GraphicRenderer.exists(outlineRenderer))
        {
            return;
        }

        outlineRenderer.enabled = false;
        outlineActive = false;
    }

    public Color getOutlineColor()
    {
        return outlineColor;
    }

    private void updateOutlineLayer(GraphicRenderer renderer)
    {
        if(outlineActive)
        {
            syncOutlineLayer(renderer);
        } else
        {
            outlineSynced = false;
        }
    }

    //copies one renderer's new sprite onto the outline. Runs inside the sprite change callback, ahead of the
    //registered behaviours, so it must never throw
    private void syncOutlineLayer(GraphicRenderer renderer)
    {
        //the terrain renderer isn't part of the outline
        if(!outlineTextureIDs.TryGetValue(renderer, out List<int> textureIDs))
        {
            return;
        }

        if(renderer == bodyRenderer)
        {
            matchOutlineToBodySprite();
        }

        setOutlineTextures(renderer, textureIDs);
    }

    //the outline's own sprite is blank, and only lends the body frame's rect for every layer's texture to be sampled at
    private void matchOutlineToBodySprite()
    {
        Sprite bodySprite = bodyRenderer.sprite;

        if(bodySprite == null)
        {
            return;
        }

        outlineRenderer.sprite = SpriteUtil.createBlankSpriteFromTemplate(bodySprite);

        //the sizes are in UV space, so they change whenever the body moves to a texture of a different size
        float sizeX = outlineSizeMod/bodySprite.texture.width;
        float sizeY = outlineSizeMod/bodySprite.texture.height;

        outlineMaterial.SetFloat(blackBorderSizeXID, sizeX/4f);
        outlineMaterial.SetFloat(blackBorderSizeYID, sizeY/4f);
        outlineMaterial.SetFloat(colorOutlineSizeXID, sizeX);
        outlineMaterial.SetFloat(colorOutlineSizeYID, sizeY);
    }

    private void setOutlineTextures(GraphicRenderer renderer, List<int> textureIDs)
    {
        Sprite sprite = renderer.sprite;

        //a layer left without a sprite adds nothing to the outline, so the outline's own blank texture stands in for it
        Texture texture = sprite != null ? sprite.texture : outlineRenderer.sprite.texture;

        //the blank texture is the size of the body's, so it's sampled the way a layer that fills the frame is
        CanvasPlacement placement = sprite != null ? getPlacement(renderer) : CanvasPlacement.identity;

        foreach(int textureID in textureIDs)
        {
            outlineMaterial.SetTexture(textureID, texture);
            outlineMaterial.SetTextureScale(textureID, placement.outlineTiling);
            outlineMaterial.SetTextureOffset(textureID, placement.outlineOffset);
        }
    }

    #endregion

    #region Terrain
    //only prefabs with a terrain renderer take part, so the player's own renderer list is never touched by this
    private void OnEnable()
    {
        if(!GraphicRenderer.exists(terrainRenderer))
        {
            return;
        }

        TerrainVisibilityManager.OnTerrainVisibilityChange.AddListener(applyTerrainState);
        applyTerrainState(TerrainVisibilityManager.currentTerrainHiddenState);
    }

    private void OnDisable()
    {
        TerrainVisibilityManager.OnTerrainVisibilityChange.RemoveListener(applyTerrainState);
    }

    public void setTerrainSprite(Sprite sprite)
    {
        if(!GraphicRenderer.exists(terrainRenderer))
        {
            return;
        }

        terrainRenderer.sprite = sprite;
        applyTerrainState(TerrainVisibilityManager.currentTerrainHiddenState);
    }

    //the character layers act like terrain tilemaps and the terrain layer like a shown-while-terrain-hidden tilemap,
    //mirroring what TerrainVisibilityManager does to the map itself.
    //forceRenderingOff hides the character layers without disturbing which of them setToSingleLayer enabled
    private void applyTerrainState(TerrainHiddenState terrainState)
    {
        if(!GraphicRenderer.exists(terrainRenderer))
        {
            return;
        }

        if(terrainRenderer.sprite == null)
        {
            setCharacterTerrainVisibility(true, SpriteMaskInteraction.None);
            terrainRenderer.enabled = false;
            return;
        }

        switch(terrainState)
        {
            case TerrainHiddenState.BehindTerrain:
                setCharacterTerrainVisibility(true, SpriteMaskInteraction.VisibleOutsideMask);

                terrainRenderer.enabled = true;
                terrainRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                break;
            case TerrainHiddenState.TerrainHidden:
                setCharacterTerrainVisibility(false, SpriteMaskInteraction.None);

                terrainRenderer.enabled = true;
                terrainRenderer.maskInteraction = SpriteMaskInteraction.None;
                break;
            default:
                setCharacterTerrainVisibility(true, SpriteMaskInteraction.None);

                terrainRenderer.enabled = false;
                break;
        }
    }

    private void setCharacterTerrainVisibility(bool visible, SpriteMaskInteraction maskInteraction)
    {
        foreach(GraphicRenderer renderer in characterRenderers)
        {
            renderer.forceRenderingOff = !visible;
            renderer.maskInteraction = maskInteraction;
        }
    }
    #endregion

    private Dictionary<GraphicRenderer, Dictionary<Component, List<RegisterBehaviour>>> registeredBehaviours = new();

    public void registerBehaviour(SpriteLayer layer, Component component, RegisterBehaviour behaviour)
    {
        if(!registeredBehaviours[spriteLayers[layer]].ContainsKey(component))
        {
            registeredBehaviours[spriteLayers[layer]][component] = new List<RegisterBehaviour>(); 
        } 

        registeredBehaviours[spriteLayers[layer]][component].Add(behaviour);
    }

    // public void UnregisterBehaviour(SpriteLayer layer, Component component, RegisterBehaviour behaviour)
    // {
    //     if(!registeredBehaviours[spriteLayers[layer]].ContainsKey(component))
    //     {
    //         registeredBehaviours[spriteLayers[layer]][component] = new List<RegisterBehaviour>(); 
    //     } 
    // }

    public void unregisterComponent(SpriteLayer layer, Component component)
    {
        if(!registeredBehaviours[spriteLayers[layer]].ContainsKey(component))
        {
            return;
        } 

        registeredBehaviours[spriteLayers[layer]].Remove(component);
    }

    private void onSpriteChange(GraphicRenderer renderer)
    {
        updateOutlineLayer(renderer);

        foreach(List<RegisterBehaviour> behaviours in registeredBehaviours[renderer].Values)
        {
            foreach(RegisterBehaviour behaviour in behaviours)
            {
                behaviour();
            }
        }
    }

}
