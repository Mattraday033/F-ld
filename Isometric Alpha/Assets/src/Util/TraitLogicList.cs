public delegate Trait TraitLogic(CombatAction action);

public static class TraitLogicList
{
    public readonly static TraitLogic useActorStance = (action) =>
    {
        return action.actorStats != null && CombatStateManager.inCombat ?
                action.actorStats.traitContainer.findFirstTraitOfType(TraitType.Stance) : 
                TraitList.placeholderTrait;  
    };

}