using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GenericCombatActions
{


    #region Purges
    public const string purgeTraitName = "Purge Trait";
    public readonly static Ability purgeChargeTrait =
    new Ability(CombatActionSettings.build(purgeTraitName,
                                                    DescriptionParams.build(name: purgeTraitName),
                                                    targetParams: TargetParams.build(new UseFirstCombatActionSelectorLogicModule())),
                targetingLogics: new List<TargetingLogic>() { TargetingLogicList.removeAllChargeTraits });
    #endregion

    #region Place
    public const string placeName = "Place";
    public readonly static Ability place =
    new Ability(CombatActionSettings.build(DescriptionParams.build(name: placeName),
                                                                            
                                            targetParams: TargetParams.build(new EmptySpaceSelectorLogicModule())),

                                            queuingUnits: new Catalog<IQueuingUnit>(new List<IQueuingUnit>() {
                                                                                                                new Reposition(),
                                                                                                                new GeneratePlaceholder()
                                                                                                            }));
    #endregion

}
