#nullable enable annotations

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum WeaponAppearanceType
{
    None,
    Unarmed,
    Club,
    Javelin,
    Knife,
    OneHandedSword,
    OneHandedAxe,
    Pickaxe,
    ShieldAxe,
    ShieldSpear,
    Shovel,
    SignalTorch,
    SpearSimple,
    SpearGreat,
    Special,
    Staff,
    TwoHandedAxe,
    TwoHandedHammer,
    Whip
}
public enum WeaponPose
{
    PoseAgnostic,
    NoWeapon,
    Javelin,
    OneHandedWeapon,
    OneHandedStab,
    OneHandedSwing,
    Polearm,
    Shield,
    ShieldAxe,
    ShieldSpear,
    Special,
    TwoHandedStab,
    TwoHandedSwing,
    Whip
}

public enum BodyType
{
    Naked_M,
    Naked_F,
    Rags_M,
    RagsTorn_M,
    Rags_F,
    PlainRobe,
    LovashiArmor,
    LovashiPriestRobe
}

public enum HeadType
{
    Human
}

public enum FacialFeatureType
{
    None,
    Short_Goatee,
    Small_Beard,
    Long_Beard_Pointed,
    Long_Beard_Bushy
}

public enum HairType
{
    Bald,
    Bald_Bandaged, // Rioter (Shiv)
    Long_Back, // Kende 
    Long_Bob, //Quartermaster Emese
    Long_Headband, // Nandor
    Long_Neat, //Director
    Long_Middle_Part, //Dezso
    Long_Peaked, //Balint
    Long_Rugged, //Priest
    Long_Straight, // adela
    Long_Wild, //laszlo
    Lovashi_Helmet, //pazman
    Lovashi_Helmet_Plumed, //lancer
    Mask_Spider, //Takacs
    Short, // Carter
    Short_Bandaged, //marcos wounded
    Short_Bun, //Virag
    Short_Bushy, //Imre
    Short_Combed, // Overseer
    Short_Messy, // Marcos
    Short_Pointed, //Reka
    Short_Ponytail, //Muzsa
    Short_Peaked, //Thatch
    Short_Ruffled, // spearman/Javelineer
    Short_Smooth, //andras
    Short_Spiked //Protag_M
}

public enum CloakType
{
    None,
    Cloak_Lovashi_Long,
    Cloak_Lovashi_Short,
    Quiver_Javelin
}

public interface IAppearance
{
    public void applyAppearance(SpriteLayerRendererList rendererList, 
                                CharacterAnimationType type = CharacterAnimationType.OOC_Idle_Front, 
                                bool updateColors = false);

    public bool large
    {
        get;
    }

    public bool withScale
    {
        get;
    }

    public AnimationData? getAnimationData(CharacterAnimationType animationType);
}

public class SpriteDescription: IAppearance
{
    private string spriteName;
    private SortingLayerInfo sortingLayerInfo;
    private bool flipX;

    private Color _Tint = Color.white;
    private Color tint
    {
        get
        {
            if(useRubbleColor)
            {
                return ColorList.getRubbleColorFromLocationName();
            }

            return _Tint;
        }
        set
        {
            _Tint = value;
        }
    }
    private bool useRubbleColor;

    private bool _Large;
    public bool large
    {
        get
        {
            return _Large;
        }
    }

    private bool _WithScale;
    public bool withScale
    {
        get
        {
            return _WithScale;
        }
        private set
        {
            _WithScale = value;
        }
    }
    private float offset;
    private bool lowColliderPriority;

    public SpriteDescription(string spriteName = PrefabNames.blankTexture,
                                bool flipX = false,
                                bool large = false,
                                SortingLayerInfo sortingLayerInfo = null,
                                Color tint = default,
                                bool useRubbleColor = false,
                                bool withScale = true,
                                float offset = 0f,
                                bool lowColliderPriority = false
                                )
    {

        this.spriteName = spriteName;
        this.flipX = flipX;
        this._Large = large;
        
        this.sortingLayerInfo = sortingLayerInfo ?? SortingLayerManager.firstSortingLayerInfo;

        if(tint == default)
        {
            this.tint = Color.white;
        } else
        {
            this.tint = tint;
        }

        this.useRubbleColor = useRubbleColor;

        this._WithScale = withScale;
        this.offset = offset;
        this.lowColliderPriority = lowColliderPriority;
    }

