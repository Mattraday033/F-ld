#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.TextCore;

/// <summary>
/// Builds a TextMeshPro Sprite Asset holding the four Exuberance icons, so text can show them inline
/// with rich text: &lt;sprite name="RedKnife"&gt;. Each sprite is named after its IconType member.
///
/// A TMP Sprite Asset draws from a single texture, and the icons are separate PNGs, so the tool packs
/// copies of them into one atlas (a horizontal strip) next to the asset. The original icons and their
/// import settings are left untouched; edit those and run the tool again to refresh the atlas.
///
/// The asset is added to the fallback list of the Default Sprite Asset in TMP Settings (or becomes the
/// default if there is none), so every TMP text finds these sprites without per-component setup.
///
/// Re-running updates the same atlas and asset in place, keeping their GUIDs and sprite IDs, so
/// references to them survive.
/// </summary>
public static class ExuberanceSpriteAssetGenerator
{
    private static readonly IconType[] icons =
    {
        IconType.RedKnife,
        IconType.BlueShield,
        IconType.YellowThorn,
        IconType.GreenLeaf
    };

    // Outside Resources/Sprites/Icons, so IconTypeGenerator doesn't pick the atlas up as an icon.
    // Under a Resources/Sprite Assets folder, so <sprite="Exuberance Icons" name="RedKnife"> also
    // finds it by name (TMP Settings' default sprite asset path is "Sprite Assets/").
    private const string outputFolder = "Assets/Resources/Sprite Assets";
    private const string assetName = "Exuberance Icons";
    private const string atlasPath = outputFolder + "/" + assetName + ".png";
    private const string spriteAssetPath = outputFolder + "/" + assetName + ".asset";

    private const int padding = 2;

    // TMP scales a sprite so its height matches the font's ascent line. This is the share of the icon
    // that sits below the baseline, so it centres on lowercase-and-capital text rather than floating
    // above it. Fine-tune per sprite afterwards with BY in the Sprite Asset's glyph table if needed;
    // re-running the tool resets it to this value.
    private const float belowBaselineShare = 0.15f;

    // How much larger than the font's ascent line the icons are drawn inline (1.3 = 30% larger).
    // Stored as each sprite character's Scale, which re-running the tool resets to this value.
    private const float inlineScale = 1.3f;

    private const string spriteAssetVersion = "1.1.0";
    private const string spriteShaderName = "TextMeshPro/Sprite";

    [MenuItem("Tools/Sprites/Regenerate Exuberance TMP Sprite Asset")]
    public static void Generate()
    {
        if(TMP_Settings.instance == null)
        {
            Debug.LogError("[ExuberanceSpriteAssetGenerator] TMP Settings not found. Import the TMP Essential Resources first.");
            return;
        }

        if(!tryLoadIconPixels(out List<Texture2D> sources))
        {
            return;
        }

        Rect[] spriteRects = writeAtlas(sources);

        foreach(Texture2D source in sources)
        {
            Object.DestroyImmediate(source);
        }

        configureAtlasImporter(spriteRects);

        Texture2D atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(atlasPath);
        TMP_SpriteAsset spriteAsset = createOrUpdateSpriteAsset(atlas);
        registerWithTMPSettings(spriteAsset);

        AssetDatabase.SaveAssets();
        TMPro_EventManager.ON_SPRITE_ASSET_PROPERTY_CHANGED(true, spriteAsset);

        Debug.Log("[ExuberanceSpriteAssetGenerator] Wrote " + spriteAssetPath + " with sprites: " + string.Join(", ", icons.Select(icon => icon.ToString())), spriteAsset);
    }

