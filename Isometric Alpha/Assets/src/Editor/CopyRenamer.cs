using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

//renames copied game objects from Unity's "Option 1 (1)" to the next free number, "Option 2".
//Unity only reports that an object was created, not that it was copied, so any new object named in Unity's "(1)" format is renamed.
//Turned on and off with Tools/Naming/Number Copies Without Parentheses, which is remembered on this computer only
[InitializeOnLoad]
public static class CopyRenamer
{
    private const string menuPath = "Tools/Naming/Number Copies Without Parentheses";
    private const string enabledKey = "CopyRenamer.enabled";

    //the number Unity adds to a copy, such as the " (1)" in "Option 1 (1)"
    private static readonly Regex copySuffix = new Regex(@"^(.+) \(\d+\)$");
    //a number the original already had, such as the "1" in "Option 1"
    private static readonly Regex trailingNumber = new Regex(@"^(.+) (\d+)$");

    private static bool enabled
    {
        get { return EditorPrefs.GetBool(enabledKey, true); }
        set { EditorPrefs.SetBool(enabledKey, value); }
    }

    static CopyRenamer()
    {
        ObjectChangeEvents.changesPublished += onChangesPublished;
    }

    [MenuItem(menuPath)]
    private static void toggleEnabled()
    {
        enabled = !enabled;
    }

    [MenuItem(menuPath, true)]
    private static bool updateCheckmark()
    {
        Menu.SetChecked(menuPath, enabled);
        return true;
    }

    private static void onChangesPublished(ref ObjectChangeEventStream stream)
    {
        //objects spawned by the running game keep the names it gave them
        if(!enabled || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        List<GameObject> copies = new List<GameObject>();

        for(int index = 0; index < stream.length; index++)
        {
            if(stream.GetEventType(index) != ObjectChangeKind.CreateGameObjectHierarchy)
            {
                continue;
            }

            stream.GetCreateGameObjectHierarchyEvent(index, out CreateGameObjectHierarchyEventArgs createEvent);

            GameObject created = EditorUtility.InstanceIDToObject(createEvent.instanceId) as GameObject;

            if(created != null && copySuffix.IsMatch(created.name))
            {
                copies.Add(created);
            }
        }

        //several objects copied at once are numbered from the top of the hierarchy down
        copies.Sort((first, second) => first.transform.GetSiblingIndex().CompareTo(second.transform.GetSiblingIndex()));

        foreach(GameObject copy in copies)
        {
            rename(copy);
        }
    }

    //isn't recorded as its own undo step, so a single undo still removes the copy
    private static void rename(GameObject copy)
    {
        copy.name = getNextName(copy);

        if(PrefabUtility.IsPartOfPrefabInstance(copy))
        {
            PrefabUtility.RecordPrefabInstancePropertyModifications(copy);
        }

        EditorUtility.SetDirty(copy);
    }

    private static string getNextName(GameObject copy)
    {
        string baseName = copySuffix.Match(copy.name).Groups[1].Value;
        int number = 0;
        int digits = 1;

        Match numberMatch = trailingNumber.Match(baseName);

        //a number too long for an int is left as part of the name
        if(numberMatch.Success && int.TryParse(numberMatch.Groups[2].Value, out int originalNumber) && originalNumber < int.MaxValue)
        {
            baseName = numberMatch.Groups[1].Value;
            number = originalNumber;
            //keeps leading zeros, so "Option 01" is followed by "Option 02"
            digits = numberMatch.Groups[2].Value.Length;
        }

        HashSet<string> siblingNames = getSiblingNames(copy);
        string nextName;

        do
        {
            number++;
            nextName = baseName + " " + number.ToString("D" + digits);
        } while(siblingNames.Contains(nextName));

        return nextName;
    }

    private static HashSet<string> getSiblingNames(GameObject copy)
    {
        HashSet<string> names = new HashSet<string>();
        Transform parent = copy.transform.parent;

        if(parent != null)
        {
            foreach(Transform sibling in parent)
            {
                names.Add(sibling.name);
            }

            return names;
        }

        Scene scene = copy.scene;

        if(scene.IsValid() && scene.isLoaded)
        {
            foreach(GameObject root in scene.GetRootGameObjects())
            {
                names.Add(root.name);
            }
        }

        return names;
    }
}
