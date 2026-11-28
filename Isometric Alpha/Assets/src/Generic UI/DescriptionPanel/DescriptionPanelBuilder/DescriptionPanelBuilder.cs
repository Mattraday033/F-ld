using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public enum DescriptionPanelBuildingBlockType
{
    Name = 1, Icon = 2, Text = 3, DamageText = 4, BonusDamageText = 5, Range = 6,
    DescriptionText = 7, PrimaryStat = 8, SecondaryStat = 9, Skills = 10, Exuberances = 11, Item = 12
};

public enum DescriptionPanelBuilderType {Standard = 0, CombatStats = 1, Stats = 2, UpgradeStatsDifference = 3, PlayerSideStats = 4, CombatActionsAndTraits = 5};


public interface IDescribableInBlocks : INameSource
{
    public List<DescriptionPanelBuildingBlock> getDescriptionBuildingBlocks();

    public bool requiresInspectNode();

	public static List<IDescribableInBlocks> getRelatedDescribableInBlocks(IDescribableInBlocks blockOrigin)
	{
		List<IDescribableInBlocks> relatedBlocks = new List<IDescribableInBlocks>();

        if(blockOrigin as IDescribable != null)
        {
            IDescribable describable = blockOrigin as IDescribable;

            List<IDescribable> relatedDescribables = describable.getRelatedDescribables();

            foreach(IDescribable relatedDescribable in relatedDescribables)
            {
                if(relatedDescribable as IDescribableInBlocks != null)
                {
                    relatedBlocks.Add(relatedDescribable as IDescribableInBlocks);
                }
            }
        }

		return relatedBlocks;
	}

	public static List<IDescribableInBlocks> getRelatedBlocks(IDescribable describable)
	{
		List<IDescribableInBlocks> relatedBlocks = new List<IDescribableInBlocks>();

		List<IDescribable> relatedDescribables = describable.getRelatedDescribables();

		foreach (IDescribable relatedDescribable in relatedDescribables)
		{
			relatedBlocks.Add(relatedDescribable as IDescribableInBlocks);
		}

		return relatedBlocks;
	}
}

public class DescriptionPanelBuildingBlock
{
    public DescriptionPanelBuildingBlockType type;

    // The sprite shown beside the row, and separately the HoverMessageList key its hover title and
    // text come from. They usually go together (getKey), but not always: every "Action Type: X" row
    // shares the Type icon, and Bonus Armor borrows the Armor Score icon.
    public IconType icon;
    public string hoverKey;

    public string symbolCharacter;
    public string text;
    public string formula;
    public Item item;

