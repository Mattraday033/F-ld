using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class Key: EssentialItem, IJSONConvertable
{
	public const string subtypeName = "Key";
	private int ID;
	
	public Key(ItemListID listId, string key, string loreDescription, int ID): base(listId, key, loreDescription, subtypeName) 
	{
		this.ID = ID;
	}
	
	public Key(ItemListID listId, string key, string loreDescription, int worth, int ID, int quantity): base(listId, key, loreDescription, subtypeName, worth, quantity) 
	{
		this.ID = ID;
	}
	
 	public override IconType getTypeIcon()
	{
		return IconType.Key;
	}
	
	public override int getID()
	{
		return ID;
	}

}
