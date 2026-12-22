using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSideStatsDescriptionPanelBuilder : DescriptionPanelBuilder
{

    public Transform levelParent;
    public Transform healthParent;
    public Transform goldParent;
    public Transform resistanceParent;

    private void Awake()
    {
        filter = new BuilderFilterWhiteList(new List<DescriptionPanelBuildingBlockType>() { DescriptionPanelBuildingBlockType.Text });

        formatter.setFormat(BlockFormat.getBlockFormat(BlockFormatType.PartyMemberStats));
    }

    public override Transform getParent(DescriptionPanelBuildingBlock block)
    {
        // if(!CombatStateManager.inCombat)
        // {
        //     switch(block.icon)
        //     {
        //         case IconType.Vulnerability:
        //             return null;
        //     }
        // }

        switch (block.type)
        {
            case DescriptionPanelBuildingBlockType.Text:

                switch (block.icon)
                {
                    case IconType.Level:
                    case IconType.XP:
                        return levelParent;
                    case IconType.Health:
                    case IconType.ArmorScore:
                    case IconType.Invulnerability:
                        return healthParent;
                    case IconType.Worth:
                        return goldParent;
                    case IconType.Vulnerability:
                        return null;
                }

                break;
            case DescriptionPanelBuildingBlockType.BonusDamageText:
                return healthParent;
            case DescriptionPanelBuildingBlockType.SecondaryStat:
                switch (block.icon)
                {
                    case IconType.MentalResist:
                    case IconType.WoundResist:
                        return resistanceParent;
                }
                break;
        }

        return null;
    }


}
