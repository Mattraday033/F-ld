using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class RendererUtil
{
    public static void updatePolygonCollider(GraphicRenderer graphicRenderer, PolygonCollider2D polygonCollider2D)
    {
        if(graphicRenderer.sprite == null || graphicRenderer.sprite.GetPhysicsShapeCount() <= 0)
        {
            return;
        }

        List<Vector2> pointsList = new List<Vector2>();

        graphicRenderer.sprite.GetPhysicsShape(0, pointsList);

        //the physics shape is in unflipped sprite space, while flipping mirrors the rendered sprite around its pivot (local origin)
        if(graphicRenderer.flipX || graphicRenderer.flipY)
        {
            for(int index = 0; index < pointsList.Count; index++)
            {
                Vector2 point = pointsList[index];

                pointsList[index] = new Vector2(graphicRenderer.flipX ? -point.x : point.x,
                                                graphicRenderer.flipY ? -point.y : point.y);
            }
        }

        polygonCollider2D.points = pointsList.ToArray();
    }
}
