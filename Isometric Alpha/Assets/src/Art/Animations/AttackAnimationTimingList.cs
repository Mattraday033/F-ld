using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

//Reads the timing of each weapon pose's attack from Resources/Animations/AttackAnimationTimings.json.
//Each key is a WeaponPose name, or Special for the special attack, followed by one of two suffixes:
//  FrameTimings: how long each frame is shown for, in 60ths of a second
//  EffectIndex: the frame the attack lands on, counted from 0. The hit is shown as that frame starts
//In the editor the file is reread every time, so an edit applies to the next attack without recompiling or reimporting
public static class AttackAnimationTimingList
{
    private const string resourcePath = "Animations/AttackAnimationTimings";
    private const float unitsPerSecond = 60f;

    private const string frameTimingsSuffix = "FrameTimings";
    private const string effectIndexSuffix = "EffectIndex";

    //AnimationData lands the hit on the last frame when it's given this
    public const int noEffectIndex = -1;

    //the special attack is timed the same way for every weapon, so its key isn't a WeaponPose
    private const string specialKey = "Special";

    //the last values that were read successfully, keyed without their suffixes. Timings are in seconds
    private static Dictionary<string, float[]> timings;
    private static Dictionary<string, int> effectIndexes;

    //empty for a pose that isn't in the JSON
    public static float[] getTimings(WeaponPose weaponPose)
    {
        return getTimings(weaponPose.ToString());
    }

    public static float[] getSpecialTimings()
    {
        return getTimings(specialKey);
    }

    //noEffectIndex for a pose that isn't in the JSON
    public static int getEffectIndex(WeaponPose weaponPose)
    {
        loadIfNeeded();

        return effectIndexes.TryGetValue(weaponPose.ToString(), out int effectIndex) ? effectIndex : noEffectIndex;
    }

    private static float[] getTimings(string key)
    {
        loadIfNeeded();

        return timings.TryGetValue(key, out float[] keyTimings) ? keyTimings : new float[0];
    }

    private static void loadIfNeeded()
    {
        if(timings == null || effectIndexes == null || Application.isEditor)
        {
            load();
        }
    }

    private static void load()
    {
        try
        {
            parse(readJson());
        } catch(Exception e)
        {
            //a mistake made while editing the JSON keeps the last good values, rather than breaking the attack
            Debug.LogError("Couldn't read " + resourcePath + ".json: " + e.Message);

            timings = timings ?? new Dictionary<string, float[]>();
            effectIndexes = effectIndexes ?? new Dictionary<string, int>();
        }
    }

    private static string readJson()
    {
#if UNITY_EDITOR
        //read from disk, since Resources only sees an edit once Unity has reimported the file
        return File.ReadAllText(Application.dataPath + "/Resources/" + resourcePath + ".json");
#else
        return Resources.Load<TextAsset>(resourcePath).text;
#endif
    }

    //only replaces the current values once the whole file has been read without a mistake
    private static void parse(string json)
    {
        Dictionary<string, JToken> entries = JsonConvert.DeserializeObject<Dictionary<string, JToken>>(json);

        if(entries == null)
        {
            throw new JsonException("the file is empty");
        }

        Dictionary<string, float[]> parsedTimings = new Dictionary<string, float[]>();
        Dictionary<string, int> parsedEffectIndexes = new Dictionary<string, int>();

        foreach(KeyValuePair<string, JToken> kvp in entries)
        {
            if(kvp.Key.EndsWith(frameTimingsSuffix, StringComparison.Ordinal))
            {
                parsedTimings[removeSuffix(kvp.Key, frameTimingsSuffix)] = parseFrameTimings(kvp.Key, kvp.Value);
            } else if(kvp.Key.EndsWith(effectIndexSuffix, StringComparison.Ordinal))
            {
                parsedEffectIndexes[removeSuffix(kvp.Key, effectIndexSuffix)] = parseEffectIndex(kvp.Key, kvp.Value);
            } else
            {
                throw new JsonException(kvp.Key + " doesn't end in " + frameTimingsSuffix + " or " + effectIndexSuffix);
            }
        }

        timings = parsedTimings;
        effectIndexes = parsedEffectIndexes;
    }

    private static string removeSuffix(string key, string suffix)
    {
        string poseName = key.Substring(0, key.Length - suffix.Length);

        if(poseName != specialKey && !Enum.IsDefined(typeof(WeaponPose), poseName))
        {
            throw new JsonException(key + " doesn't start with a WeaponPose or " + specialKey);
        }

        return poseName;
    }

    private static float[] parseFrameTimings(string key, JToken value)
    {
        if(value == null || value.Type != JTokenType.Array)
        {
            throw new JsonException(key + " isn't a list of timings");
        }

        float[] frameTimings = value.ToObject<float[]>();

        for(int index = 0; index < frameTimings.Length; index++)
        {
            frameTimings[index] /= unitsPerSecond;
        }

        return frameTimings;
    }

    private static int parseEffectIndex(string key, JToken value)
    {
        if(value == null || value.Type != JTokenType.Integer)
        {
            throw new JsonException(key + " isn't a whole number");
        }

        return value.ToObject<int>();
    }
}
