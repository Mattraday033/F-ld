#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

/// <summary>
/// Slices every sprite sheet under Resources/Sprites/SpriteLayers that is bigger than one frame into
/// 164x164 frames named &lt;FileName&gt;_&lt;index&gt;, the names SpriteList sorts into frame order.
///
/// Frames are numbered row by row from the top, left to right. Each frame keeps the pivot the
/// existing hand-sliced sheets use (0.5, 0.25). Images of one frame or smaller are left alone, sheets
/// already sliced into the right grid are skipped, and a sheet whose size isn't a multiple of 164 is
/// listed in the log rather than sliced. A frame keeps its sprite ID across runs when its name is
/// unchanged, so running the tool again is safe.
/// </summary>
public static class SpriteLayerSlicer
{
    private const string root = "Assets/Resources/Sprites/SpriteLayers";
    private const int frameSize = 164;
    private static readonly Vector2 framePivot = new Vector2(0.5f, 0.25f);

    [MenuItem("Tools/Sprites/Slice SpriteLayers Into 164 Frames")]
    public static void sliceAll()
    {
        SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
        factory.Init();

        List<string> sliced = new List<string>();
        List<string> unsliceable = new List<string>();
        int alreadySliced = 0;
        int singleFrame = 0;

        foreach(string path in AssetDatabase.FindAssets("t:Texture2D", new[] { root }).Select(AssetDatabase.GUIDToAssetPath).Distinct())
        {
            if(!(AssetImporter.GetAtPath(path) is TextureImporter importer))
            {
                continue;
            }

            importer.GetSourceTextureWidthAndHeight(out int width, out int height);

            if(width <= frameSize && height <= frameSize)
            {
                singleFrame++;
                continue;
            }

            if(width % frameSize != 0 || height % frameSize != 0)
            {
                unsliceable.Add(path + " (" + width + "x" + height + ")");
                continue;
            }

            string fileName = Path.GetFileNameWithoutExtension(path);
            List<Rect> frames = frameRects(width, height);

            if(importer.spriteImportMode == SpriteImportMode.Multiple && isSlicedInto(factory, importer, frames))
            {
                alreadySliced++;
                continue;
            }

            slice(factory, importer, fileName, frames);
            sliced.Add(path);
        }

        string report = "[SpriteLayerSlicer] Sliced " + sliced.Count + ", already sliced " + alreadySliced +
                        ", single frame (left alone) " + singleFrame + ", unsliceable " + unsliceable.Count;

        if(sliced.Count > 0)
        {
            report += "\nSliced:\n  " + string.Join("\n  ", sliced);
        }

        if(unsliceable.Count > 0)
        {
            report += "\nNot sliced, size isn't a multiple of " + frameSize + ":\n  " + string.Join("\n  ", unsliceable);
        }

        Debug.Log(report);
    }

    //row by row from the top, left to right. A rect's y counts up from the bottom of the texture
    private static List<Rect> frameRects(int width, int height)
    {
        List<Rect> frames = new List<Rect>();

        for(int row = 0; row < height / frameSize; row++)
        {
            for(int column = 0; column < width / frameSize; column++)
            {
                frames.Add(new Rect(column * frameSize, height - frameSize * (row + 1), frameSize, frameSize));
            }
        }

        return frames;
    }

    private static ISpriteEditorDataProvider getDataProvider(SpriteDataProviderFactories factory, TextureImporter importer)
    {
        ISpriteEditorDataProvider dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
        dataProvider.InitSpriteEditorDataProvider();

        return dataProvider;
    }

    //the right grid in the right order by name. The names themselves aren't checked: a sheet renamed after
    //slicing keeps its old slice names, and renaming them would give the frames new IDs and break references
    private static bool isSlicedInto(SpriteDataProviderFactories factory, TextureImporter importer, List<Rect> frames)
    {
        SpriteRect[] existing = getDataProvider(factory, importer).GetSpriteRects();

        if(existing.Length != frames.Count)
        {
            return false;
        }

        List<Rect> existingInFrameOrder = existing.OrderBy(rect => rect.name, NaturalNameComparer.instance)
                                                  .Select(rect => rect.rect)
                                                  .ToList();

        return existingInFrameOrder.SequenceEqual(frames);
    }

    private static void slice(SpriteDataProviderFactories factory, TextureImporter importer, string fileName, List<Rect> frames)
    {
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.SaveAndReimport();

        ISpriteEditorDataProvider dataProvider = getDataProvider(factory, importer);

        //names can repeat in a broken leftover slicing, so keep the first ID seen for each
        Dictionary<string, GUID> existingIds = new Dictionary<string, GUID>();

        foreach(SpriteRect rect in dataProvider.GetSpriteRects())
        {
            if(!existingIds.ContainsKey(rect.name))
            {
                existingIds[rect.name] = rect.spriteID;
            }
        }

        SpriteRect[] slices = new SpriteRect[frames.Count];

        for(int i = 0; i < frames.Count; i++)
        {
            string spriteName = fileName + "_" + i;

            slices[i] = new SpriteRect
            {
                name = spriteName,
                spriteID = existingIds.TryGetValue(spriteName, out GUID id) ? id : GUID.Generate(),
                rect = frames[i],
                alignment = SpriteAlignment.Custom,
                pivot = framePivot
            };
        }

        dataProvider.SetSpriteRects(slices);

        ISpriteNameFileIdDataProvider nameFileIdProvider = dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        nameFileIdProvider.SetNameFileIdPairs(slices.Select(slice => new SpriteNameFileIdPair(slice.name, slice.spriteID)));

        dataProvider.Apply();
        importer.SaveAndReimport();
    }
}
#endif