    public DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType type, string text = null, IconType icon = IconType.NoIcon, string formula = null, char symbolChar = ' ', string hoverKey = null)
    {
        this.type = type;

        this.text = text;
        this.icon = icon;
        this.hoverKey = hoverKey ?? HoverMessageList.getKey(icon);

        if(symbolChar == ' ')
        {
            this.symbolCharacter = null;
        } else
        {
            this.symbolCharacter = symbolChar + "";
        }

        this.formula = formula;
        this.item = null;
    }

    public DescriptionPanelBuildingBlock(Item item)
    {
        this.type = DescriptionPanelBuildingBlockType.Item;
        this.icon = IconType.NoIcon;
        this.hoverKey = null;

        this.text = null;
        this.formula = null;
        this.symbolCharacter = null;
        this.item = item;
    }

    public Sprite getIcon()
    {
        return IconSpriteList.getSprite(icon);
    }

    /// <summary>
    /// Whether the row shows an icon slot (sprite and hover) rather than a stat symbol. An Icon block
    /// always does, even with no icon, so a trait without one still clears its row's old sprite.
    /// </summary>
    public bool showsIcon()
    {
        return icon != IconType.NoIcon || hoverKey != null || type == DescriptionPanelBuildingBlockType.Icon;
    }

    #region 
    public static DescriptionPanelBuildingBlock getNameBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Name, text: text);
    }
    public static DescriptionPanelBuildingBlock getActionTypeBlock(string text, string hoverKey)
    {
        return new DescriptionPanelTypeBuildingBlock(text, hoverKey);
    }

    public static DescriptionPanelBuildingBlock getDamageBlock(string text, string formula)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.DamageText, text: text,formula: formula);
    }

    public static DescriptionPanelBuildingBlock getBonusDamageBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.BonusDamageText, text: text, formula: text);
    }

    public static DescriptionPanelBuildingBlock getBonusDamageBlock(string text, string formula)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.BonusDamageText, text: text, formula: formula);
    }

    public static DescriptionPanelBuildingBlock getCritBlock(string text, string formula)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Crit, formula);
    }

    public static DescriptionPanelBuildingBlock getInvulnerableBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Invulnerability);
    }

    public static DescriptionPanelBuildingBlock getInvulnerableBlock(string text, string formula)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Invulnerability, formula);
    }

    public static DescriptionPanelBuildingBlock getVulnerableBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Vulnerability);
    }

    public static DescriptionPanelBuildingBlock getVulnerableBlock(string text, string formula)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Vulnerability, formula);
    }

    public static DescriptionPanelBuildingBlock getHealingBoostBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.HealingBoost);
    }

    public static DescriptionPanelBuildingBlock getHealingBoostBlock(string text, string formula)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.HealingBoost, formula);
    }

    public static DescriptionPanelBuildingBlock getRangeBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Range, text, IconType.Range);
    }

    public static DescriptionPanelBuildingBlock getCooldownBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Cooldown);
    }

    public static DescriptionPanelBuildingBlock getSlotsBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Slots);
    }

    public static DescriptionPanelBuildingBlock getDurationBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Duration);
    }

    //Trait Blocks

    public static DescriptionPanelBuildingBlock getTraitTypeBlock(string text, string hoverKey)
    {
        return new DescriptionPanelTypeBuildingBlock(text, hoverKey);
    }

    //Item Blocks
    public static DescriptionPanelBuildingBlock getArmorBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.ArmorScore);
    }

    public static DescriptionPanelBuildingBlock getArmorBlock(string text, string formula)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.ArmorScore, formula);
    }

    public static DescriptionPanelBuildingBlock getArmorShredBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.ArmorShred);
    }

    public static DescriptionPanelBuildingBlock getArmorShredBlock(string text, string formula)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.ArmorShred, formula);
    }

    public static DescriptionPanelBuildingBlock getAmountBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Amount);
    }

    public static DescriptionPanelBuildingBlock getWorthBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Worth);
    }

    public static DescriptionPanelBuildingBlock getPartyGoldBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.TotalPartyGold);
    }

    public static DescriptionPanelBuildingBlock getDescriptionBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.DescriptionText, text);
    }

    //Stats Blocks

    public static DescriptionPanelBuildingBlock getHealthBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Health);
    }

    public static DescriptionPanelBuildingBlock getHealthBlock(int currentHealth)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, currentHealth.ToString(), IconType.Health);
    }

    public static DescriptionPanelBuildingBlock getHealthBlock(string currentHealth, string totalHealth)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text,  currentHealth + "/" + totalHealth, IconType.Health);
    }

    public static DescriptionPanelBuildingBlock getHealthBlock(int currentHealth, int totalHealth)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, currentHealth + "/" + totalHealth, IconType.Health);
    }

    public static DescriptionPanelBuildingBlock getLevelBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.Level);
    }

    public static DescriptionPanelBuildingBlock getExperienceBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Text, text, IconType.XP);
    }

    public static DescriptionPanelBuildingBlock getCharBlock(string text, string symbolChar)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.PrimaryStat, text, symbolChar: symbolChar[0]);
    }

    public static DescriptionPanelBuildingBlock getBlockWithFormula(DescriptionPanelBuildingBlock block, string formula)
    {
        block.formula = formula;

        return block;
    }


    #region Strength Stats

    public static DescriptionPanelBuildingBlock getStrengthBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.PrimaryStat, text, icon: IconType.Strength);
    }

    public static DescriptionPanelBuildingBlock getBonusHealthBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.BonusHealth, symbolChar: Strength.symbolChar[0]);
    }

    public static DescriptionPanelBuildingBlock getCriticalHitDamageBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.CritDamageMultiplier, symbolChar: Strength.symbolChar[0]);
    }

    public static DescriptionPanelBuildingBlock getWoundResistBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.WoundResist, symbolChar: Strength.symbolChar[0]);
    }

    #endregion

    #region Dexterity Stats

    public static DescriptionPanelBuildingBlock getDexterityBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.PrimaryStat, text, icon: IconType.Dexterity);
    }

    public static DescriptionPanelBuildingBlock getExtraArmorBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.ArmorScore, symbolChar: Dexterity.symbolChar[0], hoverKey: HoverMessageList.bonusArmorKey);
    }

    public static DescriptionPanelBuildingBlock getSurpriseRoundDamageMultiplierBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.SurpriseRoundDamage, symbolChar: Dexterity.symbolChar[0]);
    }

    public static DescriptionPanelBuildingBlock getArmorPenetrationBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.ArmorPenetration, symbolChar: Dexterity.symbolChar[0]);
    }

    #endregion

    #region Wisdom Stats

    public static DescriptionPanelBuildingBlock getWisdomBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.PrimaryStat, text, icon: IconType.Wisdom);
    }

    public static DescriptionPanelBuildingBlock getMentalResistBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.MentalResist, symbolChar: Wisdom.symbolChar[0]);
    }

    public static DescriptionPanelBuildingBlock getPassiveSlotsBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.PassiveSlots, symbolChar: Wisdom.symbolChar[0]);
    }

    public static DescriptionPanelBuildingBlock getBonusWeaponSlotsBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.WeaponSlots, symbolChar: Wisdom.symbolChar[0]);
    }
    #endregion

    #region Charisma Stats

    public static DescriptionPanelBuildingBlock getCharismaBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.PrimaryStat, text, icon: IconType.Charisma);
    }

    public static DescriptionPanelBuildingBlock getSynergyBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.Synergy, symbolChar: Charisma.symbolChar[0]);
    }

    public static DescriptionPanelBuildingBlock getBonusExuberancesBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.StartingExuberances, symbolChar: Charisma.symbolChar[0]);
    }

    public static DescriptionPanelBuildingBlock getZOIBlock(string text, IconType zoiIcon)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, zoiIcon, symbolChar: Charisma.symbolChar[0]);
    }

    #endregion

    #region Party Stats

    public static DescriptionPanelBuildingBlock getRegenBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.Regeneration);
    }

    public static DescriptionPanelBuildingBlock getPartyActionsBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.PartyActions);
    }

    public static DescriptionPanelBuildingBlock getPartySlotsBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.PartySlots);
    }

    public static DescriptionPanelBuildingBlock getSurpriseRoundAmountBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.SurpriseRoundDuration);
    }

    public static DescriptionPanelBuildingBlock getRetreatChanceBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.RetreatChance, symbolChar: Dexterity.symbolChar[0]);
    }

    public static DescriptionPanelBuildingBlock getDiscountBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.Discount);
    }

    public static DescriptionPanelBuildingBlock getVolleyBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.Volley);
    }

    public static DescriptionPanelBuildingBlock getGoldMultiplierBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.SecondaryStat, text, IconType.GoldMultiplier);
    }

    #endregion

    #region Skills

    public static DescriptionPanelBuildingBlock getIntimidateBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Skills, text, IconType.Intimidate);
    }

    public static DescriptionPanelBuildingBlock getCunningBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Skills, text, IconType.Cunning);
    }

    public static DescriptionPanelBuildingBlock getObservationBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Skills, text, IconType.Observation);
    }

    public static DescriptionPanelBuildingBlock getLeadershipBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Skills, text, IconType.Leadership);
    }

    #endregion

    #region Exuberances

    public static DescriptionPanelBuildingBlock getRedKnifeBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Exuberances, text, IconType.RedKnife);
    }

    public static DescriptionPanelBuildingBlock getBlueShieldBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Exuberances, text, IconType.BlueShield);
    }

    public static DescriptionPanelBuildingBlock getYellowThornBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Exuberances, text, IconType.YellowThorn);
    }
    
    public static DescriptionPanelBuildingBlock getGreenLeafBlock(string text)
    {
        return new DescriptionPanelBuildingBlock(DescriptionPanelBuildingBlockType.Exuberances, text, IconType.GreenLeaf);
    }

    #endregion


    #endregion

}

