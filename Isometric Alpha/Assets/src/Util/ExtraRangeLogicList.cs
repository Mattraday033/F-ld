using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public delegate void ExtraRangeLogic(CombatAction action, Selector selector);

public static class ExtraRangeLogicList
{
    public readonly static ExtraRangeLogic combineAllExtraRanges = (action, selector) =>
    {

    };

}