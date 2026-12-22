using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

public static class ZoneOfInfluenceManager
{
    public readonly static UnityEvent FullZOITraitRewrite = new UnityEvent();

    private static bool applyAllZOITraitsQueued = false;

    // The rewrite is batched to the end of the frame. A single state change can invoke
    // FullZOITraitRewrite many times over, so only the first call queues the coroutine; the rest fall out here.
    private static void queueApplyAllZOITraits()
    {
        if(applyAllZOITraitsQueued)
        {
            return;
        }

        applyAllZOITraitsQueued = true;

        if(!CoroutineManager.tryStartCoroutine(applyAllZOITraitsAtEndOfFrame()))
        {
            applyAllZOITraitsQueued = false;
            applyAllZOITraits();
        }
    }

    private static IEnumerator applyAllZOITraitsAtEndOfFrame()
    {
        yield return new WaitForEndOfFrame();

        try
        {
            applyAllZOITraits();
        }
        finally
        {
            applyAllZOITraitsQueued = false;
        }
    }

	private static void applyAllZOITraits()
	{
		List<Stats> listOfAllies = CombatGrid.getAllAliveAllyCombatants();
		
		foreach(Stats ally in listOfAllies)
		{
			List<Trait> zoiTraits = new List<Trait>();
			foreach (GridCoords allyCoords in ally.positions)
			{
				zoiTraits.AddRange(getAllZOITraitsAtCoords(allyCoords));
			}

			ally.removeAllZoneOfInfluenceTraits();

			ally.addTraits(zoiTraits);
		}
	}

	
	private static Trait[] getAllZOITraitsAtCoords(GridCoords coords)
	{
		List<Stats> ZOITargets = CombatGrid.getAllZOITargets(coords); //used to get all creatures both within someone's ZOI
		List<Trait> traits = new List<Trait>();								//and also can be used to get all creatures providing ZOI
																	//benefits back to the target
		foreach(Stats target in ZOITargets)
		{
			if(target.zoneOfInfluenceTrait != null && !(target.zoneOfInfluenceTrait is null) && target.isAlive)
			{
				traits.Add(target.zoneOfInfluenceTrait);
			}
		}
		
		return traits.ToArray();
	}

    [RuntimeInitializeOnLoadMethod]
    private static void init()
    {
        applyAllZOITraitsQueued = false;
        FullZOITraitRewrite.AddListener(queueApplyAllZOITraits);
    }

}