    public void applyAppearance(SpriteLayerRendererList rendererList, CharacterAnimationType type = CharacterAnimationType.OOC_Idle_Front, bool updateColors = false)
    {
        if(rendererList == null)
        {
            return;
        }

        rendererList.ignoreColorReplace();
        rendererList.setToSingleLayer(SpriteLayer.Body);

        rendererList[SpriteLayer.Body].sprite = SpriteUtil.loadSpriteFromResources(spriteName);
        rendererList[SpriteLayer.Body].color = tint;

        rendererList.setFlipX(flipX);

        sortingLayerInfo.setRendererSortingLayer(rendererList[SpriteLayer.Body]);

        if(lowColliderPriority)
        {
            rendererList.decreaseBodyColliderPriority();
        }

        if(offset == 0f)
        {
            return;
        }

        Transform transform = rendererList.GetComponent<RectTransform>();

        if(transform == null)
        {
            transform = rendererList.transform;
        }

        Vector3 currentPosition = transform.position;

        currentPosition.y -= offset;
        // Collider2D collider2D = interactable.GetComponent<Collider2D>();

        // if(collider2D != null)
        // {
        //     collider2D.offset += new Vector2(0f, offset);
        // }

        transform.position = currentPosition;

        // transform.
    }


    public AnimationData? getAnimationData(CharacterAnimationType animationType)
    {
        return null;
    }

}

public class Costume: IAppearance
{

    public readonly BodyType bodyType;
    private readonly Dictionary<CharacterAnimationType, WeaponPose> weaponAnimationInfo;
    public readonly WeaponAppearanceType weaponAppearanceType;
    public readonly FacialFeatureType facialFeatureType;
    public readonly HairType hairType;
    public readonly CloakType cloakType;

    public readonly MaterialType weaponMaterial;
    public readonly MaterialType armorMaterial;
    public readonly MaterialType secondaryArmorMaterial;
    public readonly MaterialTypeApplicationLogic materialTypeApplicationLogic;

    public readonly ColorReplaceSchema _ColorReplaceSchema;

    public ColorReplaceSchema colorReplaceSchema => 
    materialTypeApplicationLogic(weaponMaterial, armorMaterial, secondaryArmorMaterial, _ColorReplaceSchema);

    private bool _Large;
    public bool large
    {
        get
        {
            return _Large;
        }
    }

    public bool withScale
    {
        get
        {
            return false;
        }
    }

    public Costume  (
                        BodyType bodyType,
                        WeaponAppearanceType weaponAppearanceType = WeaponAppearanceType.Unarmed,
                        FacialFeatureType facialFeatureType = FacialFeatureType.None,
                        HairType hairType = HairType.Bald,
                        CloakType cloakType = CloakType.None,
                        MaterialType weaponMaterial = MaterialType.Bronze,
                        MaterialType armorMaterial = MaterialType.Bronze,
                        MaterialType secondaryArmorMaterial = MaterialType.Bronze,
                        MaterialTypeApplicationLogic materialTypeApplicationLogic = null,
                        ColorReplaceSchema colorReplaceSchema = null,
                        bool large = false
                    )
    {
        this.bodyType = bodyType;
        this.weaponAppearanceType = weaponAppearanceType;
        this.weaponAnimationInfo = WeaponAnimationInfoFactory.getWeaponAppearanceInfo(weaponAppearanceType);
        this.facialFeatureType = facialFeatureType;
        this.hairType = hairType;
        this.cloakType = cloakType;

        this.weaponMaterial = weaponMaterial;
        this.armorMaterial = armorMaterial;
        this.secondaryArmorMaterial = secondaryArmorMaterial;
        this.materialTypeApplicationLogic = materialTypeApplicationLogic != null ? 
                                            materialTypeApplicationLogic : 
                                            MaterialTypeApplicationLogicList.enemyMaterialLogic;

        this._ColorReplaceSchema = colorReplaceSchema != null ? colorReplaceSchema : ColorSchemaList.getSchema(MonsterNameList.spearman);

        this._Large = large;
    }

    #region Sprites/Colors

    private WeaponPose getWeaponPose(CharacterAnimationType animationType)
    {
        if(weaponAnimationInfo.ContainsKey(animationType))
        {
            return weaponAnimationInfo[animationType];
        } else
        {
            return WeaponPose.NoWeapon;
        }
    }

