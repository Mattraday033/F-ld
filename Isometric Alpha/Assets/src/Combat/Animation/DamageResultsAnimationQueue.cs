using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

//holds the results of each hit until AnimationData.AdvanceAllAnimationQueues says to show them.
//Every coordinate has its own queue, and each advance plays the next bundle on all of them at once
public static class DamageResultsAnimationQueue
{
    private static Dictionary<GridCoords, Queue<DamageAnimationBundle>> dictionaryOfQueues = new Dictionary<GridCoords, Queue<DamageAnimationBundle>>();

    //empty queues are removed as they run out, so any queue left has a bundle in it
    public static bool hasBundles { get { return dictionaryOfQueues.Count > 0; } }

    //statics survive between play sessions with domain reload disabled, so last session's queues and listener are dropped
    [RuntimeInitializeOnLoadMethod]
    private static void init()
    {
        dictionaryOfQueues = new Dictionary<GridCoords, Queue<DamageAnimationBundle>>();

        AnimationData.AdvanceAllAnimationQueues.RemoveListener(advance);
        AnimationData.AdvanceAllAnimationQueues.AddListener(advance);
    }

    public static void add(DamageAnimationBundle bundle)
    {
        if(bundle == null)
        {
            return;
        }

        //with no cell there's no queue to wait in
        if(!bundle.coords.HasValue)
        {
            playSafely(bundle);
            return;
        }

        GridCoords coords = bundle.coords.Value;

        if(!dictionaryOfQueues.ContainsKey(coords))
        {
            dictionaryOfQueues[coords] = new Queue<DamageAnimationBundle>();
        }

        dictionaryOfQueues[coords].Enqueue(bundle);
    }

    public static void advance()
    {
        List<DamageAnimationBundle> bundles = new List<DamageAnimationBundle>();

        foreach(GridCoords coords in dictionaryOfQueues.Keys.ToList())
        {
            Queue<DamageAnimationBundle> queue = dictionaryOfQueues[coords];

            bundles.Add(queue.Dequeue());

            if(queue.Count == 0)
            {
                dictionaryOfQueues.Remove(coords);
            }
        }

        //played once they're all off the queues, so nothing a bundle sets off can disturb the loop above
        foreach(DamageAnimationBundle bundle in bundles)
        {
            playSafely(bundle);
        }
    }

    //this runs inside the attacker's animation coroutine, and an exception there would stop it before it's untracked,
    //leaving combat waiting on it forever
    private static void playSafely(DamageAnimationBundle bundle)
    {
        try
        {
            bundle.play();
        } catch(Exception e)
        {
            Debug.LogException(e);
        }
    }

    //drops everything still waiting without playing it
    public static void clear()
    {
        foreach(Queue<DamageAnimationBundle> queue in dictionaryOfQueues.Values)
        {
            foreach(DamageAnimationBundle bundle in queue)
            {
                bundle.discard();
            }
        }

        dictionaryOfQueues.Clear();
    }
}
