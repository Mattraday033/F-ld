using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class SelectorContainer
{
    private Selector _Selector;
    public Selector selector
    {
        get
        {
            return _Selector;
        }
        set
        {
            _Selector = value;

            //these belong to the selector being replaced
            followUpSelectors.Clear();
        }
    }

    //shown along with selector. Add to it after setting selector, as that empties it
    public readonly List<Selector> followUpSelectors = new List<Selector>();
}

public static class CombatHoverTileManager
{
    public readonly static UnityEvent<SelectorContainer> GetHoverSelector = new UnityEvent<SelectorContainer>();
    private static Dictionary<GridCoords, CombatHoverTile> hoverTileDict;

    public static void createCombatTileHoverGrid()
    {
        Transform parent = CombatHoverTileParent.getCombatHoverTileParent();

        for(int row = CombatGrid.enemyRowUpperBounds; row <= CombatGrid.allyRowLowerBounds; row++)
        {
            for(int col = CombatGrid.colLeftBounds; col <= CombatGrid.colRightBounds; col++)
            {
                CombatHoverTile tile = GameObject.Instantiate(Resources.Load<GameObject>(PrefabNames.combatHoverTile), parent).GetComponent<CombatHoverTile>();

                tile.setTargetCoords(row, col);
                tile.transform.position = CombatGrid.getPositionAt(row, col);

                hoverTileDict.Add(new GridCoords(row, col), tile);
            }
        }
    }

    public static void hideAllTiles()
    {
        foreach(CombatHoverTile tile in hoverTileDict.Values)
        {
            tile.hideTile();
        }
    }

    public static void setTilesToColor(this Selector selector, Color color)
    {
        GridCoords[] allCoordsToColor = selector.getAllSelectorCoords();

        foreach(GridCoords coords in allCoordsToColor)
        {
            hoverTileDict.TryGetValue(coords, out CombatHoverTile tile);

            if(tile != null)
            {
                tile.setColor(color);
            }
        }
    }

    public static Selector getHoverSelector()
    {
        return getHoverSelectorContainer().selector;
    }

    //the hover selector and its follow up selectors. Empty when nothing is being hovered over
    public static List<Selector> getAllHoverSelectors()
    {
        SelectorContainer container = getHoverSelectorContainer();
        List<Selector> hoverSelectors = new List<Selector>();

        if(container.selector != null)
        {
            hoverSelectors.Add(container.selector);
        }

        hoverSelectors.AddRange(container.followUpSelectors);

        return hoverSelectors;
    }

    private static SelectorContainer getHoverSelectorContainer()
    {
        SelectorContainer container = new SelectorContainer();

        if(CombatStateManager.whoseTurn == WhoseTurn.Player)
        {
            GetHoverSelector.Invoke(container);
        }

        return container;
    }

    public static void resetHoverTileDict()
    {
        hoverTileDict = new Dictionary<GridCoords, CombatHoverTile>();
    }

    [RuntimeInitializeOnLoadMethod]
    private static void init()
    {
        hoverTileDict = new Dictionary<GridCoords, CombatHoverTile>();

        CombatStateManager.OnCombatEnd.AddListener(resetHoverTileDict);
        LoadSaveFile.OnLoadResetData.AddListener(resetHoverTileDict);
    }

}
