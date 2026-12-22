using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class TreasureItem: Item, IJSONConvertable
{
	

    public const string typeName = "Treasure";
    public const string subtypeName = "Treasure";
	
	public TreasureItem(ItemListID listId, string key, string loreDescription, int worth): base(listId, key, loreDescription, typeName, subtypeName, worth) 
	{
		
	}
	
	public TreasureItem(ItemListID listId, string key, string loreDescription, int worth, int quantity): base(listId, key, loreDescription, typeName, subtypeName, worth, quantity) 
	{
		
	}
	
	public override IconType getTypeIcon()
	{
		return IconType.Treasure;
	}
	
	public override bool mustBeJunk()
	{
		return true;
	}	
}
