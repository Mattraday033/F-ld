using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

//tracks which combatants are queued to move and the placeholders showing where they'll land.
//Pushing a placeholder makes a placeholder of its own, so a combatant hit by several queued moves forms a chain:
//original -> placeholder -> placeholder of that placeholder, and so on.
//A placeholder whose move has already run stays linked until the resolving phase ends,
//so actions queued against it can still find the combatant it stood for
public static class RepositionChainLookup
{
    //placeholders share their original's uniqueName, which Stats.Equals compares, so everything here is keyed by reference
    private sealed class ByReference : IEqualityComparer<Stats>
    {
        public bool Equals(Stats a, Stats b) => ReferenceEquals(a, b);
        public int GetHashCode(Stats stats) => RuntimeHelpers.GetHashCode(stats);
    }

    private static readonly ByReference byReference = new ByReference();

    //placeholder -> the Stats whose queued move made it
    private static Dictionary<Stats, Stats> moverOf = new Dictionary<Stats, Stats>(byReference);
    //mover -> the placeholders its queued moves made, oldest first
    private static Dictionary<Stats, List<Stats>> placeholdersOf = new Dictionary<Stats, List<Stats>>(byReference);
    //placeholders whose move has run, so they're off the grid but still linked
    private static HashSet<Stats> removed = new HashSet<Stats>(byReference);

    [RuntimeInitializeOnLoadMethod]
    private static void init()
    {
        clear();

        CombatStateManager.OnCombatEnd.AddListener(clear);
        LoadSaveFile.OnLoadResetData.AddListener(clear);
    }

    public static void clear()
    {
        moverOf = new Dictionary<Stats, Stats>(byReference);
        placeholdersOf = new Dictionary<Stats, List<Stats>>(byReference);
        removed = new HashSet<Stats>(byReference);
    }

    #region Changing Chains

    public static void link(Stats mover, Stats placeholder)
    {
        if(mover == null || placeholder == null)
        {
            return;
        }

        moverOf[placeholder] = mover;

        if(!placeholdersOf.TryGetValue(mover, out List<Stats> placeholders))
        {
            placeholders = new List<Stats>();
            placeholdersOf[mover] = placeholders;
        }

        placeholders.Add(placeholder);
    }

    //the placeholder's move ran. It stays linked so later units queued against it still reach the original
    public static void markRemoved(Stats placeholder)
    {
        if(placeholder != null && moverOf.ContainsKey(placeholder))
        {
            removed.Add(placeholder);
        }
    }

    //the action that made the placeholder was unqueued, so it leaves the chain entirely.
    //Any placeholders made from it are handed to its mover, so the chain above them stays whole
    public static void unlink(Stats placeholder)
    {
        if(placeholder == null || !moverOf.TryGetValue(placeholder, out Stats mover))
        {
            return;
        }

        moverOf.Remove(placeholder);
        removed.Remove(placeholder);

        if(placeholdersOf.TryGetValue(mover, out List<Stats> siblings))
        {
            siblings.RemoveAll(p => ReferenceEquals(p, placeholder));
        }

        if(placeholdersOf.TryGetValue(placeholder, out List<Stats> children))
        {
            placeholdersOf.Remove(placeholder);

            foreach(Stats child in children)
            {
                link(mover, child);
            }
        }

        if(placeholdersOf.TryGetValue(mover, out List<Stats> remaining) && remaining.Count == 0)
        {
            placeholdersOf.Remove(mover);
        }
    }

    #endregion

    #region Queries

    //the combatant at the root of the chain the given Stats belongs to; the given Stats when it isn't in a chain
    public static Stats getOriginal(Stats stats)
    {
        Stats current = stats;

        while(current != null && moverOf.TryGetValue(current, out Stats mover))
        {
            current = mover;
        }

        return current;
    }

    public static bool isPlaceholder(Stats stats)
    {
        return stats != null && moverOf.ContainsKey(stats);
    }

    //true while a placeholder made from this Stats, directly or further down its chain, is still on the grid
    public static bool isQueuedToMove(Stats stats)
    {
        return getLivePlaceholders(stats).Count > 0;
    }

    //every placeholder made from this Stats, directly or further down its chain, that's still on the grid
    public static List<Stats> getLivePlaceholders(Stats stats)
    {
        return getLivePlaceholdersWithDepth(stats).Select(entry => entry.placeholder).ToList();
    }

    //the live placeholder furthest down the chain, which is where the combatant will end up.
    //Between equally deep placeholders, the one queued last wins
    public static bool tryGetFinalPlaceholder(Stats stats, out Stats placeholder)
    {
        placeholder = null;
        int deepest = -1;

        foreach((Stats live, int depth) in getLivePlaceholdersWithDepth(stats))
        {
            if(depth >= deepest)
            {
                deepest = depth;
                placeholder = live;
            }
        }

        return placeholder != null;
    }

    private static List<(Stats placeholder, int depth)> getLivePlaceholdersWithDepth(Stats stats)
    {
        List<(Stats placeholder, int depth)> live = new List<(Stats placeholder, int depth)>();

        if(stats != null)
        {
            collectLivePlaceholders(stats, 1, live);
        }

        return live;
    }

    private static void collectLivePlaceholders(Stats mover, int depth, List<(Stats placeholder, int depth)> live)
    {
        if(!placeholdersOf.TryGetValue(mover, out List<Stats> placeholders))
        {
            return;
        }

        foreach(Stats placeholder in placeholders)
        {
            if(!removed.Contains(placeholder))
            {
                live.Add((placeholder, depth));
            }

            collectLivePlaceholders(placeholder, depth + 1, live);
        }
    }

    #endregion
}