//an "Action Type: X" or "Trait Type: X" row: every one shows the Type icon, and its prefixed key picks the hover text
public class DescriptionPanelTypeBuildingBlock : DescriptionPanelBuildingBlock
{

    public DescriptionPanelTypeBuildingBlock(string text, string hoverKey) :
    base(DescriptionPanelBuildingBlockType.Text, text: text, icon: IconType.Type, hoverKey: hoverKey)
    {

    }
}


public class DescriptionPanelBuilder : MonoBehaviour
{
    private const int descriptionTextTopPaddingAmount = 15;
    private const int maxRowCount = 3;

    public readonly static UnityEvent OnFormulaSwap = new UnityEvent();

    public IDescribableInBlocks blockOrigin;
    public RectTransform[] rectTransforms;
    public Transform rowParent;
    public Transform iconParent;

    public ContentSizeFitter fitter;

    public DescriptionPanelBlockFormatter formatter;
    public IBuilderFilter filter;

    public GridLayoutGroup statGridLayout;

    private List<DescriptionPanelRow> rows = new List<DescriptionPanelRow>();

    //what each entry of rows was built from, discarded (null) rows included, so a refill can tell whether the rows still fit
    private List<RowSignature> rowSignatures = new List<RowSignature>();

    private struct RowSignature
    {
        public DescriptionPanelBuildingBlockType type;
        public Transform parent;
        public IconType textIcon;
        public string textHoverKey;
        public bool hasRow;
    }

