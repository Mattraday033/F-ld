using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EnemyStatsList
{
    private static Dictionary<string, EnemyStats> enemyStatsDict;

    public static EnemyStats getEnemyStats(string key)
    {
        if(enemyStatsDict == null)
        {
            initialize();
        }

        if (!enemyStatsDict.ContainsKey(key))
        {
            Debug.LogError("No Enemy at key: (" + key + ")");
            return null;
        }

        return enemyStatsDict[key];
    }

    [RuntimeInitializeOnLoadMethod]
    public static void initialize()
    {
        if(enemyStatsDict != null)
        {
            return;
        }

        enemyStatsDict = new Dictionary<string, EnemyStats>();
        AlliedSummonStatsList.allyStatsDict = new Dictionary<string, AlliedSummonStats>();

        #region Named NPCs

        #region Lovashi Guards
        enemyStatsDict.Add(NPCNameList.guardVazul, new EnemyStats(NPCNameList.guardVazul,
                                                                                    Constants.twentyFiveArmor,
                                                                                            50,
                                                                                            CombatActionList.getCombatAction(),
                                            /*new ChargeUpAbility(TraitList.charged, CombatActionList.getCombatAction(key: CombatActionList.skewerKey) as Ability) */
                                                                new Trait[] { TraitList.master,
                                                                          TraitList.territorial,
                                                                          TraitList.frontLine
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.guardAndras, new EnemyStats(NPCNameList.guardAndras,
                                                                                    Constants.fifteenArmor,
                                                                                            40,
                                    CombatActionList.getCombatAction(key: CombatActionList.slashKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                          TraitList.chaotic
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.guardReka, new EnemyStats(NPCNameList.guardReka,
                                                                        Constants.twentyFiveArmor,
                                                                                    95,
                        CombatActionList.getCombatAction(key: CombatActionList.guardAxeKey) as Ability,
                                                            new Trait[] { TraitList.master,
                                                                        TraitList.chaotic,
                                                                        TraitList.frontLine
                                                                        },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.femaleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.guardVirag, new EnemyStats(NPCNameList.guardVirag,
                                                                            Constants.fifteenArmor,
                                                                                    75,
                    CombatActionList.getCombatAction(key: CombatActionList.guardJavelinKey) as Ability,
                                                        new Trait[] { TraitList.master,
                                                                    TraitList.chaotic,
                                                                    TraitList.backLine
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.femaleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.overseerGaspar, new EnemyStats(NPCNameList.overseerGaspar,
                                                                                    Constants.twentyArmor,
                                                                                            130,
                            CombatActionList.getCombatAction(key: CombatActionList.guardLashKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                          TraitList.predatory
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.whipAudioDictionary));

        enemyStatsDict.Add(NPCNameList.guardPazman, new EnemyStats(NPCNameList.guardPazman,
                                                                                Constants.fifteenArmor,
                                                                                        95,
                        CombatActionList.getCombatAction(key: CombatActionList.guardSpearKey) as Ability,
                                                            new Trait[] { TraitList.master,
                                                                        TraitList.territorial
                                                                        },
                                                                        animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));


        enemyStatsDict.Add(NPCNameList.director, new EnemyStats(NPCNameList.director,
                                                                                    Constants.fortyArmor,
                                                                                            25,
                            CombatActionList.getCombatAction(key: CombatActionList.guardSpearKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                            TraitList.territorial,
                                                                            TraitList.backLine
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.kende, new EnemyStats(NPCNameList.kende,
                                                                    Constants.thirtyArmor,
                                                                                    160,
                            CombatActionList.getCombatAction(key: CombatActionList.guardWarriorSummonKey) as Ability,
                                                                new Trait[] { 
                                                                                TraitList.master,
                                                                                TraitList.emptyGenerated2,
                                                                                TraitList.backLine
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.guardMuzsa, new EnemyStats(NPCNameList.guardMuzsa,
                                                                Constants.twentyFiveArmor,
                                                                                        65,
null /* uses a deprecated combat action, see Assets/src/DepricatedCombatActions: new BuffChargeUpAbility(TraitList.coordinated, CombatActionList.getCombatAction(key: CombatActionList.bladeBlitzKey) as Ability) */,
                                                                    new Trait[] { TraitList.master,
                                                                            TraitList.territorial,
                                                                                TraitList.frontLine
                                                                                },
                                                                                animationAudioClipDictionary: AnimationSFXDictionaryList.femaleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.chiefTabor, new EnemyStats(NPCNameList.chiefTabor,
                                                                    Constants.thirtyArmor,
                                                                                            220,
                                            CombatActionList.getCombatAction(key: CombatActionList.takeHostageKey),
                                                                new Trait[] { 
                                                                                TraitList.master,
                                                                                TraitList.nonMasterChaotic,
                                                                                TraitList.indomitable, 
                                                                                TraitList.backLine
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.whipAudioDictionary));

        enemyStatsDict.Add(NPCNameList.captainAdela, new LargeEnemyStats(NPCNameList.captainAdela,
                                                                    Constants.sixtyArmor,
                                                                                            275,
                                                                new Trait[] { 
                                                                                TraitList.master,
                                                                                TraitList.clockwiseFourCornersEnemySide,
                                                                                TraitList.indomitable
                                                                            },
                                                                            CombatActionList.getCombatAction(key: CombatActionList.shoreUpKey),
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.femaleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.barricade, new MultiAnimationEnemyStats(NPCNameList.barricade,
                                                                                Constants.twentyFiveArmor,
                                                                                        125,
                                                            new Trait[] { 
                                                                            TraitList.minion,
                                                                            TraitList.large,
                                                                            TraitList.blocker,
                                                                            TraitList.frontLine
                                                                        }));

        #endregion

        #region Brandless Slaves
        enemyStatsDict.Add(NPCNameList.imre, new EnemyStats(NPCNameList.imre,
                                                                            Constants.fiveArmor,
                                                                                    50,
                    CombatActionList.getCombatAction() as Ability,
                                                        new Trait[] { TraitList.master,
                                                                      TraitList.chaotic
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));
        #endregion

        #region Branded Slaves
        enemyStatsDict.Add(NPCNameList.clay, new EnemyStats(NPCNameList.clay,
                                                                            Constants.tenArmor,
                                                                                    250,
                    CombatActionList.getCombatAction(key: CombatActionList.gutKey) as Ability,
                                                        new Trait[] { 
                                                                      TraitList.master,
                                                                      TraitList.territorial
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.dezso, new EnemyStats(NPCNameList.dezso+1,
                                                                            Constants.twentyFiveArmor,
                                                                                    95,
null /* uses a deprecated combat action, see Assets/src/DepricatedCombatActions: new ChargeUpAbility(TraitList.charged, CombatActionList.getCombatAction(key: CombatActionList.guardAxeKey) as Ability) */,
                                                        new Trait[] { 
                                                                      TraitList.master,
                                                                      TraitList.territorial,
                                                                      TraitList.backLine
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.nandor, new EnemyStats(NPCNameList.nandor,
                                                                            Constants.twentyArmor,
                                                                                    120,
                    CombatActionList.getCombatAction(key: CombatActionList.doubleStrikeName) as Ability,
                                                        new Trait[] { 
                                                                      TraitList.master,
                                                                      TraitList.chaotic
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.carter, new EnemyStats(NPCNameList.carter,
                                                                            Constants.tenArmor,
                                                                                    100,
                    CombatActionList.getCombatAction(key: CombatActionList.flenseName) as Ability,
                                                        new Trait[] { 
                                                                      TraitList.master,
                                                                      TraitList.chaotic
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(NPCNameList.thatch, new EnemyStats(NPCNameList.thatch,
                                                                            Constants.fortyArmor,
                                                                                    165,
                    CombatActionList.getCombatAction(key: CombatActionList.makeItBleedName) as Ability,
                                                        new Trait[] { 
                                                                      TraitList.master,
                                                                      TraitList.chaotic
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        #endregion
        #endregion

        #region Vada

        enemyStatsDict.Add(NPCNameList.takacs, new EnemyStats(NPCNameList.takacs,
                                                                            Constants.zeroArmor,
                                                                                                5,
                                            CombatActionList.getCombatAction(key: CombatActionList.guardAxeKey),
                                                        new Trait[] { 
                                                                      TraitList.master,
                                                                      TraitList.chaotic,
                                                                      TraitList.frontLine
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.femaleHumanAudioDictionary));

        #endregion

        #region Lovashi Puppets

        enemyStatsDict.Add(MonsterNameList.puppetedPrefix + MonsterNameList.axeman, new MinionStats(MonsterNameList.puppetedPrefix + MonsterNameList.axeman,
                                                                            Constants.fifteenArmor,
                                                                                                50,
                                            CombatActionList.getCombatAction(key: CombatActionList.guardAxeKey),
                                                        new Trait[] { 
                                                                      TraitList.minion,
                                                                      TraitList.chaotic,
                                                                      TraitList.frontLine
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.puppetedPrefix + MonsterNameList.spearman, new MinionStats(MonsterNameList.puppetedPrefix + MonsterNameList.spearman,
                                                                            Constants.tenArmor,
                                                                                                35,
                                            CombatActionList.getCombatAction(key: CombatActionList.guardSpearKey),
                                                        new Trait[] { 
                                                                      TraitList.minion,
                                                                      TraitList.chaotic,
                                                                      TraitList.frontLine
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.puppetedPrefix + MonsterNameList.disciplinarian, new MinionStats(MonsterNameList.puppetedPrefix + MonsterNameList.disciplinarian,
                                                                            Constants.fifteenArmor,
                                                                                                45,
                                            CombatActionList.getCombatAction(key: CombatActionList.guardLashKey),
                                                        new Trait[] { 
                                                                      TraitList.minion,
                                                                      TraitList.chaotic,
                                                                      TraitList.frontLine
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.puppetedPrefix + MonsterNameList.javelineer, new MinionStats(MonsterNameList.puppetedPrefix + MonsterNameList.javelineer,
                                                                            Constants.fiveArmor,
                                                                                                20,
                                            CombatActionList.getCombatAction(key: CombatActionList.guardJavelinKey),
                                                        new Trait[] { 
                                                                      TraitList.minion,
                                                                      TraitList.chaotic,
                                                                      TraitList.frontLine
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        #endregion

        #region Lovashi Guards

        enemyStatsDict.Add(MonsterNameList.axeman, new EnemyStats(MonsterNameList.axeman,
                                                                                    Constants.twentyFiveArmor,
                                                                                            55,
                            CombatActionList.getCombatAction(key: CombatActionList.guardAxeKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                          TraitList.predatory,
                                                                          TraitList.frontLine
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.disciplinarian, new EnemyStats(MonsterNameList.disciplinarian,
                                                                                    Constants.twentyArmor,
                                                                                            55,
                            CombatActionList.getCombatAction(key: CombatActionList.guardLashKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                          TraitList.predatory
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.whipAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.executioner, new EnemyStats(MonsterNameList.executioner,
                                                                                    Constants.twentyArmor,
                                                                                            70,
                            CombatActionList.getCombatAction(key: CombatActionList.executeKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                          TraitList.predatory
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.javelineer, new MinionStats(MonsterNameList.javelineer,
                                                                                    Constants.fiveArmor,
                                                                                            25,
                            CombatActionList.getCombatAction(key: CombatActionList.guardJavelinKey) as Ability,
                                                                new Trait[] { 
                                                                                TraitList.chaotic,
                                                                                TraitList.backLine
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.lancer, new EnemyStats(MonsterNameList.lancer,
                                                                                    Constants.twentyArmor,
                                                                                            60,
                            CombatActionList.getCombatAction(key: CombatActionList.skewerKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                            TraitList.territorial
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.lieutenant, new EnemyStats(MonsterNameList.lieutenant,
                                                                                    Constants.twentyArmor,
                                                                                            60,
                            CombatActionList.getCombatAction(key: CombatActionList.squadStrikeKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                          TraitList.territorial
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.linebreaker, new EnemyStats(MonsterNameList.linebreaker,
                                                                                    Constants.twentyArmor,
                                                                                            60,
                            CombatActionList.getCombatAction(key: CombatActionList.skullBashKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                          TraitList.chaotic
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));        
    
        enemyStatsDict.Add(MonsterNameList.overseer, new EnemyStats(MonsterNameList.overseer,
                                                                                    Constants.twentyArmor,
                                                                                            120,
                            CombatActionList.getCombatAction(key: CombatActionList.guardSlaveSummonKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                          TraitList.empty,
                                                                          TraitList.backLine
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.whipAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.signaleer, new EnemyStats(MonsterNameList.signaleer,
                                                                                    Constants.fifteenArmor,
                                                                                            45,
null /* uses a deprecated combat action, see Assets/src/DepricatedCombatActions: new ChargeUpAbility(TraitList.charged, CombatActionList.getCombatAction(key: CombatActionList.guardArrowBarrageKey) as Ability) */,
                                                                new Trait[] { 
                                                                                TraitList.master,
                                                                                TraitList.rapidInaccurateBombardment,
                                                                                TraitList.backLine
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.spearman, new EnemyStats(MonsterNameList.spearman,
                                                                                    Constants.fifteenArmor,
                                                                                            40,
                            CombatActionList.getCombatAction(key: CombatActionList.guardSpearKey) as Ability,
                                                                new Trait[] { TraitList.master,
                                                                            TraitList.territorial
                                                                            },
                                                                            animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        #endregion

        #region NonBranded Slaves

        enemyStatsDict.Add(MonsterNameList.noBrandLoyalist, new MinionStats(MonsterNameList.noBrandLoyalist,
                                                                            Constants.fiveArmor,
                                                                                    20,
                        CombatActionList.getCombatAction(key: CombatActionList.guardJavelinKey) as Ability,
                                                            new Trait[] { 
                                                                            TraitList.minion,
                                                                            TraitList.chaotic,
                                                                            TraitList.frontLine
                                                                        }, 
                                                                        gendered: true,
                                                                        animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.noBrandRioter, new MinionStats(MonsterNameList.noBrandRioter,
                                                                            Constants.fiveArmor,
                                                                                    20,
                    CombatActionList.getCombatAction(key: CombatActionList.guardJavelinKey) as Ability,
                                                        new Trait[] { 
                                                                        TraitList.minion,
                                                                        TraitList.chaotic
                                                                    },
                                                                    gendered: true,
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));
                                                                
        enemyStatsDict.Add(NPCNameList.beam, new EnemyStats(NPCNameList.beam,
                                                                            Constants.tenArmor,
                                                                                    70,
                    CombatActionList.getCombatAction(key: CombatActionList.feedKey) as Ability,
                                                        new Trait[] { 
                                                                        TraitList.minion,
                                                                        TraitList.healer
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));
        #endregion

        #region Branded Slaves

        enemyStatsDict.Add(MonsterNameList.angryBranded, new MinionStats(MonsterNameList.angryBranded,
                                                                            Constants.fiveArmor,
                                                                                    15,
                    CombatActionList.getCombatAction(key: CombatActionList.brandedVolleyKey) as Ability,
                                                        new Trait[] { 
                                                                        TraitList.minion,
                                                                        TraitList.chaotic,
                                                                        TraitList.blocker,
                                                                        TraitList.frontLine
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.brandedConscript, new MinionStats(MonsterNameList.brandedConscript,
                                                                            Constants.fiveArmor,
                                                                                    15,
                    CombatActionList.getCombatAction(key: CombatActionList.guardJavelinKey) as Ability,
                                                        new Trait[] { 
                                                                        TraitList.minion,
                                                                        TraitList.chaotic,
                                                                        TraitList.blocker,
                                                                        TraitList.frontLine
                                                                    },
                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.brandedRioter, new MinionStats(MonsterNameList.brandedRioter,
                                                                                            Constants.fiveArmor,
                                                                                                    15,
                                    CombatActionList.getCombatAction(key: CombatActionList.guardJavelinKey) as Ability,
                                                                        new Trait[] { 
                                                                                        TraitList.minion,
                                                                                        TraitList.chaotic
                                                                                    },
                                                                                    animationAudioClipDictionary: AnimationSFXDictionaryList.maleHumanAudioDictionary));
        #endregion

        #region Bats
        #region Giant Bat
        enemyStatsDict.Add(MonsterNameList.giantBat, new EnemyStats(MonsterNameList.giantBat,
                                                                                      Constants.fiveArmor,
                                                                                            25,
                                               CombatActionList.getCombatAction(key: CombatActionList.batClawName),
                                                                new Trait[] { TraitList.master,
                                                                             TraitList.chaotic
                                                                            },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.largeBatAudioDictionary));
        #endregion
        #region Bat Swarm
        enemyStatsDict.Add(MonsterNameList.batSwarm, new MinionStats(MonsterNameList.batSwarm,
                                                                                      Constants.zeroArmor,
                                                                                            5,
                                               CombatActionList.getCombatAction(key: CombatActionList.swarmRushKey),
                                                                traits: new Trait[] { 
                                                                                        TraitList.chaotic
                                                                                    },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.batSwarmAudioDictionary));
        #endregion

        #region Screecher
        enemyStatsDict.Add(MonsterNameList.screecher, new EnemyStats(MonsterNameList.screecher,
                                                                                      Constants.tenArmor,
                                                                                            38,
  null /* uses a deprecated combat action, see Assets/src/DepricatedCombatActions: new ChargeUpAbility(TraitList.charged, CombatActionList.getCombatAction(key: CombatActionList.screechKey) as Ability) */,
                                                                    new Trait[] { TraitList.master,
                                                                                  TraitList.chaotic
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.bipedalBatAudioDictionary));
        #endregion
        #region Armored Bat
        enemyStatsDict.Add(MonsterNameList.armoredBat, new EnemyStats(MonsterNameList.armoredBat,
                                                                                      Constants.fifteenArmor,
                                                                                            45,
  null /* uses a deprecated combat action, see Assets/src/DepricatedCombatActions: new ChargeUpAbility(TraitList.shielded, CombatActionList.getCombatAction(key: CombatActionList.flurryKey) as Ability) */,
                                                                    new Trait[] { TraitList.master,
                                                                                  TraitList.territorial
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.bipedalBatAudioDictionary));
                                                                                
        enemyStatsDict.Add(MonsterNameList.armoredBatShielded, new EnemyStats(MonsterNameList.armoredBat,
                                                                                      Constants.fifteenArmor,
                                                                                            45,
  null /* uses a deprecated combat action, see Assets/src/DepricatedCombatActions: new ChargeUpAbility(TraitList.shielded, CombatActionList.getCombatAction(key: CombatActionList.flurryKey) as Ability) */,
                                                                    new Trait[] { TraitList.master,
                                                                                  TraitList.territorial,
                                                                                  TraitList.shielded
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.bipedalBatAudioDictionary));
        #endregion
        #region Den Mother
        enemyStatsDict.Add(MonsterNameList.denMother, new EnemyStats(MonsterNameList.denMother,
                                                                                      Constants.tenArmor,
                                                                                            32,
                                            CombatActionList.getCombatAction(key: CombatActionList.spawnPupsKey),
                                                                    new Trait[] { TraitList.master,
                                                                                  TraitList.empty
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.largeBatAudioDictionary));
        #endregion
        #region Cave Matron
        enemyStatsDict.Add(MonsterNameList.caveMatron, new EnemyStats(MonsterNameList.caveMatron,
                                                                                      Constants.zeroArmor,
                                                                                            70,
    null /* uses a deprecated combat action, see Assets/src/DepricatedCombatActions: new LastManStandingAbility(TraitList.extraShielded, CombatActionList.getCombatAction(key: CombatActionList.rouseColonyKey) as Ability) */,
                                                                    new Trait[] { TraitList.master,
                                                                                  TraitList.emptyGenerated2
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.bipedalBatAudioDictionary));
        #endregion
        #endregion

        #region Worms

        #region Worm Nests
        enemyStatsDict.Add(MonsterNameList.hiveHeraldNest, new LargeEnemyStats(MonsterNameList.hiveHeraldNest,
                                                                              Constants.tenArmor,
                                                                                                190,
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.chaotic,
                                                                                    TraitList.wormBossExplodes
                                                                                },
                                               CombatActionList.getCombatAction(key: CombatActionList.trampleKey),
                    animationAudioClipDictionary : AnimationSFXDictionaryList.biteWormAudioDictionary));
        enemyStatsDict.Add(MonsterNameList.martyrWormNest, new LargeEnemyStats(MonsterNameList.martyrWormNest,
                                                                              Constants.tenArmor,
                                                                                                145,
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.territorial,
                                                                                    TraitList.wormBossRevive
                                                                                },
                                               CombatActionList.getCombatAction(key: CombatActionList.wallopKey),
                    animationAudioClipDictionary : AnimationSFXDictionaryList.biteWormAudioDictionary));
        enemyStatsDict.Add(MonsterNameList.toxicWormNest, new LargeEnemyStats(MonsterNameList.toxicWormNest,
                                                                              Constants.tenArmor,
                                                                                                225,
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.rapidInaccurateBombardment
                                                                                },
null /* uses a deprecated combat action, see Assets/src/DepricatedCombatActions: new ChargeUpAbility(TraitList.charged, CombatActionList.getCombatAction(key: CombatActionList.bossWormFumesKey) as Ability) */,
animationAudioClipDictionary : AnimationSFXDictionaryList.vomitWormAudioDictionary));
        enemyStatsDict.Add(MonsterNameList.wormNest, new LargeEnemyStats(MonsterNameList.wormNest,
                                                                              Constants.tenArmor,
                                                                                                190,
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.predatory,
                                                                                    TraitList.wormBossSplits
                                                                                },
                                               CombatActionList.getCombatAction(key: CombatActionList.slamKey),
                animationAudioClipDictionary : AnimationSFXDictionaryList.biteWormAudioDictionary));
        #endregion

        #region Armored Worm
        enemyStatsDict.Add(MonsterNameList.armoredWorm, new EnemyStats(MonsterNameList.armoredWorm,
                                                                              Constants.fiftyArmor,
                                                                                                65,
                                               CombatActionList.getCombatAction(key: CombatActionList.wallopKey),
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.territorial,
                                                                                    TraitList.frontLine
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.biteWormAudioDictionary));
        #endregion
        #region Broodling
        enemyStatsDict.Add(MonsterNameList.broodling, new MinionStats(MonsterNameList.broodling,
                                                                              Constants.zeroArmor,
                                                                                                5,
                                               CombatActionList.getCombatAction(key: CombatActionList.acidVomitKey),
                                                                    new Trait[] { 
                                                                                  TraitList.chaotic
                                                                            },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.vomitWormAudioDictionary));
        #endregion
        #region Dire Worm
        enemyStatsDict.Add(MonsterNameList.direWorm, new LargeEnemyStats(MonsterNameList.direWorm,
                                                                                Constants.twentyArmor,
                                                                                        275,
                                                            new Trait[] { 
                                                                            TraitList.master,
                                                                            TraitList.large,
                                                                            TraitList.territorial
                                                                        },
                    CombatActionList.getCombatAction(key: CombatActionList.trampleKey) as Ability));
        #endregion
        #region Dire Guardian Worm
        enemyStatsDict.Add(MonsterNameList.direGuardianWorm, new LargeEnemyStats(MonsterNameList.direGuardianWorm,
                                                                                Constants.ninetyArmor,
                                                                                        250,
                                                            new Trait[] { 
                                                                            TraitList.master,
                                                                            TraitList.large,
                                                                            TraitList.chaotic,
                                                                            TraitList.bossLinked
                                                                        },
                    CombatActionList.getCombatAction(key: CombatActionList.trampleKey) as Ability));
        #endregion
        #region Guardian Worm
        enemyStatsDict.Add(MonsterNameList.guardianWorm, new EnemyStats(MonsterNameList.guardianWorm,
                                                                              Constants.seventyFiveArmor,
                                                                                                120,
                                               CombatActionList.getCombatAction(key: CombatActionList.wallopKey),
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.predatory,
                                                                                    TraitList.frontLine,
                                                                                    TraitList.mobLinked
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.biteWormAudioDictionary));
        #endregion
        #region Hive Herald
        enemyStatsDict.Add(MonsterNameList.hiveHerald, new EnemyStats(MonsterNameList.hiveHerald,
                                                                              Constants.fifteenArmor,
                                                                                                45,
                                               CombatActionList.getCombatAction(key: CombatActionList.spawnBroodlingKey),
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.emptyGenerated2,
                                                                                    TraitList.frontLine,
                                                                                    TraitList.wormExplodes
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.summonWormAudioDictionary));
        #endregion
        #region Martyr Worm
        enemyStatsDict.Add(MonsterNameList.martyrWorm, new EnemyStats(MonsterNameList.martyrWorm,
                                                                              Constants.fifteenArmor,
                                                                                                25,
                                               CombatActionList.getCombatAction(key: CombatActionList.wallopKey),
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.chaotic,
                                                                                    TraitList.frontLine,
                                                                                    TraitList.wormRevive
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.biteWormAudioDictionary));
        #endregion
        #region Toxic Worm
        enemyStatsDict.Add(MonsterNameList.toxicWorm, new EnemyStats(MonsterNameList.toxicWorm,
                                                                              Constants.fifteenArmor,
                                                                                                75,
null /* uses a deprecated combat action, see Assets/src/DepricatedCombatActions: new ChargeUpAbility(TraitList.charged, CombatActionList.getCombatAction(key: CombatActionList.wormAcidBarrageKey) as Ability) */,
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.chaotic,
                                                                                    TraitList.frontLine
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.vomitWormAudioDictionary));
        #endregion
        #region Worm
        enemyStatsDict.Add(MonsterNameList.worm, new EnemyStats(MonsterNameList.worm,
                                                                              Constants.tenArmor,
                                                                                                45,
                                               CombatActionList.getCombatAction(key: CombatActionList.wallopKey),
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.territorial,
                                                                                    TraitList.frontLine,
                                                                                    TraitList.wormSplits
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.biteWormAudioDictionary));
        #endregion
        #endregion

        #region Horses
        enemyStatsDict.Add(MonsterNameList.horseCharger, new LargeEnemyStats(MonsterNameList.horseCharger,
                                                                                Constants.fifteenArmor,
                                                                                        170,
                                                            new Trait[] { 
                                                                            TraitList.master,
                                                                            TraitList.large,
                                                                            TraitList.territorial
                                                                        },
                    CombatActionList.getCombatAction(key: CombatActionList.chargeKey) as Ability, 
                animationAudioClipDictionary: AnimationSFXDictionaryList.horseAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.horseStomper, new LargeEnemyStats(MonsterNameList.horseStomper,
                                                                                Constants.twentyArmor,
                                                                                        170,
                                                            new Trait[] { 
                                                                            TraitList.master,
                                                                            TraitList.large,
                                                                            TraitList.chaotic
                                                                        },
null /* uses a deprecated combat action, see Assets/src/DepricatedCombatActions: new ChargeUpAbility(TraitList.charged, CombatActionList.getCombatAction(key: CombatActionList.stompKey) as Ability) */, 
                animationAudioClipDictionary: AnimationSFXDictionaryList.horseAudioDictionary));
                                                            
        enemyStatsDict.Add(NPCNameList.csalan, new LargeEnemyStats(NPCNameList.csalan,
                                                                                Constants.twentyFiveArmor,
                                                                                        210,
                                                            new Trait[] { 
                                                                            TraitList.master,
                                                                            TraitList.large,
                                                                            TraitList.predatory
                                                                        },
                    CombatActionList.getCombatAction(key: CombatActionList.chargeKey) as Ability, 
                animationAudioClipDictionary: AnimationSFXDictionaryList.horseAudioDictionary));
        #endregion

        #region Saints

        enemyStatsDict.Add(MonsterNameList.stoneSaint, new EnemyStats(MonsterNameList.stoneSaint,
                                                                              Constants.sixtyFiveArmor,
                                                                                                185,
                                               CombatActionList.getCombatAction(key: CombatActionList.evolveKey),
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.saintly,
                                                                                    TraitList.backLine
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.stoneSaintAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.lesserStoneSaint, new EnemyStats(MonsterNameList.stoneSaint,
                                                                              Constants.sixtyFiveArmor,
                                                                                                100,
                                               CombatActionList.getCombatAction(key: CombatActionList.lesserBoulderRollKey),
                                                                    new Trait[] { 
                                                                                    TraitList.master,
                                                                                    TraitList.territorial,
                                                                                    TraitList.cannotSummon
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.stoneSaintAudioDictionary));


        enemyStatsDict.Add(MonsterNameList.largeRock, new EvolutionaryEnemyStats(MonsterNameList.largeRock,
                                                                                    Constants.zeroArmor,
                                                                                                    1,
                                                                                    MonsterNameList.lesserStoneSaint,
                                                                    new Trait[] { 
                                                                                    TraitList.minion,
                                                                                    TraitList.immobile
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.stoneSaintAudioDictionary));

        enemyStatsDict.Add(MonsterNameList.smallRock, new EvolutionaryEnemyStats(MonsterNameList.smallRock,
                                                                              Constants.zeroArmor,
                                                                                                1,
                                                                                MonsterNameList.largeRock,
                                                                    new Trait[] { 
                                                                                    TraitList.minion,
                                                                                    TraitList.immobile
                                                                                },
                                                animationAudioClipDictionary : AnimationSFXDictionaryList.stoneSaintAudioDictionary));

        #endregion

        AlliedSummonStatsList.addEnemyBasedSummons();
    }

}
