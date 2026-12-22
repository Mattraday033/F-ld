using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddStatPoint : IDecision
{
    private AllyStats targetStats;

    public string getMessage()
    {
        return "Are you sure you want to raise "+targetStats.displayName+"'s " + PrimaryStatIncreaseButton.currentButton.getStatName() + " by 1? This is permanent and costs 1000 Experience Points.";
    }

	public AddStatPoint(Stats targetStats)
	{
		this.targetStats = targetStats as AllyStats;
	}

    public void execute()
    {
        switch (PrimaryStatIncreaseButton.currentButton.getPrimaryPrimaryStat())
        {
                case PrimaryStat.Strength:
                    targetStats.incrementStrength();
                    break;
                case PrimaryStat.Dexterity:
                    targetStats.incrementDexterity();
                    break;
                case PrimaryStat.Wisdom:
                    targetStats.incrementWisdom();
                    break;
                case PrimaryStat.Charisma:
                    targetStats.incrementCharisma();
                    break;
        }

        targetStats.removeXPFromLevelUpOnce();
        targetStats.incrementLevel();
        targetStats.fullHeal();

        Stats.OnStatsChange.Invoke();
        AllyStats.OnPartyMemberUpgraded.Invoke();

        if (!TutorialFlags.getFlag(TutorialSequenceList.addingAbilitiesTutorialSeenFlag))
        {
            TutorialSequence.startTutorialSequence(TutorialSequenceList.addingAbilitiesTutorialSequenceKey);
        } 
        else if(!TutorialFlags.getFlag(TutorialSequenceList.companionSpecificAbilitiesTutorialSeenFlag) && 
                    !targetStats.uniqueName.Contains(PartyManager.playerMarker) && targetStats.level >= Constants.sizeThree)
        {
            if(AbilityGridSideTab.getDescribableListType() == DescribableList.CharacterSpecificAbilities)
            {
                TutorialFlags.setFlag(TutorialSequenceList.companionSpecificAbilitiesTutorialSeenFlag, true);
            } else
            {
                TutorialSequence.startTutorialSequence(TutorialSequenceList.companionSpecificAbilitiesTutorialSequenceKey);
            }
        }
    }

    public void backOut()
    {

    }


}