    public DescriptionPanelBuilder nextBuilder;

    //set on builders that are kept alive and refilled, like the combat hover panel's. They update their existing rows in place
    //instead of rebuilding them, and skip the global canvas flush. Off everywhere else, so other panels rebuild as before
    public bool reuseRows = false;

    public bool inspectNodesAllowed = true;

    // public ScrollableUIElement scrollableUIElement;

    public void buildDescriptionPanel(IDescribableInBlocks blockOrigin)
    {
        buildDescriptionPanel(blockOrigin, null);
    }

    public void buildDescriptionPanel(IDescribableInBlocks blockOrigin, BlockFormat format)
    {
        buildDescriptionPanel(blockOrigin, format, blockOrigin.getDescriptionBuildingBlocks());
    }

    //takes the blocks so a chain of builders shares one list, rather than each asking the origin to work out every stat again
    public virtual void buildDescriptionPanel(IDescribableInBlocks blockOrigin, BlockFormat format, List<DescriptionPanelBuildingBlock> buildingBlocks)
    {
        ScreenManager.reportWorkWhileHidden(this, "built its rows");

        this.blockOrigin = blockOrigin;

        if (format != null && formatter != null)
        {
            formatter.setFormat(format);
        } else if(formatter != null && formatter.formatOverride != BlockFormatType.None)
        {
            formatter.setFormat(BlockFormat.getBlockFormat(formatter.formatOverride));
        } else if(CombatStateManager.inCombat && format == null && formatter != null)
        {
            formatter.setFormat(BlockFormat.getBlockFormat(BlockFormatType.CombatHover));
        }

        addToAdditionalBuilders(blockOrigin, format, buildingBlocks);

        List<DescriptionPanelBuildingBlock> blocksToShow = getBlocksPassingFilter(buildingBlocks);

        bool refillingRows = reuseRows && rowsMatch(blocksToShow);

        ScreenOpenProbe.countDescriptionBuild(refillingRows ? 0 : blocksToShow.Count);

        if (refillingRows)
        {
            for (int index = 0; index < blocksToShow.Count; index++)
            {
                if (rows[index] != null)
                {
                    applyBlockToRow(rows[index], blocksToShow[index], false);
                }
            }
        }
        else
        {
            destroyRows();

            foreach (DescriptionPanelBuildingBlock block in blocksToShow)
            {
                DescriptionPanelRow row = buildRow(block);

                rows.Add(row);
                rowSignatures.Add(getRowSignature(block, row != null));
            }
        }

        if(statGridLayout != null && rowParent.childCount >= maxRowCount)
        {
            statGridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            statGridLayout.constraintCount = maxRowCount;
        }

        if(blockOrigin.requiresInspectNode() && inspectNodesAllowed)
        {
            activateInspectNode();
            setFitterToPreferredSize();

        } else if(CombatStateManager.inCombat)
        {
            setFitterToPreferredSize();
        }

        if(!inspectNodesAllowed)
        {
            deactivateInspectNode();
        }

        rebuildLayouts();

        //the toggle settles a freshly built layout. Rows refilled in place keep the layout they already have
        if (!refillingRows)
        {
            StartCoroutine(waitAndUpdateGameObjectPosition());
        }
    }

