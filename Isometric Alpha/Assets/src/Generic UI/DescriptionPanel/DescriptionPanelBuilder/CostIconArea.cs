using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICostSource
{
    public List<CombatActionCost> costs
    {
        get;
    }
}

public class CombatActionCost
{
    public ActionCostType costType;
    public int costAmount;

    public Sprite costIcon => IconSpriteList.getSprite(costType.getCostIcon());
    public Color fontColor => costType.getCostFontColor();

    public CombatActionCost(ActionCostType costType, int costAmount)
    {
        this.costType = costType;
        this.costAmount = costAmount;
    }

    //costs are mutable, so whatever stores one (CostParams, an action, an action's clone) keeps its own copy
    public CombatActionCost clone()
    {
        return new(costType, costAmount);
    }
}

public class CostIconArea : MonoBehaviour
{
    public int size = 35;
    public float outlineSize = 2f;
    public float fontSize = 18f;
    public Transform costIconParent;

    public Color iconOutlineColor = ColorList.grey25;

    //for icons on a world space canvas, such as the combat ability menu's, whose hover panels need scaling to match
    public bool inWorldSpace;
    public float worldSpaceHoverScale = .36f;

    public void createCostIcons(List<CombatActionCost> costs)
    {
        if (costs == null || costs.Count <= 0) return;

        ExuberanceIcon iconPrefab = Resources.Load<ExuberanceIcon>(PrefabNames.exuberanceIcon);

        foreach (CombatActionCost cost in costs)
        {
            ExuberanceIcon costIcon = Instantiate(iconPrefab, costIconParent);

            costIcon.inWorldSpace = inWorldSpace;
            costIcon.worldSpaceHoverScale = worldSpaceHoverScale;

            costIcon.layoutElement.preferredHeight = size;
            costIcon.layoutElement.preferredWidth = size;

            costIcon.outlineImage.color = iconOutlineColor;

            costIcon.setCost(cost);

            costIcon.fontSize = fontSize;
            costIcon.outlineSize = outlineSize;
        }


    }

}