    /// <summary>
    /// Readable copies of each icon, decoded straight from the PNG on disk: the imported textures
    /// aren't readable and may be compressed, and this needs neither changing nor a lossy copy.
    /// </summary>
    private static bool tryLoadIconPixels(out List<Texture2D> sources)
    {
        sources = new List<Texture2D>();

        foreach(IconType icon in icons)
        {
            Sprite sprite = IconSpriteList.getSprite(icon);

            if(sprite == null)
            {
                Debug.LogError("[ExuberanceSpriteAssetGenerator] No sprite for IconType." + icon + ". Run Tools > Sprites > Regenerate IconType and try again.");
                return false;
            }

            string sourcePath = AssetDatabase.GetAssetPath(sprite.texture);
            Texture2D copy = new Texture2D(2, 2, TextureFormat.RGBA32, false);

            if(!copy.LoadImage(File.ReadAllBytes(sourcePath)))
            {
                Debug.LogError("[ExuberanceSpriteAssetGenerator] Could not decode " + sourcePath + ". Only PNG and JPG icons are supported.");
                Object.DestroyImmediate(copy);
                return false;
            }

            sources.Add(copy);
        }

        return true;
    }

    /// <summary>
    /// Lays the icons out left to right in one strip, with transparent padding around each so
    /// bilinear filtering doesn't bleed neighbours into each other, and saves it as a PNG.
    /// Returns each icon's pixel rect in the atlas, in icon order.
    /// </summary>
    private static Rect[] writeAtlas(List<Texture2D> sources)
    {
        int width = padding + sources.Sum(source => source.width + padding);
        int height = sources.Max(source => source.height) + padding * 2;

        Texture2D atlas = new Texture2D(width, height, TextureFormat.RGBA32, false);
        atlas.SetPixels32(new Color32[width * height]);

        Rect[] spriteRects = new Rect[sources.Count];
        int x = padding;

        for(int i = 0; i < sources.Count; i++)
        {
            Texture2D source = sources[i];
            atlas.SetPixels32(x, padding, source.width, source.height, source.GetPixels32());
            spriteRects[i] = new Rect(x, padding, source.width, source.height);
            x += source.width + padding;
        }

        atlas.Apply();

        Directory.CreateDirectory(outputFolder);
        File.WriteAllBytes(atlasPath, atlas.EncodeToPNG());
        Object.DestroyImmediate(atlas);

        AssetDatabase.ImportAsset(atlasPath, ImportAssetOptions.ForceUpdate);

        return spriteRects;
    }

    /// <summary>
    /// Imports the atlas as a Multiple-mode sprite sheet with one slice per icon, named after its
    /// IconType. A slice keeps its sprite ID across runs when its name is unchanged.
    /// </summary>
    private static void configureAtlasImporter(Rect[] spriteRects)
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(atlasPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.filterMode = sourceFilterMode();
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
        factory.Init();
        ISpriteEditorDataProvider dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
        dataProvider.InitSpriteEditorDataProvider();

        Dictionary<string, GUID> existingIds = dataProvider.GetSpriteRects().ToDictionary(rect => rect.name, rect => rect.spriteID);

        SpriteRect[] slices = new SpriteRect[icons.Length];

        for(int i = 0; i < icons.Length; i++)
        {
            string spriteName = icons[i].ToString();

            slices[i] = new SpriteRect
            {
                name = spriteName,
                spriteID = existingIds.TryGetValue(spriteName, out GUID id) ? id : GUID.Generate(),
                rect = spriteRects[i],
                alignment = SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f)
            };
        }

        dataProvider.SetSpriteRects(slices);

        ISpriteNameFileIdDataProvider nameFileIdProvider = dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        nameFileIdProvider.SetNameFileIdPairs(slices.Select(slice => new SpriteNameFileIdPair(slice.name, slice.spriteID)));