    protected List<DescriptionPanelBuildingBlock> getBlocksPassingFilter(List<DescriptionPanelBuildingBlock> buildingBlocks)
    {
        if (filter == null)
        {
            return buildingBlocks;
        }

        List<DescriptionPanelBuildingBlock> blocksPassingFilter = new List<DescriptionPanelBuildingBlock>();

        foreach (DescriptionPanelBuildingBlock block in buildingBlocks)
        {
            if (filter.blockPassesFilter(block))
            {
                blocksPassingFilter.Add(block);
            }
        }

        return blocksPassingFilter;
    }

    //true when the current rows were built from blocks laid out the same way, so they can be refilled instead of rebuilt
    protected bool rowsMatch(List<DescriptionPanelBuildingBlock> blocksToShow)
    {
        if (rows.Count == 0 || rows.Count != blocksToShow.Count || rowSignatures.Count != blocksToShow.Count)
        {
            return false;
        }

        for (int index = 0; index < blocksToShow.Count; index++)
        {
            RowSignature builtFrom = rowSignatures[index];
            RowSignature wanted = getRowSignature(blocksToShow[index], builtFrom.hasRow);

            //a row destroyed from outside since it was built can't be refilled
            bool rowStillExists = rows[index] != null;

            if (builtFrom.type != wanted.type ||
                builtFrom.parent != wanted.parent ||
                builtFrom.textIcon != wanted.textIcon ||
                builtFrom.textHoverKey != wanted.textHoverKey ||
                builtFrom.hasRow != rowStillExists)
            {
                return false;
            }
        }

        return true;
    }

    //Text blocks share a type, so their icon is what tells them apart, and it decides whether a full parent keeps them.
    //The hover key counts too: every type row shares the Type icon and differs only in its key
    private RowSignature getRowSignature(DescriptionPanelBuildingBlock block, bool hasRow)
    {
        bool isText = block.type == DescriptionPanelBuildingBlockType.Text;

        return new RowSignature()
        {
            type = block.type,
            parent = getParent(block),
            textIcon = isText ? block.icon : IconType.NoIcon,
            textHoverKey = isText ? block.hoverKey : null,
            hasRow = hasRow
        };
    }

