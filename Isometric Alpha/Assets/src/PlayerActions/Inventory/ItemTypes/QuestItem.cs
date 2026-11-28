using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class QuestItem: EssentialItem,IJSONConvertable
{
	public const string subtypeName = "Quest";
	private int questID;
	
	public QuestItem(ItemListID listId, string key, string loreDescription, int ID): base(listId, key, loreDescription, subtypeName) 
	{
		questID = ID;
	}
	
	public QuestItem(ItemListID listId, string key, string loreDescription, int ID, int quantity): base(listId, key, loreDescription, subtypeName, quantity) 
	{
		questID = ID;
	}
	
	public QuestItem(ItemListID listId, string key, string loreDescription, int worth, int ID, int quantity): base(listId, key, loreDescription, subtypeName, worth, quantity) 
	{
		questID = ID;
	}
	
	public override IconType getTypeIcon()
	{
		return IconType.QuestItem;
	}
	
	public int getQuestID(){
		
		return questID;
	}	

}