using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrowdControlTrait: Trait
{

	public CrowdControlTrait(string traitName, TraitType traitType, string traitDescription, IconType icon, int roundsLeft):
		   base(traitName, traitType, traitDescription, icon, roundsLeft: roundsLeft, permanent: false)
	{

	}

    public CrowdControlTrait(string traitName, TraitType traitType, string traitDescription, IconType icon) :
       base(traitName, traitType, traitDescription, icon)
    {

    }

    public override bool preventsCombatAction()
	{
		return true;
	}
}