    private void setFitterToPreferredSize()
    {
        if(fitter != null)
        {
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        if(fitter != null && CombatStateManager.inCombat)
        {
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
    }

    private IEnumerator waitAndUpdateGameObjectPosition()
    {
        if (rowParent == null)
        {
            yield break;
        }

        yield return new WaitForEndOfFrame();
        GameObjectUtil.updateGameObjectPosition(rowParent.gameObject);
    }

    public virtual DescriptionPanelRow buildRow(DescriptionPanelBuildingBlock block)
    {
        Transform blockParent = getParent(block);

        if (blockParent == null)
        {
            return null;
        }

        //checked before instantiating, rather than building a row only to destroy it
        if (shouldSkipBlock(block, blockParent))
        {
            blockParent.gameObject.SetActive(true);
            return null;
        }

        DescriptionPanelRow row = Instantiate(getDescriptionPanelRowGameObject(block.type), blockParent).GetComponent<DescriptionPanelRow>();

        blockParent.gameObject.SetActive(true);

        // switch(block.type)
        // {
        //     case DescriptionPanelBuildingBlockType.Icon:
        //         iconParent.gameObject.SetActive(true);
        //         break;
        // }

        applyBlockToRow(row, block, true);

        return row;
    }

    //a block the builder has no room for, given where it would go
    protected virtual bool shouldSkipBlock(DescriptionPanelBuildingBlock block, Transform blockParent)
    {
        return false;
    }

    //fills a row with a block's content. Shared by fresh rows and rows refilled in place, so both always show the same thing
    protected virtual void applyBlockToRow(DescriptionPanelRow row, DescriptionPanelBuildingBlock block, bool newRow)
    {
        if (block.showsIcon())
        {
            row.setIcon(block.getIcon());

            row.setIconHoverText(block.hoverKey, HoverMessageList.getMessage(block.hoverKey));
        }
        else if (block.symbolCharacter != null)
        {
            row.setIcon(block.symbolCharacter);

            row.setIconHoverText(HoverMessageList.getMessage(block.symbolCharacter));
        }

        if (hasFormatToFollow() && formatter.format.hasSizeParams())
        {
            row.setIconSize(formatter.format.iconSizeParams.x, formatter.format.iconSizeParams.y);
        }

        if (block.text != null)
        {
            if (hasFormatToFollow() && formatter.format.hasFontSizeParams() && block.type != DescriptionPanelBuildingBlockType.Name)
            {
                row.setText(block.text, formatter.format.fontSize);
            }
            else
            {
                row.setText(block.text);
            }
        }

        if (hasFormatToFollow() && formatter.format.hasSpacingSizeParams())
        {
            row.setLayoutGroupSpacing(formatter.format.spaceBetweenIconAndText);
        }

        if (block.formula != null)
        {
            row.setStatTotalAndFormula(block.text, block.formula);
        }
        else if (row.hasFormula)
        {
            row.clearFormula();
        }

        if (block.type == DescriptionPanelBuildingBlockType.DescriptionText)
        {
            row.GetComponent<HorizontalOrVerticalLayoutGroup>().padding.top = descriptionTextTopPaddingAmount;
        } else if(newRow && block.type == DescriptionPanelBuildingBlockType.Name)
        {
            //a refilled row is already where it was put
            row.transform.SetAsFirstSibling();

        }

        if (hasFormatToFollow())
        {
            formatter.applyFormat(row);
        }

        if (newRow && PlayerStateManager.inOOCTutorialSequence())
        {
            TutorialSequenceStepTargetUIObject tutorialObject = row.gameObject.AddComponent<TutorialSequenceStepTargetUIObject>();

            tutorialObject.tutorialHash = TutorialSequenceList.getDescriptionPanelRowTutorialHash(block);

            TutorialSequenceStepTargetObject.addToHashDictionary(tutorialObject);
        }

        row.setBlockType(block.type);
    }

    public void destroyRows()
    {
        foreach (DescriptionPanelRow row in rows)
        {
            if (row == null)
            {
                continue;
            }

            Destroy(row.gameObject);
        }

        rows = new List<DescriptionPanelRow>();
        rowSignatures = new List<RowSignature>();
    }

    private bool hasFormatToFollow()
    {
        return formatter != null && formatter.format != null;
    }

    public virtual Transform getParent(DescriptionPanelBuildingBlock block)
    {
        switch (block.type)
        {
            case DescriptionPanelBuildingBlockType.Icon:
                return iconParent;
            default:
                return rowParent;
        }
    }

    private void addToAdditionalBuilders(IDescribableInBlocks blockOrigin, BlockFormat format, List<DescriptionPanelBuildingBlock> buildingBlocks)
    {
        if (nextBuilder == null)
        {
            return;
        }

        nextBuilder.reuseRows = reuseRows;
        nextBuilder.buildDescriptionPanel(blockOrigin, format, buildingBlocks);
    }

    public virtual void activateInspectNode()
    {
        //empty on purpose
    }

    public virtual void deactivateInspectNode()
    {
        //empty on purpose
    }

    public virtual GameObject getDescriptionPanelRowGameObject(DescriptionPanelBuildingBlockType type)
    {
        switch (type)
        {
            case DescriptionPanelBuildingBlockType.Name:
                return Resources.Load<GameObject>(PrefabNames.descriptionPanelBuildingBlockName);
            case DescriptionPanelBuildingBlockType.Icon:
                return Resources.Load<GameObject>(PrefabNames.descriptionPanelBuildingBlockIcon);
            case DescriptionPanelBuildingBlockType.PrimaryStat:
                return Resources.Load<GameObject>(PrefabNames.descriptionPanelBuildingBlockPrimaryStat);
            case DescriptionPanelBuildingBlockType.SecondaryStat:
            case DescriptionPanelBuildingBlockType.DescriptionText:
            case DescriptionPanelBuildingBlockType.Text:
                return Resources.Load<GameObject>(PrefabNames.descriptionPanelBuildingBlockText);
            case DescriptionPanelBuildingBlockType.Range:
                return Resources.Load<GameObject>(PrefabNames.descriptionPanelBuildingBlockRange);
            case DescriptionPanelBuildingBlockType.DamageText:
                return Resources.Load<GameObject>(PrefabNames.descriptionPanelBuildingBlockDamageText);
            case DescriptionPanelBuildingBlockType.BonusDamageText:
                return Resources.Load<GameObject>(PrefabNames.descriptionPanelBuildingBlockBonusDamageText);
            case DescriptionPanelBuildingBlockType.Item:
                return Resources.Load<GameObject>(PrefabNames.descriptionPanelBuildingBlockItem);
            default:
                return Resources.Load<GameObject>(PrefabNames.descriptionPanelBuildingBlockName);
        }
    }

    public static GameObject getDescriptionPanelBuilder(Transform parent)
    {
        return getDescriptionPanelBuilder(DescriptionPanelBuilderType.Standard, parent);
    }

    public static GameObject getDescriptionPanelBuilder(DescriptionPanelBuilderType builderType, Transform parent)
    {
        switch (builderType)
        {
            case DescriptionPanelBuilderType.CombatStats:
                return Instantiate(Resources.Load<GameObject>(PrefabNames.combatStatsHoverDescriptionPanelBuilder), parent);
            case DescriptionPanelBuilderType.Stats:
                return Instantiate(Resources.Load<GameObject>(PrefabNames.statsDescriptionPanelBuilder), parent);
            case DescriptionPanelBuilderType.UpgradeStatsDifference:
                return Instantiate(Resources.Load<GameObject>(PrefabNames.statsUpgradeDescriptionPanelBuilder), parent);
            case DescriptionPanelBuilderType.PlayerSideStats:
                return Instantiate(Resources.Load<GameObject>(PrefabNames.playerSideStatsDescriptionPanelBuilder), parent);
            case DescriptionPanelBuilderType.CombatActionsAndTraits:
                return Instantiate(Resources.Load<GameObject>(PrefabNames.combatActionHoverDescriptionPanelBuilder), parent);
            default:
                return Instantiate(Resources.Load<GameObject>(PrefabNames.descriptionPanelBuilder), parent);
        }
    }

    public void rebuildLayouts()
    {
        //a global flush rebuilds every canvas in the scene, so builders that are refilled often leave it to the normal pre-render pass
        if (!reuseRows)
        {
            ScreenOpenProbe.countForcedCanvasRebuild();

            Canvas.ForceUpdateCanvases();
        }

        foreach (RectTransform rectTranform in rectTransforms)
        {
            if(rectTranform == null)
            {
                continue;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTranform);
        }
    }

}

