using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlotIconImage : Image
{
    public SlotIconHover parentIcon;

    //item art drawn to sit inside a bubble, rather than fill the slot like a UI symbol
    private readonly static IconType[] iconsInBubble = new IconType[]
    {
        IconType.Chew,

        IconType.Bandages,
        IconType.BronzeBar,
        IconType.BronzeSpear,
        IconType.Cape,
        IconType.Cudgel,
        IconType.CurvedDagger,
        IconType.FryingPan,
        IconType.Mallet,
        IconType.Meat,
        IconType.OneHandedPick,
        IconType.Plank,
        IconType.ProperFood,
        IconType.Rations,
        IconType.RockCake,
        IconType.SharpRock,
        IconType.Shiv,
        IconType.SmallCoinPurse,
        IconType.SmokeBomb,
        IconType.Staff,
        IconType.Tea,
        IconType.Thinblade,
        IconType.TwoHandedPick,
        IconType.Whip,
        IconType.WickedKnife,
        IconType.WornBow
    };

    //the sprites' names, since a slot is handed a Sprite rather than the IconType it came from. Built on first use
    private static HashSet<string> spriteNamesInBubble;

    public void setSprite(Sprite newSprite)
    {
        sprite = newSprite;

        if(sprite != null && parentIcon != null && spriteNameShouldBeInBubble(sprite.name))
        {
            parentIcon.revealBubble();
        } else if(parentIcon != null && parentIcon.bubble != null)
        {
            parentIcon.bubble.gameObject.SetActive(false);
        }
    }

    public static bool spriteNameShouldBeInBubble(string spriteName)
    {
        if(spriteNamesInBubble == null)
        {
            spriteNamesInBubble = new HashSet<string>();

            foreach(IconType icon in iconsInBubble)
            {
                spriteNamesInBubble.Add(IconSpriteList.getFileName(icon));
            }
        }

        return spriteNamesInBubble.Contains(spriteName);
    }

}