    private SpritePath getSpritePath(SpriteLayer layer, CharacterAnimationType animationType)
    {
        switch(layer)
        {
            case SpriteLayer.Body:
                return getSpritePath(layer, bodyType, animationType, getWeaponPose(animationType));
            case SpriteLayer.Weapon_Back:
            case SpriteLayer.Weapon_Front:
                return getSpritePath(layer, weaponAppearanceType, animationType);
            case SpriteLayer.Face:
                return getSpritePath(layer, facialFeatureType, animationType, getWeaponPose(animationType));
            case SpriteLayer.Hair:
                return getHairSpritePath(animationType);
            //a shield's sprites are named after the weapon it's carried with
            case SpriteLayer.Shield_Back:
                return getPairedSpritePath(layer, SpriteLayer.Shield_Front, weaponAppearanceType, animationType);
            case SpriteLayer.Shield_Front:
                return getPairedSpritePath(layer, SpriteLayer.Shield_Back, weaponAppearanceType, animationType);
            case SpriteLayer.Cloak_Back:
                return getPairedSpritePath(layer, SpriteLayer.Cloak_Front, cloakType, animationType);
            case SpriteLayer.Cloak_Front:
                return getPairedSpritePath(layer, SpriteLayer.Cloak_Back, cloakType, animationType);
            default:
                return SpritePath.NoSprite;
        }
    }

    //for an item drawn across a back and a front layer, where an animation may only have art for one of them.
    //The other layer is left empty then, as falling back to another animation would draw the item twice
    private static SpritePath getPairedSpritePath(SpriteLayer layer,
                                                    SpriteLayer pairedLayer,
                                                    Enum type,
                                                    CharacterAnimationType animationType)
    {
        while(animationType != CharacterAnimationType.None)
        {
            if(Enum.TryParse(layer.ToString() + "_" + type.ToString() + "_" + animationType.ToString(),
                                out SpritePath spritePath))
            {
                return spritePath;
            }

            if(Enum.TryParse(pairedLayer.ToString() + "_" + type.ToString() + "_" + animationType.ToString(),
                                out SpritePath _))
            {
                return SpritePath.NoSprite;
            }

            animationType = animationType.nextAnimationType(layer);
        }

        return SpritePath.NoSprite;
    }

    //the canvas a hair type wears for any front facing animation it has no sprite of its own for
    private static readonly Dictionary<HairType, SpritePath> frontHairCanvases = new Dictionary<HairType, SpritePath>()
    {
        [HairType.Short_Ruffled] = SpritePath.Hair_Short_Ruffled_Front
    };

    //the canvas a hair type wears for any back facing animation it has no sprite of its own for
    private static readonly Dictionary<HairType, SpritePath> backHairCanvases = new Dictionary<HairType, SpritePath>()
    {
        [HairType.Short_Ruffled] = SpritePath.Hair_Short_Ruffled_Back
    };

    private SpritePath getHairSpritePath(CharacterAnimationType animationType)
    {
        SpritePath spritePath = getSpritePath(SpriteLayer.Hair, hairType, animationType, getWeaponPose(animationType));

        if(spritePath != SpritePath.NoSprite)
        {
            return spritePath;
        }

        if(fallsBackTo(animationType, CharacterAnimationType.OOC_Idle_Front) &&
            frontHairCanvases.TryGetValue(hairType, out SpritePath frontCanvasPath))
        {
            return frontCanvasPath;
        }

        if(fallsBackTo(animationType, CharacterAnimationType.OOC_Idle_Back) &&
            backHairCanvases.TryGetValue(hairType, out SpritePath backCanvasPath))
        {
            return backCanvasPath;
        }

        return spritePath;
    }

    //every front facing animation falls back to OOC_Idle_Front in the end, and every back facing one to OOC_Idle_Back
    private static bool fallsBackTo(CharacterAnimationType animationType, CharacterAnimationType idleType)
    {
        while(animationType != CharacterAnimationType.None)
        {
            if(animationType == idleType)
            {
                return true;
            }

            animationType = animationType.nextAnimationType();
        }

        return false;
    }

    public Sprite[] getSprites(SpriteLayer layer, CharacterAnimationType animationType)
    {
        return SpriteList.getSprites(getSpritePath(layer, animationType));
    }

    public Sprite getSprite(SpriteLayer layer, CharacterAnimationType animationType)
    {
        return getSprites(layer, animationType)[0];
    }

