using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BodySex
{
    Type_1,
    Type_2
}

public static class HumanAppearanceOptionList
{
    public readonly static System.Random random = new();

    #region Body Sex

    public static BodySex randomBodySex => (BodySex) random.Next(0, ((int) BodySex.Type_2) + 1);

    #endregion

    #region Player Portraits

    public static int randomPortraitIndex => random.Next(0, portraitSpriteNameList.Length);
    public readonly static string[] portraitSpriteNameList = new string[]
    { 
        NPCNameList.protagPrefix+1, 
        NPCNameList.protagPrefix+2
    };

    #endregion

    #region Hair
    public static int randomHairColorIndex => random.Next(0, hairColors.Count);

    public readonly static List<Color> hairColors = new List<Color>()
    {
        ColorList.Hair_White,
        ColorList.Hair_Grey2,
        ColorList.Hair_Grey1,
        ColorList.Hair_Blonde1,
        ColorList.Hair_TanBlonde,
        ColorList.Hair_GrayishBrown,
        ColorList.Hair_Clay,
        ColorList.Hair_Brown,
        ColorList.Hair_DarkBrown,
        ColorList.Hair_LightBlack,
        ColorList.Hair_DarkBlack,
        ColorList.Hair_Orange,
        ColorList.Hair_Ginger,
        ColorList.Hair_DeepRed
    };
    #endregion

    #region Skin
    public static int randomSkinColorIndex => random.Next(0, skinColors.Count);
    public readonly static List<Color> skinColors = new List<Color>()
    {
        ColorList.Skin_PaleWhite,
        ColorList.Skin_Asian,
        ColorList.Skin_MiddleEastern,
        ColorList.Skin_Tan,
        ColorList.Skin_LightBrown,
        ColorList.Skin_Brown,
        ColorList.Skin_DeepBrown,
        ColorList.Skin_Black
    };

    #endregion

    #region Cloth

    public static int randomClothColorIndex => random.Next(0, clothColors.Count);
    public readonly static List<Color> clothColors = new List<Color>()
    {
        ColorList.Cloth_PatchBrown,
        ColorList.Cloth_TerraCottaBrown,
        ColorList.Cloth_Brown,
        ColorList.Cloth_DeepBrown,
        ColorList.Cloth_FadedBrown,

        ColorList.Cloth_Blood,
        ColorList.Cloth_DeepRed,
        ColorList.Cloth_DesaturatedRed,
        ColorList.Cloth_FadedRed,

        ColorList.Cloth_RoyalPurple,
        ColorList.Cloth_FadedPurple,

        ColorList.Cloth_SuppressedBlue,
        ColorList.Cloth_PaleBlue,
        ColorList.Cloth_DesaturatedBlue,

        ColorList.Cloth_MossGreen,
        ColorList.Cloth_DarkOliveGreen,

        ColorList.Cloth_TunicCuffAndCollarYellow,

        ColorList.Cloth_White,
        ColorList.Cloth_ServantsTunicWhite,
        ColorList.Cloth_BandageWhite,
        ColorList.Cloth_AltBandageWhite,

        ColorList.Cloth_LightGrey,
        ColorList.Cloth_Grey,
        ColorList.Cloth_DarkerGrey,

        ColorList.Cloth_LightBlack
    };

    #endregion

    #region ColorReplaceSchema

    //used by both character creation and loading a save, so the player looks the same in each
    public static ColorReplaceSchema generatePlayerColorSchema(Color skinColor, Color hairColor, Color clothColorOne, Color clothColorTwo)
    {
        ColorReplaceSchema schema = generateColorReplaceSchemaByBodyType(BodyType.LovashiArmor);

        schema.setColor(SpriteLayer.Body, ColorReplacementSlot.R, skinColor);
        schema.setColor(SpriteLayer.Body, ColorReplacementSlot.G, ColorList.Hair_BrandedScar);
        schema.setColor(SpriteLayer.Body, ColorReplacementSlot.V, clothColorOne);
        schema.setColor(SpriteLayer.Body, ColorReplacementSlot.T, clothColorTwo);

        schema.setColor(SpriteLayer.Face, ColorReplacementSlot.R, skinColor);
        schema.setColor(SpriteLayer.Face, ColorReplacementSlot.G, hairColor);

        schema.setColor(SpriteLayer.Hair, ColorReplacementSlot.G, hairColor);

        return schema;
    }

    public static ColorReplaceSchema generateColorReplaceSchemaByBodyType(BodyType bodyType)
    {
        switch(bodyType)
        {
            default:
                return new ColorReplaceSchema( weapon: new Dictionary<ColorReplacementSlot, Color>()
                                                {
                                                    [ColorReplacementSlot.B] = ColorList.Metal_Bronze,
                                                    [ColorReplacementSlot.V] = ColorList.Cloth_PaleBlue,
                                                    [ColorReplacementSlot.O] = ColorList.Wood_WeaponShaft
                                                },

                                                body: new Dictionary<ColorReplacementSlot, Color>()
                                                {
                                                    [ColorReplacementSlot.R] = ColorList.Skin_LightBrown,
                                                    [ColorReplacementSlot.G] = ColorList.Skin_LightBrown,
                                                    [ColorReplacementSlot.B] = ColorList.Metal_Bronze,
                                                    [ColorReplacementSlot.C] = ColorList.Metal_BronzeShadow,            
                                                    [ColorReplacementSlot.M] = ColorList.Metal_Bronze,
                                                    [ColorReplacementSlot.Y] = ColorList.Metal_BronzeShadow,
                                                    [ColorReplacementSlot.O] = ColorList.Metal_Brass,
                                                    [ColorReplacementSlot.S] = ColorList.Leather_DullGrey,
                                                    [ColorReplacementSlot.P] = ColorList.Leather_BeltBrown,
                                                },

                                                hair: new Dictionary<ColorReplacementSlot, Color>()
                                                {
                                                    [ColorReplacementSlot.G] = ColorList.Hair_DarkBrown
                                                },

                                                face: new Dictionary<ColorReplacementSlot, Color>()
                                                {
                                                    [ColorReplacementSlot.R] = ColorList.Skin_LightBrown,
                                                    [ColorReplacementSlot.G] = ColorList.Hair_DarkBrown
                                                },

                                                cloak: new Dictionary<ColorReplacementSlot, Color>()
                                                {
                                                    [ColorReplacementSlot.O] = ColorList.Cloth_DeepRed,
                                                    [ColorReplacementSlot.V] = ColorList.Metal_Bronze
                                                },
                                                
                                                shield: new Dictionary<ColorReplacementSlot, Color>()
                                                {
                                                    [ColorReplacementSlot.B] = ColorList.Shield_Blue,
                                                    [ColorReplacementSlot.T] = ColorList.Leather_BeltBrown,
                                                    [ColorReplacementSlot.O] = ColorList.Shield_YellowTrim
                                                }
                                            );
        }
    }

    #endregion
}
