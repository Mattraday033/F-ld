using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;

[System.Serializable]
public class Selector : ICloneable
{
	public SelectorTemplate? template;

	private bool alwaysWhite = false;
	public bool alwaysRed = false;
    public bool hoverSelector = false;

    private bool _Visible = true;
    public bool visible
    {
        private set
        {
            _Visible = value;
        }
        get
        {
            return _Visible;
        }
    }

	public bool selfTargeting = false;
	
    private GridCoords _StartingCoords;
    public GridCoords startingCoords
    {
        private set
        {
            _StartingCoords = value.clone();
        }
        get
        {
            return _StartingCoords.clone();
        }
    }
    private Rect rect;
	
	private bool[,] spaces;
	
    // public int startUpperBounds { private set{} get { return startingCoords.row; }}
    // public int startLowerBounds { private set{} get { return startingCoords.row + (int) rect.height - 1; }}

    // public int startLeftBounds { private set{} get { return startingCoords.col; }}
    // public int startRightBounds { private set{} get { return startingCoords.col + (int) rect.width - 1; }}

    public int upperBounds { private set{} get { return (int) rect.y; }}
    public int lowerBounds { private set{} get { return (int) rect.y + (int) rect.height - 1; }}

    public int leftBounds { private set{} get { return (int) rect.x; }}
    public int rightBounds { private set{} get { return (int) rect.x + (int) rect.width - 1; }}

    public int currentRow { private set{} get { return (int) rect.y; }}
    public int currentCol { private set{} get { return (int) rect.x; }}

	public Selector(
        int width,
        int height,
		GridCoords startingCoords,
		bool[,] spaces,
        bool alwaysWhite = false,
        SelectorTemplate? template = null)
	{

		this.template = template;

		this.startingCoords = startingCoords;

        this.rect = new Rect(x: startingCoords.col, y: startingCoords.row, width: width, height: height);

		this.spaces = spaces;

        this.alwaysWhite = alwaysWhite;
	}

    public bool singleTile()
    {
        return rect.width == 1 && rect.height == 1;
    }

	public GridCoords getCoords()
	{
		return new GridCoords(rect.y, rect.x);
	}
	
	public GridCoords[] getAllSelectorCoords(bool includeIllegalCoords = false)
	{
		List<GridCoords> allSelectorCoords = new List<GridCoords>();
		
		for(int row = 0; row < spaces.GetLength(0); row++)
		{
            for(int col = 0; col < spaces.GetLength(1); col++)
            {
                if(spaces[row,col])
                {
                    GridCoords currentGridCoord = new GridCoords(rect.y + row, rect.x + col);
                
                    if(includeIllegalCoords || 
                        !((getCoords().isWithinEnemySection() && !currentGridCoord.isWithinEnemySection()) || 
                        (getCoords().isWithinAllySection() && !currentGridCoord.isWithinAllySection())))
                    {
                        allSelectorCoords.Add(currentGridCoord);
                    }
                }
            }
		}

		return allSelectorCoords.ToArray();
	}

	public override bool Equals(object obj)
	{
		Selector other = (Selector) obj;
		
		if(other.getAllSelectorCoords().Equals(getAllSelectorCoords()))
		{
			return true;
		}

		return false;
	}
	
	public override int GetHashCode()
	{
        string allCoords = "";
        GridCoords[] gridCoords = getAllSelectorCoords();

        foreach(GridCoords coords in gridCoords)
        {
            allCoords += coords.ToString();
        }

		return allCoords.GetHashCode();
	}

	public virtual bool wasGenerated()
	{
		return false;
	}
	
	public bool allTilesAreLegal()
	{
        return rect.y >= CombatGrid.rowUpperBounds && rect.y + rect.height-1 <= CombatGrid.allyRowLowerBounds && 
                rect.x >= CombatGrid.colLeftBounds && rect.x + rect.width-1 <= CombatGrid.colRightBounds && !crossesBattlefieldDivide();
	}
	
