using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MandatoryTargetTrait: Trait
{
    private double percentageDamageReduction = 0.0;

    public MandatoryTargetTrait(string traitName, TraitType traitType, string traitDescription, IconType icon):
	base(traitName, traitType, traitDescription, icon)
	{
		
	}	
	
	public MandatoryTargetTrait(string traitName, TraitType traitType, string traitDescription, IconType icon, int roundsLeft, double percentageDamageReduction) :
	base(traitName, traitType, traitDescription, icon, roundsLeft: roundsLeft)
	{
		this.percentageDamageReduction = percentageDamageReduction;
    }
	
	public override bool isMandatoryTarget()
	{
		return true;
	}
}
