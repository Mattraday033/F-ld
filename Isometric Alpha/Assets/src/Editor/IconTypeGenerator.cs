#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;

/// <summary>
/// Icons' binding into ResourceEnumGenerator: every importable texture under Resources/Sprites/Icons
/// becomes a line in IconFilePaths.txt and a member of IconType. IconSpriteList reads the pair back
/// at runtime.
///
/// Members are named after the file alone (Armor Score -> ArmorScore), the same as SFXType: an
/// icon's file name is already the unique thing about it, and the folders only sort icons by where
/// they are used. Two icons that share a file name would both pick up their folder as a prefix, so
/// keep icon file names unique across the whole Icons tree.
/// </summary>
public static class IconTypeGenerator
{
    public static readonly ResourceEnumDefinition Definition = new ResourceEnumDefinition
    {
        SourceFolderPath = "Assets/Resources/Sprites/Icons",
        ManifestAssetPath = "Assets/Resources/IconFilePaths.txt",
        EnumAssetPath = "Assets/src/Art/IconType.cs",
        EnumName = "IconType",
        GeneratorName = "IconTypeGenerator",
        RegenerateHint = "Tools > Sprites > Regenerate IconType",

        // IconSpriteList.reservedIconTypeCount must match this length.
        ReservedMemberNames = new string[] { "NoIcon" },

        // The same texture formats as SpritePathGenerator, for the same reasons.
        Extensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".tga", ".tif", ".tiff", ".bmp", ".gif", ".exr", ".psd"
        }
    };

    [MenuItem("Tools/Sprites/Regenerate IconType")]
    public static void Generate()
    {
        ResourceEnumGenerator.Generate(Definition);
    }
}
#endif