	private bool crossesBattlefieldDivide()
	{
		if(singleTile() || rect.height == 1)
		{
			return false;
		}
		
        return CombatGrid.positionIsOnEnemySide(getCoords()) && rect.y + (rect.height-1) > CombatGrid.enemyRowLowerBounds;
	}
	
	public bool containsTarget(Stats target)
	{
		return target.positions.Any(p => containsTarget(p));
	}
	
	public bool containsTarget(GridCoords target)
	{
		GridCoords[] allSelectorCoords = getAllSelectorCoords();

		foreach(GridCoords coord in allSelectorCoords)
		{
			if(target.Equals(coord))	
			{
				return true;
			}
		}
		
		return false;
	}
	
	public void setToStartLocation()
	{
        setToLocation(startingCoords);
	}

	public void setToClosestLegalLocation(GridCoords coords)
	{
		setToLocation(SelectorManager.findLegalCoordsContainingMandatoryTarget(this, coords));
	}

	public void setToLocation(GridCoords coords, bool declareSelectors = true)
	{
        rect.x = coords.col;
        rect.y = coords.row;

        if(declareSelectors && visible)
        {
            SelectorManager.declareSelectors();
        }
	}
	
	public bool onEnemySide()
	{
		return getCoords().isWithinEnemySection();
	}
	
	public bool onAllySide()
	{
		return getCoords().isWithinAllySection();
	}
	
	//every GameObject of a combatant carries the same tag, so the one on the cell will do
	public bool hasAtLeastOneTarget(string[] tagCriteria)
	{
        List<Stats> targetsQueuedToMove = new List<Stats>();

		foreach (Combatant combatant in getAllTargets())
		{
            Stats stats = combatant.stats;

			bool queuedToMove = RepositionChainLookup.isQueuedToMove(stats);

			if (GameObjectUtil.tagMatchesCriteria(combatant.gameObject, tagCriteria) && !queuedToMove)
			{
				return true;
			} else if(queuedToMove)
            {
                targetsQueuedToMove.Add(stats);
            }
		}

        highlightRepositionClones(targetsQueuedToMove);

        return false;
	}

    //a target queued to move is drawn by the placeholder at the end of its chain, which is what gets highlighted
    private static void highlightRepositionClones(List<Stats> targetsQueuedToMove)
    {
        foreach(Stats target in targetsQueuedToMove)
        {
            if(!RepositionChainLookup.tryGetFinalPlaceholder(target, out Stats finalPlaceholder))
            {
                continue;
            }

            Combatant placeholder = finalPlaceholder.getCombatant();

            if(placeholder != null && placeholder.hover != null)
            {
                placeholder.hover.createOutlineAndStartFade();
            }
        }
    }

	public bool hasAtLeastOneLivingTarget(string[] tagCriteria)
	{
        List<Stats> targetsQueuedToMove = new List<Stats>();

		foreach (Combatant combatant in getAllTargets())
		{
            Stats stats = combatant.stats;

			if (stats.isDead)
			{
				continue;
			}

			bool queuedToMove = RepositionChainLookup.isQueuedToMove(stats);

			if (GameObjectUtil.tagMatchesCriteria(combatant.gameObject, tagCriteria) && !queuedToMove)
			{
				return true;
			}else if(queuedToMove)
            {
                targetsQueuedToMove.Add(stats);
            }
		}

        highlightRepositionClones(targetsQueuedToMove);

		return false;
	}
	
	public bool hasAtLeastOneMandatoryTarget()
	{
		GridCoords[] targetTileCoords = getAllSelectorCoords();

		foreach (GridCoords targetTileCoord in targetTileCoords)
		{
			if (CombatGrid.tryGetCombatantAt(targetTileCoord, out Combatant targetCombatant) &&
                    Helpers.hasQuality<Trait>(targetCombatant.stats.traitContainer, t => t.isMandatoryTarget()) &&
                    !RepositionChainLookup.isQueuedToMove(targetCombatant.stats))
			{
				return true;
			}
		}

		return false;
	}
	