    public static Costume defaultCostume => new Costume(
                            bodyType: BodyType.LovashiArmor,
                            weaponAppearanceType: WeaponAppearanceType.SpearSimple
                            // ,facialFeatureType: FacialFeatureType.Short_Goatee,
                            // ,hairType: HairType.Short_Ruffled,
                            // ,cloakType: CloakType.Cloak_Lovashi_Short
                            );

    private static SpritePath getSpritePath(SpriteLayer layer, 
                                            Enum type, 
                                            CharacterAnimationType animationType,
                                            WeaponPose weaponPose = WeaponPose.PoseAgnostic)
    {
        string poseName = "";

        if(weaponPose != WeaponPose.PoseAgnostic)
        {
            poseName = weaponPose.ToString() + "_";
        }

        do
        {
            if(Enum.TryParse(layer.ToString() + "_" + 
                                type.ToString() + "_" + 
                                poseName + 
                                animationType.ToString(),
                                out SpritePath spritePath))
            {
                return spritePath;
            } else if(Enum.TryParse(layer.ToString() + "_" + 
                                    type.ToString() + "_" + 
                                    animationType.ToString(),
                                    out spritePath))
            {
                return spritePath;
            } else
            {
                animationType = animationType.nextAnimationType(layer);
            }
        } while(animationType != CharacterAnimationType.None);

        return SpritePath.NoSprite;
    }

    public void applyAppearance(SpriteLayerRendererList rendererList, CharacterAnimationType type = CharacterAnimationType.OOC_Idle_Front, bool updateColors = false)
    {
        if(rendererList == null)
        {
            return;
        }

        if(updateColors)
        {
            rendererList.interpretSchema(colorReplaceSchema);
        }

        SpritePath bodyPath = getSpritePath(SpriteLayer.Body, type);

        foreach(SpriteLayer layer in EnumUtil.CharacterSpriteLayers)
        {
            SpritePath layerPath = getSpritePath(layer, type);

            rendererList.setLayerSprite(layer,
                                        SpriteList.getSprite(layerPath),
                                        CanvasPositionList.getPlacement(layer, bodyPath, layerPath, Constants.indexZero));
        }
    }

    public void applyHeadshot(HeadshotDisplay headshotDisplay)
    {
        if(headshotDisplay == null)
        {
            return;
        }

        headshotDisplay.hairImage.sprite = getSprite(SpriteLayer.Hair, CharacterAnimationType.OOC_Idle_Front);

        headshotDisplay.faceImage.sprite = getSprite(SpriteLayer.Face, CharacterAnimationType.OOC_Idle_Front);

        headshotDisplay.bodyImage.sprite = HeadshotDisplay.getHeadSprite(bodyType);

        headshotDisplay.interpretSchema(colorReplaceSchema);
    }

    #endregion

    #region AnimationData

    public AnimationData? getAnimationData(CharacterAnimationType animationType)
    {

        float[] timings = null;
        int effectIndex = AttackAnimationTimingList.noEffectIndex;

        switch(animationType)
        {
            case CharacterAnimationType.Attack_Normal:
            case CharacterAnimationType.Attack_Normal_Front:
            case CharacterAnimationType.Attack_Normal_Back:
                timings = AnimationDataList.getAttackAnimationTimings(weaponAnimationInfo[animationType]);
                effectIndex = AnimationDataList.getAttackEffectIndex(weaponAnimationInfo[animationType]);
                break;
            //the weapon's poses don't cover these, so they're drawn in the NoWeapon pose
            case CharacterAnimationType.Wounded:
            case CharacterAnimationType.Wounded_Front:
            case CharacterAnimationType.Wounded_Back:
                timings = AnimationDataList.getWoundedAnimationTimings();
                break;
            default:
                return null;
        }

        Dictionary<SpriteLayer, Sprite[]> spriteInfo = new Dictionary<SpriteLayer, Sprite[]>()
                                    {
                                        [SpriteLayer.Shield_Back] = getSprites(SpriteLayer.Shield_Back, animationType),
                                        [SpriteLayer.Weapon_Back] = getSprites(SpriteLayer.Weapon_Back, animationType),
                                        [SpriteLayer.Weapon_Front] = getSprites(SpriteLayer.Weapon_Front, animationType),
                                        [SpriteLayer.Body] = getSprites(SpriteLayer.Body, animationType),
                                        [SpriteLayer.Cloak_Front] = getSprites(SpriteLayer.Cloak_Front, animationType),
                                        [SpriteLayer.Cloak_Back] = getSprites(SpriteLayer.Cloak_Back, animationType),
                                        [SpriteLayer.Face] = getSprites(SpriteLayer.Face, animationType),
                                        [SpriteLayer.Hair] = getSprites(SpriteLayer.Hair, animationType),
                                        [SpriteLayer.Shield_Front] = getSprites(SpriteLayer.Shield_Front, animationType)
                                    };

        //the head layers are drawn on a small canvas, which has to follow the body's head from frame to frame
        SpritePath bodyPath = getSpritePath(SpriteLayer.Body, animationType);
        Dictionary<SpriteLayer, CanvasPlacement[]> placements = new Dictionary<SpriteLayer, CanvasPlacement[]>();

        foreach(SpriteLayer layer in spriteInfo.Keys)
        {
            CanvasPlacement[] layerPlacements = CanvasPositionList.getPlacements(layer, bodyPath, getSpritePath(layer, animationType));

            if(layerPlacements.Length > 0)
            {
                placements[layer] = layerPlacements;
            }
        }

        return new AnimationData(spriteInfo, timingInSeconds: timings, effectIndex: effectIndex, placements: placements);
    }

