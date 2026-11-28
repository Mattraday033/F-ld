using UnityEngine;

/// <summary>
/// Every icon under Resources/Sprites/Icons, keyed by IconType. Filled from the generated manifest;
/// see IconTypeGenerator.
///
/// Icons load on demand: there are hundreds of them and any one screen shows a handful, so the list
/// reads the manifest up front but only loads a texture the first time its key is asked for.
///
/// Unlike SpriteList, IconType.NoIcon answers null rather than a blank sprite. Callers treat a null
/// icon as "no icon here" - CombatDescriptionPanelBuilder skips the block, DescriptionPanel.setImage
/// hides the image - and that has to keep working.
///
/// Never persist an IconType by its ordinal - in a save file, or in a [SerializeField] on a prefab or
/// scene component. Members are ordered by the manifest, which is sorted by path, so adding one icon
/// renumbers every member after it and a stored number silently comes back as a different icon.
/// </summary>
public static class IconSpriteList
{

    private const int reservedIconTypeCount = 1;
    public const string iconFilePathsFileName = "IconFilePaths";

    private readonly static ResourceList<IconType, Sprite> icons =
        new ResourceList<IconType, Sprite>(iconFilePathsFileName,
                                           reservedIconTypeCount,
                                           "[IconSpriteList]",
                                           "Tools > Sprites > Regenerate IconType",
                                           loadOnDemand: true);

    /// <summary>
    /// Statics survive between play sessions with domain reload disabled, so last session's icons have
    /// to be dropped rather than handed out as references to objects Unity already unloaded.
    /// </summary>
    [RuntimeInitializeOnLoadMethod]
    private static void init()
    {
        icons.init();
    }

    /// <summary>
    /// The icon's sprite, or null for IconType.NoIcon and for an icon whose texture failed to load.
    /// </summary>
    public static Sprite getSprite(IconType icon)
    {
        if(icon == IconType.NoIcon)
        {
            return null;
        }

        return icons.getAsset(icon);
    }

    /// <summary>
    /// The icon's file name without extension ("Armor Score" for IconType.ArmorScore), or null for
    /// IconType.NoIcon. This is the asset's name, not display text - hover titles come from
    /// HoverMessageList keys, which must not change when an icon file is renamed.
    /// </summary>
    public static string getFileName(IconType icon)
    {
        string path = icons.getPath(icon);

        if(path == null)
        {
            return null;
        }

        return path.Substring(path.LastIndexOf('/') + 1);
    }
}

/// <summary>
/// The icon each game enum shows. Spelled out rather than parsed from the enum's name, so renaming an
/// enum member or an icon file is a compile error here instead of a silently missing sprite.
/// </summary>
public static class IconTypeExtensions
{
    public static IconType getIcon(this SkillType skillType)
    {
        switch(skillType)
        {
            case SkillType.Intimidate:
                return IconType.Intimidate;
            case SkillType.Cunning:
                return IconType.Cunning;
            case SkillType.Observation:
                return IconType.Observation;
            case SkillType.Leadership:
                return IconType.Leadership;
            default:
                return IconType.NoIcon;
        }
    }

    public static IconType getIcon(this PrimaryStat primaryStat)
    {
        switch(primaryStat)
        {
            case PrimaryStat.Strength:
                return IconType.Strength;
            case PrimaryStat.Dexterity:
                return IconType.Dexterity;
            case PrimaryStat.Wisdom:
                return IconType.Wisdom;
            case PrimaryStat.Charisma:
                return IconType.Charisma;
            default:
                return IconType.NoIcon;
        }
    }
}
