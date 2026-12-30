using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SaveDefaultValues
{

    public const string defaultStatRequirementType = "None";

    public const string badSaveName = "Bad Save";
    public const int badSaveNumber = 0;

    public const string defaultZoneName = ZoneKeyList.lovashiCamp;
    public const string defaultLocationName = LocationNameList.slaveShackTwo;
    public const bool defaultBoolFalse = false;
    public const bool defaultBoolTrue = true;

    public const string defaultPlayerName = "Brandon";

    public const string defaultPortraitName = NPCNameList.thatch;
    public const string defaultSpriteName = NPCNameList.thatch;

    public readonly static Color defaultSkinColor = ColorList.Skin_LightBrown;
    public readonly static Color defaultHairColor = ColorList.Hair_DarkBrown;
    public readonly static Color defaultClothColor = ColorList.Cloth_FadedRed;

    public const int defaultIndexNegativeOne = -1;
    public const int defaultStatZero = 0;
    public const int defaultStatOne = 1;
    public const int defaultStatTwo = 2;

    public const float defaultMonsterPackStartingPosition = 999999f;

    public const Facing defaultFacing = Facing.SouthWest;

    public const string defaultCurrentFlags = "{\"newGame\": true}";
    public const string defaultCurrentShopkeeperIntimidatedFlags = "{}";

    public readonly static SkillType defaultSkillType = SkillType.Intimidate;
    public readonly static Vector3Int defaultPlayerCell = new Vector3Int(7,1,0);
    public readonly static string[] defaultEmptyStringArray = new string[0];
    public readonly static int[] defaultEmptyIntArray = new int[0];
    public readonly static bool[] defaultEmptyBoolArray = new bool[0];
    public readonly static GridCoords[] defaultEmptyGridCoordsArray = new GridCoords[0];
    public readonly static GridCoords defaultPlayerFormationPosition = new GridCoords(0,1);
    public readonly static InventoryWrapper[] defaultEmptyInventoryWrapperArray = new InventoryWrapper[0];
    public readonly static EnemyStatWrapper[] defaultEmptyEnemyStatsWrapperArray = new EnemyStatWrapper[0];
    public readonly static StatsWrapper[] defaultEmptyStatsWrapperArray = new StatsWrapper[0];
    public readonly static FlagWrapper[] defaultEmptyFlagWrapperArray = new FlagWrapper[0];
    public readonly static QuestWrapper[] defaultEmptyQuestWrapperArray = new QuestWrapper[0];
    public readonly static string[] defaultEmptyMonsterPackList = new string[0];
    public readonly static NewAbilityWrapper[] defaultEmptyNewAbilityWrapperArray = new NewAbilityWrapper[0];

    public readonly static string[] defaultEmptyEquimentArray = new string[6] {
                                                                        null,
                                                                        null,
                                                                        "{\"listIndex\":\"2\",\"itemIndex\":\"0\",\"quantity\":\"1\"}",
                                                                        null,
                                                                        null,
                                                                        null
                                                                     };
    public readonly static string[] defaultEmptyCombatActionArray = new string[8] {
                                                                            null,
                                                                            null,
                                                                            null,
                                                                            null,
                                                                            null,
                                                                            null,
                                                                            null,
                                                                            null
                                                                         };

}

public static class InteriorDefaultValues
{
    public const string badString = "Bad String";
    public const bool badBool = false;
    public readonly static string[] defaultEmptyStringArray = new string[0];
    public readonly static QuestListStepWrapper[] defaultEmptyQuestListStepWrapperArray = new QuestListStepWrapper[0];
}

