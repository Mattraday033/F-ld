using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PartyMemberWeaponList
{

    public readonly static List<Item> partyMemberWeapons = new List<Item>();

    //no party member weapons are defined yet, but the list keeps its place in ItemList.allItems.
    //An item's index is its position in this list, so new items go at the end
    public static void init()
    {
        List<Item> items = new List<Item>()
        {

        };

        partyMemberWeapons.Clear();
        partyMemberWeapons.AddRange(items);
    }

}