    #endregion

}

public static class WeaponAnimationInfoFactory
{
    public static Dictionary<CharacterAnimationType, WeaponPose> getWeaponAppearanceInfo(WeaponAppearanceType type)
    {
        switch(type)
        {
            case WeaponAppearanceType.None:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.NoWeapon
                };
            case WeaponAppearanceType.Unarmed:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.NoWeapon
                };
            case WeaponAppearanceType.Javelin:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Front] = WeaponPose.Javelin,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.Javelin,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.Javelin,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.Javelin,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.Javelin,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.Javelin
                };
            case WeaponAppearanceType.Knife:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Front] = WeaponPose.OneHandedWeapon,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.OneHandedWeapon,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.OneHandedStab,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.OneHandedStab
                };
            case WeaponAppearanceType.OneHandedAxe:
            case WeaponAppearanceType.Club:
            case WeaponAppearanceType.OneHandedSword:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Front] = WeaponPose.OneHandedWeapon,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.OneHandedWeapon,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.OneHandedSwing,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.OneHandedSwing
                };
            case WeaponAppearanceType.ShieldAxe:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Front] = WeaponPose.ShieldAxe,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.ShieldAxe,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.ShieldAxe,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.ShieldAxe
                };
            case WeaponAppearanceType.ShieldSpear:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Front] = WeaponPose.ShieldSpear,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.ShieldSpear,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.ShieldSpear,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.ShieldSpear
                };
            case WeaponAppearanceType.SpearSimple:
            case WeaponAppearanceType.SpearGreat:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Back] = WeaponPose.TwoHandedStab,
                    [CharacterAnimationType.Idle_Front] = WeaponPose.TwoHandedStab,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.Polearm,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.Polearm,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.TwoHandedStab,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.TwoHandedStab
                };

            case WeaponAppearanceType.Pickaxe:
            case WeaponAppearanceType.Shovel:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Front] = WeaponPose.TwoHandedSwing,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.TwoHandedSwing,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.TwoHandedSwing,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.TwoHandedSwing
                };
            case WeaponAppearanceType.SignalTorch:
            case WeaponAppearanceType.Staff:
            case WeaponAppearanceType.TwoHandedAxe:
            case WeaponAppearanceType.TwoHandedHammer:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Front] = WeaponPose.TwoHandedSwing,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.TwoHandedSwing,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.Polearm,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.Polearm,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.TwoHandedSwing,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.TwoHandedSwing
                };
            case WeaponAppearanceType.Whip:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    [CharacterAnimationType.Idle_Front] = WeaponPose.Whip,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.Whip,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.Whip,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.Whip,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.Whip,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.Whip
                };
            case WeaponAppearanceType.Special:
                return new Dictionary<CharacterAnimationType, WeaponPose>()
                {
                    //the Special pose only has art for attacking
                    [CharacterAnimationType.Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Front] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.OOC_Idle_Back] = WeaponPose.NoWeapon,
                    [CharacterAnimationType.Attack_Normal_Front] = WeaponPose.Special,
                    [CharacterAnimationType.Attack_Normal_Back] = WeaponPose.Special
                };
            default:
                return new Dictionary<CharacterAnimationType, WeaponPose>();
        }
    }
}