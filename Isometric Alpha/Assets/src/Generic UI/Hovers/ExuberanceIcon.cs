using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ExuberanceIcon : SlotIconHover
{
    private const string costPrefix = "Cost: ";
    public const string costSuffix = " Cost";

    //set while a trait cost's icon is hovered, so its hover panels stack vertically
    public static bool forceVerticalLayoutDescriptionPanels;

    public LayoutElement layoutElement;
    public TextMeshProUGUI stackNumberTMP;

    //the hover panel's scale when inWorldSpace is set
    public float worldSpaceHoverScale = .36f;

    //only an icon showing a combat action's cost (set through setCost) gets the cost hover behaviour
    private bool isCost;
    private ActionCostType costType;
    private List<IDescribable> relatedDescribables = new List<IDescribable>();

    public int stackNumber
    {
        get
        {
            return int.Parse(stackNumberTMP.text);
        }
        set
        {
            if(stackNumberTMP != null)
            {
                stackNumberTMP.text = "" + value;
            }
        }
    }

    public float fontSize
    {
        get
        {
            return stackNumberTMP.fontSize;
        }
        set
        {
            if(stackNumberTMP != null)
            {
                stackNumberTMP.fontSize = value;
            }
        }
    }

    public Color fontColor
    {
        get
        {
            return stackNumberTMP.color;
        }
        set
        {
            if(stackNumberTMP != null)
            {
                stackNumberTMP.color = value;
            }
        }
    }

    //shows a combat action's cost: its icon, amount and colour, with a hover explaining the cost.
    //A trait's stacks show the trait's icon, and hovering also shows the trait itself
    public void setCost(CombatActionCost cost)
    {
        isCost = true;
        costType = cost.costType;
        relatedDescribables.Clear();

        string costName = costType.ToFriendlyString();

        if(costTypeIsTrait())
        {
            if(!TraitList.dictionaryOfTraits.ContainsKey(costName))
            {
                Debug.LogError("No Trait associated with ActionCostType: " + costName);
                return;
            }

            Trait costTrait = TraitList.dictionaryOfTraits[costName];
            iconImage.sprite = costTrait.getIconSprite();
            setHoverMessage(HoverMessageList.traitCostKey, HoverMessageList.getMessage(HoverMessageList.traitCostKey));

            relatedDescribables.Add(costTrait);
        } else
        {
            iconImage.sprite = cost.costIcon;
            setHoverMessage(costName, HoverMessageList.getMessage(costName + costSuffix));
        }

        stackNumber = cost.costAmount;
        fontColor = cost.fontColor;
    }

    private bool costTypeIsTrait()
    {
        switch(costType)
        {
            case ActionCostType.Stance:
            case ActionCostType.RedKnife:
            case ActionCostType.BlueShield:
            case ActionCostType.YellowThorn:
            case ActionCostType.GreenLeaf:
                return false;
            default:
                return true;
        }
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        if(isCost && costTypeIsTrait())
        {
            forceVerticalLayoutDescriptionPanels = true;
        }

        base.OnPointerEnter(eventData);
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        if(isCost)
        {
            forceVerticalLayoutDescriptionPanels = false;
        }

        base.OnPointerExit(eventData);
    }

    protected override string getHoverMessageKeyForDisplay()
    {
        return isCost ? costPrefix + base.getHoverMessageKeyForDisplay() : base.getHoverMessageKeyForDisplay();
    }

    protected override float getInWorldSpaceScale()
    {
        return worldSpaceHoverScale;
    }

    public override List<IDescribable> getRelatedDescribables()
    {
        return isCost ? relatedDescribables : base.getRelatedDescribables();
    }
}
