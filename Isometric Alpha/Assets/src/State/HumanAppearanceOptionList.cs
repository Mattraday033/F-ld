using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BodySex
{
    Male,
    Female
}

public static class HumanAppearanceOptionList
{
    public readonly static System.Random random = new();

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
}
