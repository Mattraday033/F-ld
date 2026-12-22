using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GraphicRaycasterShield : MonoBehaviour,
    IPointerClickHandler,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerMoveHandler
{
    //Off on hover panels: InputSystemUIInputModule sends pointer-move to everything already hovered before it sends
    //pointer-enter, using the same event data, so a shield on a panel's root would mark every enter inside the panel
    //as used and stop nested hovers (such as a SlotIconHover in an inspected panel) from reacting
    public bool blockHoverEvents = true;

    public void OnPointerClick(PointerEventData eventData)
    {
        eventData.Use();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        eventData.Use();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        eventData.Use();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (blockHoverEvents)
        {
            eventData.Use();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (blockHoverEvents)
        {
            eventData.Use();
        }
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (blockHoverEvents)
        {
            eventData.Use();
        }
    }
}