        dataProvider.Apply();
        importer.SaveAndReimport();
    }

    /// <summary>
    /// Matches the atlas' filtering to the original icons', so inline icons look like the ones the
    /// rest of the UI shows.
    /// </summary>
    private static FilterMode sourceFilterMode()
    {
        string sourcePath = AssetDatabase.GetAssetPath(IconSpriteList.getSprite(icons[0]).texture);

        if(AssetImporter.GetAtPath(sourcePath) is TextureImporter sourceImporter)
        {
            return sourceImporter.filterMode;
        }

        return FilterMode.Bilinear;
    }

    private static TMP_SpriteAsset createOrUpdateSpriteAsset(Texture2D atlas)
    {
        TMP_SpriteAsset spriteAsset = AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>(spriteAssetPath);

        if(spriteAsset == null)
        {
            spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();

            // Must be set before the material: TMP treats a sprite asset with a material and no
            // version as a pre-1.1.0 asset and "upgrades" it, which rebuilds the tables from the
            // legacy sprite list (empty here). The setter is internal, hence SerializedObject.
            SerializedObject serializedAsset = new SerializedObject(spriteAsset);
            serializedAsset.FindProperty("m_Version").stringValue = spriteAssetVersion;
            serializedAsset.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.CreateAsset(spriteAsset, spriteAssetPath);
        }

        spriteAsset.spriteSheet = atlas;

        if(spriteAsset.material == null)
        {
            Material material = new Material(Shader.Find(spriteShaderName));
            material.name = assetName + " Material";
            AssetDatabase.AddObjectToAsset(material, spriteAsset);
            spriteAsset.material = material;
        }

        spriteAsset.material.mainTexture = atlas;
        EditorUtility.SetDirty(spriteAsset.material);

        fillSpriteTables(spriteAsset);

        spriteAsset.UpdateLookupTables();
        EditorUtility.SetDirty(spriteAsset);

        return spriteAsset;
    }

    /// <summary>
    /// One glyph and one named character per icon. Done here rather than through TMP's
    /// Create > TextMeshPro > Sprite Asset so the asset can be refreshed in place and so the
    /// bearings sit the icon on the baseline instead of centring it on the pen position.
    /// </summary>
    private static void fillSpriteTables(TMP_SpriteAsset spriteAsset)
    {
        Dictionary<string, Sprite> spritesByName = AssetDatabase.LoadAllAssetsAtPath(atlasPath)
                                                                .OfType<Sprite>()
                                                                .ToDictionary(sprite => sprite.name);

        List<TMP_SpriteGlyph> glyphTable = spriteAsset.spriteGlyphTable;
        List<TMP_SpriteCharacter> characterTable = spriteAsset.spriteCharacterTable;
        glyphTable.Clear();
        characterTable.Clear();

        for(int i = 0; i < icons.Length; i++)
        {
            string spriteName = icons[i].ToString();
            Sprite sprite = spritesByName[spriteName];
            Rect rect = sprite.rect;

            // width, height, bearing X, bearing Y (top edge above the baseline), advance
            GlyphMetrics metrics = new GlyphMetrics(rect.width,
                                                    rect.height,
                                                    0f,
                                                    rect.height * (1f - belowBaselineShare),
                                                    rect.width);

            TMP_SpriteGlyph glyph = new TMP_SpriteGlyph((uint)i, metrics, new GlyphRect(rect), 1f, 0, sprite);
            glyphTable.Add(glyph);

            // 0xFFFE: no unicode; the sprite is reached by name. Same as TMP's own creation menu.
            TMP_SpriteCharacter character = new TMP_SpriteCharacter(0xFFFE, glyph);
            character.name = spriteName;
            character.scale = inlineScale;
            characterTable.Add(character);
        }
    }

    /// <summary>
    /// Makes every TMP text able to find these sprites: the asset joins the Default Sprite Asset's
    /// fallbacks, or becomes the default when TMP Settings has none.
    /// </summary>
    private static void registerWithTMPSettings(TMP_SpriteAsset spriteAsset)
    {
        TMP_SpriteAsset defaultSpriteAsset = TMP_Settings.defaultSpriteAsset;

        if(defaultSpriteAsset == null)
        {
            SerializedObject serializedSettings = new SerializedObject(TMP_Settings.instance);
            serializedSettings.FindProperty("m_defaultSpriteAsset").objectReferenceValue = spriteAsset;
            serializedSettings.ApplyModifiedPropertiesWithoutUndo();
            return;
        }

        if(defaultSpriteAsset == spriteAsset)
        {
            return;
        }

        if(defaultSpriteAsset.fallbackSpriteAssets == null)
        {
            defaultSpriteAsset.fallbackSpriteAssets = new List<TMP_SpriteAsset>();
        }

        if(!defaultSpriteAsset.fallbackSpriteAssets.Contains(spriteAsset))
        {
            defaultSpriteAsset.fallbackSpriteAssets.Add(spriteAsset);
            EditorUtility.SetDirty(defaultSpriteAsset);
        }
    }
}
#endif