	public GridCoords getFirstCombatantCoords()
	{
		GridCoords[] allSelectorCoords = getAllSelectorCoords();

		foreach (GridCoords coord in allSelectorCoords)
		{
			if (CombatGrid.combatantExistsAtCoords(coord))
			{
				return coord;
			}
		}

		return getCoords();
	}

	//one entry per selector cell with a Combatant on it, so a multi cell combatant appears once per cell it covers
	public List<Combatant> getAllTargets()
	{
        GridCoords[] targetTileCoords = getAllSelectorCoords();
        List<Combatant> allActionTargets = new List<Combatant>();

        foreach (GridCoords targetTileCoord in targetTileCoords)
        {
			if(CombatGrid.tryGetCombatantAt(targetTileCoord, out Combatant target))
			{
                allActionTargets.Add(target);
            }
        }

		return allActionTargets;
    }

    //one entry per Combatant, no matter how many of the selector's cells it covers
    public List<Combatant> getAllUniqueTargets()
    {
        //the value is how many of the selector's cells the Combatant covers
        Dictionary<Combatant, int> uniqueTargets = new Dictionary<Combatant, int>();

        foreach (GridCoords coord in getAllSelectorCoords())
        {
            if(!CombatGrid.tryGetCombatantAt(coord, out Combatant target))
            {
                continue;
            }

            uniqueTargets.TryGetValue(target, out int cellsCovered);
            uniqueTargets[target] = cellsCovered + 1;
        }

        return uniqueTargets.Keys.ToList();
    }

    public List<Stats> getAllPreviewTargetClones()
    {
        return getAllTargets().Select(c => c.stats.getPreviewClone()).ToList();
    }

    public int countHealthBarOccurances(HealthBarManager healthBar)
    {
        int healthBarOccurances = 0;

        foreach (Combatant target in getAllTargets())
        {
			if(target.primaryHealthBar == healthBar)
            {
                healthBarOccurances++;
            }
        }

        return healthBarOccurances;
    }

    public void setToCurrentSelector()
	{
		SelectorManager.currentSelector = this;
        SelectorManager.declareSelectors();
	}
	
    public void setToColor()
    {
        Color color = Color.white;

        if(CombatStateManager.inCombat && 
            PlayerStateManager.currentActivity == CurrentActivity.InTutorialSequence &&
            template != SelectorTemplate.PlayerCursor)
        {
            switch(TutorialSequenceStep.getCurrentTutorialSelectorState())
            {
                case TutorialSelectorState.Orange:
		            color = ColorList.intimidateIndicatorOrange;
                    break;
                case TutorialSelectorState.Yellow:
                    color = Color.yellow;
                    break;
                default:
                    break;
            }

        } else
        {
            if(alwaysRed)
            {
                color = ColorList.intimidateIndicatorOrange;
            } else if(alwaysWhite)
            {
                color = Color.white;
            } else
            {
                switch(PlayerStateManager.currentActivity)
                {
                    case CurrentActivity.ChoosingAbility:
                    case CurrentActivity.ChoosingLocation:
                        color = ColorList.intimidateIndicatorOrange;
                        break;
                    case CurrentActivity.ChoosingTertiary:
                        color = Color.yellow;
                        break;
                }
            }
        }

        if(hoverSelector)
        {
            color = new Color(color.r, color.g, color.b, ColorList.hoverSelectorAlpha);
        }

        this.setTilesToColor(color);
    }

	public bool targetsImmobileTarget()
	{
		GridCoords[] allSelectorCoords = getAllSelectorCoords();
		
		foreach(GridCoords coords in allSelectorCoords)
		{
			if(!CombatGrid.tryGetCombatantAt(coords, out Combatant target))
			{
				continue;
			}

			if(Helpers.hasQuality<Trait>(target.stats.traitContainer, t => t.isImmobile()))
			{
				return true;
			}
		}
		
		return false;
	}

	public Selector clone()
	{
		Selector selectorClone = (Selector) Clone();

        selectorClone.startingCoords = startingCoords.clone();
        selectorClone.visible = false;

		return selectorClone;
	}
	
	public object Clone()
    {
        return this.MemberwiseClone();
    }
} 
