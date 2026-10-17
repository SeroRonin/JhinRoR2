using RoR2;
using System.Collections.Generic;
using UnityEngine;

namespace JhinMod.Modules.Characters
{
    internal class JhinItemDisplays : ItemDisplaysBase
    {
        protected override void SetItemDisplayRules(List<ItemDisplayRuleSet.KeyAssetRuleGroup> itemDisplayRules)
        {

            #region SAMPLE ENTRY

            /*
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.TeamWarCry,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTeamWarCry"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });
            */

            #endregion

            #region Base Item Displays
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Jetpack,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBugWings"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.01597F, -0.02117F, 0.07836F),
                            localAngles = new Vector3(0F, 168.477F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.GoldGat,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGoldGat"),
                            childName = "ClavicleL",
                            localPos = new Vector3(-0.25755F, 0.06363F, 0.18382F),
                            localAngles = new Vector3(288.6685F, 0.7761F, 133.0583F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.BFG,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBFG"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.10798F, 0.13824F, 0.06011F),
                            localAngles = new Vector3(0F, 196.6295F, 0F),
                            localScale = new Vector3(0.2F, 0.2F, 0.2F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.CritGlasses,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGlasses"),
                            childName = "Mask",
                            localPos = new Vector3(0F, 0.02774F, 0.01784F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.15F, 0.15F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.CritGlassesVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGlassesVoid"),
                            childName = "Mask",
                            localPos = new Vector3(0F, 0.02774F, 0.01784F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.15F, 0.15F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Syringe,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySyringeCluster"),
                            childName = "ShoulderL",
                            localPos = new Vector3(-0.0425F, 0.09921F, 0.01392F),
                            localAngles = new Vector3(1.73795F, 14.86487F, 83.48145F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Behemoth,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBehemoth"),
                            childName = "Pistol",
                            localPos = new Vector3(-0.07139F, 0.16161F, 0.06817F),
                            localAngles = new Vector3(0F, 330F, 180F),
                            localScale = new Vector3(0.025F, 0.025F, 0.025F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Missile,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMissileLauncher"),
                            childName = "ClavicleL",
                            localPos = new Vector3(-0.20488F, -0.05268F, 0.32381F),
                            localAngles = new Vector3(349.6511F, 70.20036F, 122.8061F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.MissileVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
        {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMissileLauncherVoid"),
                            childName = "ClavicleL",
                            localPos = new Vector3(-0.20488F, -0.05268F, 0.32381F),
                            localAngles = new Vector3(349.6511F, 70.20036F, 122.8061F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
        }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Dagger,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDagger"),
                            childName = "ClavicleL",
                            localPos = new Vector3(-0.08202F, 0.03361F, -0.08902F),
                            localAngles = new Vector3(329.661F, 44.34016F, 156.7149F),
                            localScale = new Vector3(0.75F, 0.75F, 0.75F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Hoof,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {

                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHoof"),
                            childName = "KneeR",
                            localPos = new Vector3(-0.00692F, 0.48656F, -0.06586F),
                            localAngles = new Vector3(70.04605F, 347.9467F, 1.30867F),
                            localScale = new Vector3(0.09F, 0.09F, 0.07F),
                        },

                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.LimbMask,
                            limbMask = LimbFlags.RightCalf
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.ChainLightning,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayUkulele"),
                            childName = "Spine2",
                            localPos = new Vector3(0.00426F, -0.01431F, 0.14378F),
                            localAngles = new Vector3(0.06812F, 353.485F, 32.88659F),
                            localScale = new Vector3(0.4749F, 0.4749F, 0.4749F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.ChainLightningVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
        {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayUkuleleVoid"),
                            childName = "Spine2",
                            localPos = new Vector3(0.00426F, -0.01431F, 0.14378F),
                            localAngles = new Vector3(0.06812F, 353.485F, 32.88659F),
                            localScale = new Vector3(0.4749F, 0.4749F, 0.4749F)
                        }
        }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.GhostOnKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMask"),
                            childName = "Mask",
                            localPos = new Vector3(0F, 0.02656F, 0.04528F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.35F, 0.35F, 0.35F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Mushroom,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMushroom"),
                            childName = "ShoulderR",
                            localPos = new Vector3(-0.0139F, 0.1068F, 0F),
                            localAngles = new Vector3(0F, 0F, 89.4525F),
                            localScale = new Vector3(0.0501F, 0.0501F, 0.0501F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.MushroomVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
        {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMushroomVoid"),
                            childName = "ShoulderR",
                            localPos = new Vector3(-0.0139F, 0.1068F, 0F),
                            localAngles = new Vector3(0F, 0F, 89.4525F),
                            localScale = new Vector3(0.0501F, 0.0501F, 0.0501F)
                        }
        }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.AttackSpeedOnCrit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWolfPelt"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.09133F, -0.07022F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.3F, 0.3F, 0.3F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.BleedOnHit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTriTip"),
                            childName = "Barrel",
                            localPos = new Vector3(0F, 0.70449F, 0.03486F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.2615F, 0.2615F, 0.2615F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.BleedOnHitVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTriTipVoid"),
                            childName = "Barrel",
                            localPos = new Vector3(0F, 0.70449F, 0.03486F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.2615F, 0.2615F, 0.2615F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.WardOnLevel,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWarbanner"),
                            childName = "Pelvis",
                            localPos = new Vector3(0.0168F, -0.00132F, -0.11208F),
                            localAngles = new Vector3(89.43525F, 180F, 270F),
                            localScale = new Vector3(0.3162F, 0.3162F, 0.3162F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.HealOnCrit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayScythe"),
                            childName = "ElbowL",
                            localPos = new Vector3(-0.032F, 0.1777F, -0.03202F),
                            localAngles = new Vector3(275.0495F, 225.0002F, 89.99982F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.HealWhileSafe,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySnail"),
                            childName = "KneeL",
                            localPos = new Vector3(-0.09271F, 0.00503F, -0.00891F),
                            localAngles = new Vector3(81.82445F, 90F, 180F),
                            localScale = new Vector3(0.0289F, 0.0289F, 0.0289F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Clover,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayClover"),
                            childName = "PistolLever",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(85.61921F, 0.0001F, 179.4897F),
                            localScale = new Vector3(0.2749F, 0.2749F, 0.2749F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.CloverVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayCloverVoid"),
                            childName = "PistolLever",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(85.61921F, 0.0001F, 179.4897F),
                            localScale = new Vector3(0.2749F, 0.2749F, 0.2749F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.BarrierOnOverHeal,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayAegis"),
                            childName = "PauldronL",
                            localPos = new Vector3(-0.00423F, 0.02386F, -0.01723F),
                            localAngles = new Vector3(35.85029F, 180F, 0F),
                            localScale = new Vector3(0.10229F, 0.10229F, 0.10229F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.GoldOnHit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBoneCrown"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.09372F, -0.01067F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.WarCryOnMultiKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayPauldron"),
                            childName = "ClavicleR",
                            localPos = new Vector3(-0.01755F, 0.27247F, 0.00079F),
                            localAngles = new Vector3(57.42978F, 180F, 21.47076F),
                            localScale = new Vector3(0.7094F, 0.7094F, 0.7094F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.SprintArmor,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBuckler"),
                            childName = "ElbowR",
                            localPos = new Vector3(-0.04078F, 0.16756F, -0.03124F),
                            localAngles = new Vector3(359.7688F, 236.301F, 178.0504F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.IceRing,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayIceRing"),
                            childName = "ElbowL",
                            localPos = new Vector3(0F, 0.25F, 0F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.45F, 0.45F, 0.45F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.FireRing,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayFireRing"),
                            childName = "ElbowL",
                            localPos = new Vector3(0F, 0.18F, 0F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.45F, 0.45F, 0.45F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.ElementalRingVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayVoidRing"),
                            childName = "ElbowL",
                            localPos = new Vector3(0F, 0.215F, 0F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.45F, 0.45F, 0.45F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.UtilitySkillMagazine,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayAfterburnerShoulderRing"),
                            childName = "ClavicleR",
                            localPos = new Vector3(-0.11528F, 0.17295F, -0.16163F),
                            localAngles = new Vector3(0.00001F, 315.1467F, 263.4882F),
                            localScale = new Vector3(0.3F, 0.3F, 0.3F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayAfterburnerShoulderRing"),
                            childName = "ClavicleR",
                            localPos = new Vector3(-0.17966F, 0.15012F, -0.10754F),
                            localAngles = new Vector3(0F, 315F, 263F),
                            localScale = new Vector3(0.25F, 0.25F, 0.25F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.JumpBoost,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWaxBird"),
                            childName = "ClavicleR",
                            localPos = new Vector3(-0.19699F, 0.06009F, 0.03037F),
                            localAngles = new Vector3(353.7556F, 75.08166F, 295.9886F),
                            localScale = new Vector3(0.5253F, 0.5253F, 0.5253F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.ArmorReductionOnHit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWarhammer"),
                            childName = "Pistol",
                            localPos = new Vector3(-0.04711F, -0.01435F, 0F),
                            localAngles = new Vector3(58.44178F, 270F, 270F),
                            localScale = new Vector3(0.03F, 0.03F, 0.03F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.NearbyDamageBonus,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDiamond"),
                            childName = "HandR",
                            localPos = new Vector3(-0.00001F, 0.05535F, -0.0196F),
                            localAngles = new Vector3(351.3296F, 13.17888F, 0F),
                            localScale = new Vector3(0.025F, 0.025F, 0.025F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.ArmorPlate,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRepulsionArmorPlate"),
                            childName = "HipR",
                            localPos = new Vector3(-0.04996F, 0.30425F, -0.06435F),
                            localAngles = new Vector3(83.36092F, 97.32895F, 81.15715F),
                            localScale = new Vector3(0.25F, 0.25F, 0.25F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.CommandMissile,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMissileRack"),
                            childName = "Spine2",
                            localPos = new Vector3(0F, 0.18279F, 0.11944F),
                            localAngles = new Vector3(61.74548F, 0F, 0F),
                            localScale = new Vector3(0.3362F, 0.3362F, 0.3362F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Feather,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayFeather"),
                            childName = "KneeL",
                            localPos = new Vector3(0.0003F, 0.37481F, 0.0139F),
                            localAngles = new Vector3(270F, 91.2661F, 0F),
                            localScale = new Vector3(0.025F, 0.025F, 0.025F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Crowbar,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayCrowbar"),
                            childName = "HipL",
                            localPos = new Vector3(-0.10391F, 0.2334F, 0.03396F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.1936F, 0.1936F, 0.1936F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.FallBoots,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGravBoots"),
                            childName = "KneeR",
                            localPos = new Vector3(0F, 0.5F, 0F),
                            localAngles = new Vector3(0F, 180F, 180F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGravBoots"),
                            childName = "KneeL",
                            localPos = new Vector3(0F, 0.5F, 0F),
                            localAngles = new Vector3(0F, 180F, 180F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.ExecuteLowHealthElite,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGuillotine"),
                            childName = "BarrelFlag2",
                            localPos = new Vector3(0.03495F, 0.09765F, 0F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0.12336F, 0.1843F, 0.15801F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.EquipmentMagazine,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBattery"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.07796F, 0.02218F, 0.10984F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0.0773F, 0.0773F, 0.0773F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.EquipmentMagazineVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
        {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayFuelCellVoid"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.07796F, 0.02218F, 0.10984F),
                            localAngles = new Vector3(-0.00001F, 180F, 180F),
                            localScale = new Vector3(0.0773F, 0.0773F, 0.0773F)
                        }
        }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.NovaOnHeal,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDevilHorns"),
                            childName = "Head",
                            localPos = new Vector3(0.03789F, 0.08892F, -0.04035F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.3F, 0.3F, 0.3F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDevilHorns"),
                            childName = "Head",
                            localPos = new Vector3(-0.03122F, 0.08893F, -0.04035F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(-0.3F, 0.3F, 0.3F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Infusion,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayInfusion"),
                            childName = "Barrel",
                            localPos = new Vector3(0F, 0.46111F, -0.07462F),
                            localAngles = new Vector3(0F, 90F, 90F),
                            localScale = new Vector3(0.5253F, 0.5253F, 0.5253F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Medkit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMedkit"),
                            childName = "Pelvis",
                            localPos = new Vector3(0.0696F, 0.06255F, 0.09941F),
                            localAngles = new Vector3(90F, 207.9335F, 0F),
                            localScale = new Vector3(0.4F, 0.4F, 0.4F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Bandolier,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBandolier"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.01611F, -0.03243F, -0.00028F),
                            localAngles = new Vector3(87.98647F, 180.0001F, 6.42493F),
                            localScale = new Vector3(0.24718F, 0.39623F, 0.1323F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.BounceNearby,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHook"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.05998F, 0.02172F, 0.07526F),
                            localAngles = new Vector3(294.2245F, 123.6122F, 327.8138F),
                            localScale = new Vector3(0.214F, 0.214F, 0.214F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.IgniteOnKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGasoline"),
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0.09541F, -0.16233F),
                            localAngles = new Vector3(80.83715F, 0F, 270F),
                            localScale = new Vector3(0.3165F, 0.3165F, 0.3165F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.StunChanceOnHit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayStunGrenade"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.04064F, 0.00708F, 0.13153F),
                            localAngles = new Vector3(90F, 63.23067F, 0F),
                            localScale = new Vector3(0.4F, 0.4F, 0.4F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Firework,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayFirework"),
                            childName = "MuzzlePistol",
                            localPos = new Vector3(0F, 0F, -0.02F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.LunarDagger,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayLunarDagger"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.04015F, 0.06936F, -0.10458F),
                            localAngles = new Vector3(284.8409F, 300.1394F, 58.75644F),
                            localScale = new Vector3(0.3385F, 0.3385F, 0.3385F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Knurl,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayKnurl"), //HIDDEN
                            childName = "Floor",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0F, 0F, 0F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.BeetleGland,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBeetleGland"), //HIDDEN in pelvis
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.SprintBonus,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySoda"), //HIDDEN in pelvis
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.SecondarySkillMagazine,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDoubleMag"),
                            childName = "Pistol",
                            localPos = new Vector3(0.09384F, 0.23319F, 0F),
                            localAngles = new Vector3(270F, 90F, 0F),
                            localScale = new Vector3(0.0441F, 0.0441F, 0.0441F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.StickyBomb,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayStickyBomb"), //HIDDEN in pelvis
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.TreasureCache,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayKey"), //HIDDEN in pelvis
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.TreasureCacheVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayKeyVoid"), //HIDDEN in pelvis
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.BossDamageBonus,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayAPRound"),
                            childName = "Pistol",
                            localPos = new Vector3(0F, 0.23522F, -0.06264F),
                            localAngles = new Vector3(0F, 90F, 90F),
                            localScale = new Vector3(0.3F, 0.3F, 0.3F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.SlowOnHit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBauble"), //HIDDEN in pelvis
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.SlowOnHitVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
        {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBaubleVoid"), //HIDDEN in pelvis
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
        }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.ExtraLife,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHippo"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.12132F, 0.09769F, -0.16141F),
                            localAngles = new Vector3(0F, 201.8478F, 0F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.ExtraLifeVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
        {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHippoVoid"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.12132F, 0.09769F, -0.16141F),
                            localAngles = new Vector3(0F, 201.8478F, 0F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        }
        }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.KillEliteFrenzy,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBrainstalk"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.08882F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.RepeatHeal,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayCorpseFlower"),
                            childName = "PistolLever",
                            localPos = new Vector3(0F, 0F, 0.10244F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0.1511F, 0.1511F, 0.1511F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.AutoCastEquipment,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayFossil"),
                            childName = "HandL",
                            localPos = new Vector3(0.00001F, 0.07241F, 0.02924F),
                            localAngles = new Vector3(0F, 90F, 0F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.IncreaseHealing,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayAntler"),
                            childName = "Head",
                            localPos = new Vector3(0.035F, 0.09F, -0.04F),
                            localAngles = new Vector3(0F, 90F, 0F),
                            localScale = new Vector3(0.25F, 0.25F, 0.25F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayAntler"),
                            childName = "Head",
                            localPos = new Vector3(-0.035F, 0.09F, -0.04F),
                            localAngles = new Vector3(0F, 90F, 0F),
                            localScale = new Vector3(0.25F, 0.25F, -0.25F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.TitanGoldDuringTP,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGoldHeart"),
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(335.0033F, 343.2951F, 0F),
                            localScale = new Vector3(0.1191F, 0.1191F, 0.1191F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.SprintWisp,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBrokenMask"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.18355F, 0.01568F, 0.02431F),
                            localAngles = new Vector3(12.08137F, 274.5762F, 180.746F),
                            localScale = new Vector3(0.1385F, 0.1385F, 0.1385F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.BarrierOnKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBrooch"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.01113F, 0.11715F, -0.15682F),
                            localAngles = new Vector3(67.89054F, 188.8848F, 0F),
                            localScale = new Vector3(0.25F, 0.25F, 0.25F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.TPHealingNova,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGlowFlower"),
                            childName = "Head",
                            localPos = new Vector3(-0.0589F, 0.11066F, -0.07289F),
                            localAngles = new Vector3(340.4106F, 253.1449F, 180F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.LunarUtilityReplacement,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBirdFoot"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Thorns,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRazorwireLeft"),
                            childName = "Barrel",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.25F, 0.25F, 0.6F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.LunarPrimaryReplacement,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBirdEye"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.07746F, -0.10295F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0.25F, 0.25F, 0.25F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.NovaOnLowHealth,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayJellyGuts"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.LunarTrinket,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBeads"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Plant,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayInterstellarDeskPlant"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Bear,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBear"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.04741F, 0.0332F, -0.20515F),
                            localAngles = new Vector3(1.97476F, 187.661F, 2.05527F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.BearVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
        {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBearVoid"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.04741F, 0.0332F, -0.20515F),
                            localAngles = new Vector3(1.97476F, 187.661F, 2.05527F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        }
        }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.DeathMark,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDeathMark"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.ExplodeOnDeath,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWilloWisp"),
                            childName = "Pelvis",
                            localPos = new Vector3(0.12035F, 0.01459F, 0.07371F),
                            localAngles = new Vector3(-0.00001F, 180F, 180F),
                            localScale = new Vector3(0.0283F, 0.0283F, 0.0283F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.ExplodeOnDeathVoid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWillowWispVoid"),
                            childName = "Pelvis",
                            localPos = new Vector3(0.12035F, 0.01459F, 0.07371F),
                            localAngles = new Vector3(-0.00001F, 180F, 180F),
                            localScale = new Vector3(0.0283F, 0.0283F, 0.0283F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Seed,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySeed"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.SprintOutOfCombat,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWhip"),
                            childName = "Pelvis",
                            localPos = new Vector3(0.15555F, 0.07779F, 0.01262F),
                            localAngles = new Vector3(28.16826F, 186.997F, 194.5737F),
                            localScale = new Vector3(0.2845F, 0.2845F, 0.2845F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = JunkContent.Items.CooldownOnCrit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySkull"),
                            childName = "HandL",
                            localPos = new Vector3(0.00002F, 0.13426F, 0.01723F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.05696F, 0.05696F, 0.05696F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Phasing,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayStealthkit"),
                            childName = "Head",
                            localPos = new Vector3(-0.0063F, 0.14618F, 0.0558F),
                            localAngles = new Vector3(309.9934F, 180F, 180F),
                            localScale = new Vector3(0.1454F, 0.2399F, 0.16F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.PersonalShield,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayShieldGenerator"),
                            childName = "Spine2",
                            localPos = new Vector3(0F, 0F, -0.18638F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0.1057F, 0.1057F, 0.1057F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.ShockNearby,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTeslaCoil"),
                            childName = "ClavicleL",
                            localPos = new Vector3(-0.04202F, 0.12458F, 0.05112F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0.3229F, 0.3229F, 0.3229F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.ShieldOnly,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayShieldBug"),
                            childName = "Head",
                            localPos = new Vector3(-0.03664F, 0.14127F, -0.06502F),
                            localAngles = new Vector3(0F, 90F, 0F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayShieldBug"),
                            childName = "Head",
                            localPos = new Vector3(0.03664F, 0.14127F, -0.06502F),
                            localAngles = new Vector3(0F, 270F, 0F),
                            localScale = new Vector3(-0.15F, 0.15F, 0.15F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.AlienHead,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayAlienHead"),
                            childName = "Floor",
                            localPos = new Vector3(-0.31008F, 1.89506F, -0.3622F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.6701F, 0.6701F, 0.6701F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.HeadHunter,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySkullCrown"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.09301F, -0.01642F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.25F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.EnergizedOnEquipmentUse,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWarHorn"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.14143F, 0.0226F, -0.00947F),
                            localAngles = new Vector3(30F, 270F, 180F),
                            localScale = new Vector3(0.2732F, 0.2732F, 0.2732F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.FlatHealth,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySteakCurved"),
                            childName = "ClavicleL",
                            localPos = new Vector3(-0.12387F, 0.08206F, 0.09369F),
                            localAngles = new Vector3(0F, 330F, 90F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Tooth,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayToothMeshLarge"),
                            childName = "Mask",
                            localPos = new Vector3(-0.01603F, -0.02693F, 0.01627F),
                            localAngles = new Vector3(0F, 207.236F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Pearl,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayPearl"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.12F, 0F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.ShinyPearl,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayShinyPearl"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.12F, 0F),
                            localAngles = new Vector3(90F, 295F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.BonusGoldPackOnKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTome"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.19304F, 0.04446F, 0.02471F),
                            localAngles = new Vector3(7.56287F, 275.0923F, 270F),
                            localScale = new Vector3(0.0475F, 0.0475F, 0.0475F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Squid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySquidTurret"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Icicle,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayFrostRelic"),
                            childName = "Floor",
                            localPos = new Vector3(0.46089F, 1.74349F, -0.3211F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(1F, 1F, 1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.Talisman,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTalisman"),
                            childName = "Floor",
                            localPos = new Vector3(-0.64314F, 1.41587F, -0.29917F),
                            localAngles = new Vector3(-0.00001F, 180F, 180F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.LaserTurbine,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayLaserTurbine"),
                            childName = "Spine2",
                            localPos = new Vector3(0F, 0.06499F, 0.13669F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.2159F, 0.2159F, 0.2159F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.FocusConvergence,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayFocusedConvergence"),
                            childName = "Floor",
                            localPos = new Vector3(0.71757F, 1.33762F, -0.32273F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = JunkContent.Items.Incubator,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayAncestralIncubator"),
                            childName = "ElbowR",
                            localPos = new Vector3(-0.0398F, 0.08172F, -0.04611F),
                            localAngles = new Vector3(353.0521F, 317.2421F, 162.4065F),
                            localScale = new Vector3(0.02F, 0.02F, 0.02F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.FireballsOnHit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayFireballsOnHit"),
                            childName = "HandL",
                            localPos = new Vector3(0.00001F, 0.14895F, 0.01799F),
                            localAngles = new Vector3(270F, 180F, 0F),
                            localScale = new Vector3(0.025F, 0.025F, 0.025F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.SiphonOnLowHealth,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySiphonOnLowHealth"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.BleedOnHitAndExplode,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBleedOnHitAndExplode"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.MonstersOnShrineUse,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMonstersOnShrineUse"),
                            childName = "HipL",
                            localPos = new Vector3(-0.07519F, 0.12995F, 0.09356F),
                            localAngles = new Vector3(55.96533F, 217.3642F, 338.2621F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Items.RandomDamageZone,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRandomDamageZone"),
                            childName = "Spine2",
                            localPos = new Vector3(0F, 0.11759F, 0.11868F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.0465F, 0.0465F, 0.0465F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Fruit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayFruit"),
                            childName = "KneeR",
                            localPos = new Vector3(0.15779F, 0.08954F, -0.17796F),
                            localAngles = new Vector3(0F, 27.51383F, 135.8866F),
                            localScale = new Vector3(0.2118F, 0.2118F, 0.2118F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.AffixRed,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteHorn"),
                            childName = "Head",
                            localPos = new Vector3(-0.0353F, 0.12531F, -0.05678F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteHorn"),
                            childName = "Head",
                            localPos = new Vector3(0.0353F, 0.12531F, -0.05678F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(-0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.AffixBlue,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteRhinoHorn"),
                            childName = "Head",
                            localPos = new Vector3(0.00029F, 0.09403F, -0.10646F),
                            localAngles = new Vector3(342.4513F, 178.4768F, 0.88091F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteRhinoHorn"),
                            childName = "Head",
                            localPos = new Vector3(0.00028F, 0.11957F, -0.08864F),
                            localAngles = new Vector3(325.1065F, 178.1566F, 1.02403F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.AffixWhite,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteIceCrown"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.15569F, -0.01202F),
                            localAngles = new Vector3(270F, 180F, 0F),
                            localScale = new Vector3(0.015F, 0.015F, 0.015F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.AffixPoison,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteUrchinCrown"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.13462F, -0.02103F),
                            localAngles = new Vector3(270F, 180F, 0F),
                            localScale = new Vector3(0.02F, 0.02F, 0.02F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.AffixHaunted,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteStealthCrown"),
                            childName = "Head",
                            localPos = new Vector3(-0.00001F, 0.12951F, -0.02147F),
                            localAngles = new Vector3(277.4397F, 0.00001F, 180F),
                            localScale = new Vector3(0.02F, 0.02F, 0.02F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.AffixLunar,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
        {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteLunar,Eye"),
                            childName = "Mask",
                            localPos = new Vector3(0F, 0.09342F, -0.01168F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
        }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.CritOnUse,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayNeuralImplant"),
                            childName = "Mask",
                            localPos = new Vector3(0F, 0.03154F, -0.05594F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.DroneBackup,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRadio"),
                            childName = "FrontCloakRoot",
                            localPos = new Vector3(-0.04324F, 0.00031F, -0.04939F),
                            localAngles = new Vector3(18.57076F, 177.0391F, 218.7179F),
                            localScale = new Vector3(0.2641F, 0.2641F, 0.2641F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Lightning,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefab = ItemDisplays.LoadDisplay("displaylightningarmcustom"),
                            childName = "ClavicleR",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.35F, 0.35F, 0.35F)
                        },

                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.LimbMask,
                            limbMask = LimbFlags.RightArm
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.BurnNearby,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayPotion"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.CrippleWard,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEffigy"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.QuestVolatileBattery,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBatteryArray"),
                            childName = "Spine2",
                            localPos = new Vector3(0F, 0.08686F, 0.17006F),
                            localAngles = new Vector3(346.7119F, 0F, 0F),
                            localScale = new Vector3(0.2188F, 0.2188F, 0.2188F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.GainArmor,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayElephantFigure"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Recycle,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRecycler"),
                            childName = "HipL",
                            localPos = new Vector3(0.0038F, 0.12677F, 0.14698F),
                            localAngles = new Vector3(1.91389F, 85.8673F, 179.812F),
                            localScale = new Vector3(0.03F, 0.03F, 0.03F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.FireBallDash,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEgg"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Cleanse,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWaterPack"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Tonic,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTonic"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Gateway,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayVase"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Meteor,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMeteor"),
                            childName = "Floor",
                            localPos = new Vector3(0F, 2.09845F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Saw,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySawmerang"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.21056F, 0F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Blackhole,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGravCube"),
                            childName = "Floor",
                            localPos = new Vector3(0F, 1.37911F, -0.45526F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.Scanner,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayScanner"),
                            childName = "ClavicleL",
                            localPos = new Vector3(-0.09963F, 0.0064F, 0.03243F),
                            localAngles = new Vector3(0F, 0F, 96.12756F),
                            localScale = new Vector3(0.0861F, 0.0861F, 0.0861F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.DeathProjectile,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDeathProjectile"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.LifestealOnHit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayLifestealOnHit"),
                            childName = "Floor",
                            localPos = new Vector3(0.49058F, 1.18238F, -0.14099F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.1246F, 0.1246F, 0.1246F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = RoR2Content.Equipment.TeamWarCry,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTeamWarCry"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });
            #endregion

            #region DLC1Content Items
            //  VOID ITEMS are listed next to their base counterpart
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.AttackSpeedAndMoveSpeed,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayCoffee"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.CritDamage,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayLaserSight"),
                            childName = "Pistol",
                            localPos = new Vector3(-0.06217F, 0.10166F, 0F),
                            localAngles = new Vector3(-0.00001F, 180F, 270F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.FragileDamageBonus,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDelicateWatch"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.FreeChest,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayShippingRequestForm"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.GoldOnHurt,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRollOfPennies"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.HalfAttackSpeedHalfCooldowns,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayLunarShoulderNature"),
                            childName = "ShoulderR",
                            localPos = new Vector3(-0.01714F, 0.11402F, -0.00515F),
                            localAngles = new Vector3(0.00001F, 163.26F, 222.5274F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.HalfSpeedDoubleHealth,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayLunarShoulderStone"),
                            childName = "ClavicleL",
                            localPos = new Vector3(-0.03743F, 0.20555F, 0.06519F),
                            localAngles = new Vector3(0F, 270F, 236.7003F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.HealingPotion,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHealingPotion"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.ImmuneToDebuff,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRainCoatBelt"),
                            childName = "Pelvis",
                            localPos = new Vector3(0F, -0.05229F, 0.0128F),
                            localAngles = new Vector3(0F, 0F, 180F),
                            localScale = new Vector3(0.61204F, 0.5F, 0.58219F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.LunarSun,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySunHead"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.06957F, -0.027F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F),
                        },
                        
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySunHeadNeck"),
                            childName = "Spine2",
                            localPos = new Vector3(0.02499F, 0.18279F, -0.05582F),
                            localAngles = new Vector3(0F, 90F, 345.7381F),
                            localScale = new Vector3(0.75F, 0.75F, 0.75F)
                        },

                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.LimbMask,
                            limbMask = LimbFlags.Head
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.MinorConstructOnKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDefenseNucleus"),
                            childName = "Floor",
                            localPos = new Vector3(0F, 1.82682F, -0.65089F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.2F, 0.2F, 0.2F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.MoreMissile,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayICBM"),
                            childName = "Spine2",
                            localPos = new Vector3(0F, 0F, 0.12284F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.MoveSpeedOnKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGrappleHook"),
                            childName = "Barrel",
                            localPos = new Vector3(0F, 0.66219F, 0F),
                            localAngles = new Vector3(-0.00001F, 180F, 180F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.OutOfCombatArmor,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayOddlyShapedOpal"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.PermanentDebuffOnHit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayScorpion"),
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 180F),
                            localScale = new Vector3(1F, 1F, 1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.PrimarySkillShuriken,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayShuriken"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.RandomEquipmentTrigger,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBottledChaos"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.RandomlyLunar,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDomino"),
                            childName = "Floor",
                            localPos = new Vector3(-0.48017F, 1.43618F, 0.08161F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(1F, 1F, 1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.RegeneratingScrap,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRegeneratingScrap"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.14832F, 0.00204F, -0.03092F),
                            localAngles = new Vector3(33.93078F, 47.16593F, 180F),
                            localScale = new Vector3(0.25F, 0.25F, 0.25F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.StrengthenBurn,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGasTank"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Items.VoidMegaCrabItem,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMegaCrabItem"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Equipment.BossHunter,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTricornGhost"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.14308F, -0.00296F),
                            localAngles = new Vector3(12.27128F, 180F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBlunderbuss"),
                            childName = "Floor",
                            localPos = new Vector3(-0.46683F, 1.72429F, 0F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(1F, 1F, 1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Elites.Earth.eliteEquipmentDef,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteMendingAntlers"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.12959F, -0.06377F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.4F, 0.4F, 0.4F)
                        }
                    }
                }
            });
            
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Equipment.EliteVoidEquipment,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayAffixVoid"),
                            childName = "Mask",
                            localPos = new Vector3(0F, 0F, 0.03923F),
                            localAngles = new Vector3(90F, 180F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            /*
            //Overloading Excavator, doesn't have a keyAsset
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Equipment.???,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayIrradiatingLaser"), //HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });*/

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Equipment.LunarPortalOnUse,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
{
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayLunarPortalOnUse"),
                            childName = "Floor",
                            localPos = new Vector3(-0.51614F, 2.00644F, 0F),
                            localAngles = new Vector3(-0.00001F, 180F, 180F),
                            localScale = new Vector3(1F, 1F, 1F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Equipment.Molotov,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMolotov"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Equipment.MultiShopCard,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayExecutiveCard"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC1Content.Equipment.VendingMachine,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayVendingMachine"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });
            #endregion

            #region DLC2Content Items
            // Bolstering Lantern
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.AttackSpeedPerNearbyAllyOrEnemy,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRageCrystal"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // War Bonds
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.BarrageOnBoss,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTreasuryDividends"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Growth Nectar
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.BoostAllStats,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGrowthNectar"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.11F, -0.03F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.3F, 0.3F, 0.3F)
                        }
                    }
                }
            });

            // Warped Echo
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.DelayedDamage,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDelayedDamage"),
                            childName = "Head",
                            localPos = new Vector3(0.03153F, 0.06386F, -0.10715F),
                            localAngles = new Vector3(0F, 164.9873F, 180F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            // Chance Doll
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.ExtraShrineItem,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayChanceDoll"),
                            childName = "Pelvis",
                            localPos = new Vector3(0.10417F, -0.02678F, -0.02628F),
                            localAngles = new Vector3(348.347F, 113.8835F, 175.0751F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });            
            
            // Prayer Beads
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.ExtraStatsOnLevelUp,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayPrayerBeads"),
                            childName = "Spine2",
                            localPos = new Vector3(0F, 0.18F, -0.06F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.9F, 0.9F, 0.9F)
                        }
                    }
                }
            });

            // Chronic Expansion
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.IncreaseDamageOnMultiKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayIncreaseDamageOnMultiKill"),
                            childName = "Barrel",
                            localPos = new Vector3(0F, -0.088F, -0.233F),
                            localAngles = new Vector3(45F, 0F, 0F),
                            localScale = new Vector3(-0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Luminous Shot
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.IncreasePrimaryDamage,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayIncreasePrimaryDamage"),
                            childName = "Barrel",
                            localPos = new Vector3(0F, 0.365F, -0.002F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.8F, 0.9F, 0.8F)
                        }
                    }
                }
            });

            // Sonorous Echos
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.ItemDropChanceOnKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySonorousEcho"),
                            childName = "PauldronL",
                            localPos = new Vector3(-0.04817F, -0.02486F, 0.04279F),
                            localAngles = new Vector3(0F, 134.8839F, 0F),
                            localScale = new Vector3(1F, 1F, 1F)
                        }
                    }
                }
            });

            // Breaching Fin
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.KnockBackHitEnemies,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayKnockbackFin"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.00001F, 0.1527F, 0.0429F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            // Sale Star
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.LowerPricedChests,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayLowerPricedChests"),
                            childName = "Floor",
                            localPos = new Vector3(0.5F, 1.75F, -0.55F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0.75F, 0.75F, 0.75F)
                        }
                    }
                }
            });

            // Runic Lens
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.MeteorAttackOnHighDamage,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMeteorAttackOnHighDamage"),
                            childName = "Head",
                            localPos = new Vector3(0.02167F, 0.01398F, -0.09024F),
                            localAngles = new Vector3(359.4045F, 187.9697F, 338.9072F),
                            localScale = new Vector3(0.2F, 0.2F, 0.2F)
                        }
                    }
                }
            });

            // Longstanding Solitude
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.OnLevelUpFreeUnlock,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayOnLevelUpFreeUnlock"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayOnLevelUpFreeUnlockTablet"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Elusive Antlers
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.SpeedBoostPickup,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayElusiveAntlersRight"),
                            childName = "Head",
                            localPos = new Vector3(-0.0175F, 0.1F, -0.05F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayElusiveAntlersLeft"),
                            childName = "Head",
                            localPos = new Vector3(0.0175F, 0.1F, -0.05F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            // Electric Boomerang
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.StunAndPierce,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayElectricBoomerang"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Unstable Transmitter
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.TeleportOnLowHealth,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayTeleportOnLowHealth"),
                            childName = "BarrelFlag2",
                            localPos = new Vector3(0.034F, 0.17F, 0.035F),
                            localAngles = new Vector3(5F, 0F, 180F),
                            localScale = new Vector3(1F, 1F, 1F)
                        }
                    }
                }
            });

            // Noxious Thorns
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Items.TriggerEnemyDebuffs,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayNoxiousThorn"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Aurelionite's Blessing
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Equipment.EliteAurelioniteEquipment,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteAurelioniteEquipment"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.13F, -0.1F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        }
                    }
                }
            });

            // His Spiteful Boon
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Equipment.EliteBeadEquipment,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteBeadSpike"),
                            childName = "PauldronR",
                            localPos = new Vector3(0F, 0F, -0.1F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.02F, 0.02F, 0.015F)
                        }
                    }
                }
            });


            // Seed of Life
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC2Content.Equipment.HealAndRevive,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHealAndRevive"),
                            childName = "Spine2",
                            localPos = new Vector3(0.0053F, 0.04113F, -0.18412F),
                            localAngles = new Vector3(352.6416F, 273.0794F, 160.4931F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });
            #endregion

            #region DLC3Content Items
            // Eclipse Lite
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.BarrierOnCooldown,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBarrierOnCooldown"), //NOT ADJUSTED YET
                            childName = "Pelvis",
                            localPos = new Vector3(-0.10768F, 0.05629F, -0.06822F),
                            localAngles = new Vector3(0F, 180F, 182.9624F),
                            localScale = new Vector3(0.075F, 0.075F, 0.075F)
                        }
                    }
                }
            });

            // Quick Fix
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.BonusHealthBoost,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayQuickFix"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.12243F, -0.01867F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.2F, 0.2F, 0.2F)
                        }
                    }
                }
            });

            // Seared Steak
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.CookedSteak,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayCookedSteakCurved"),
                            childName = "ClavicleL",
                            localPos = new Vector3(-0.12387F, 0.08206F, 0.09369F),
                            localAngles = new Vector3(0F, 330F, 90F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Hiker's Boots
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.CritAtLowerElevation,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("CritAtLowerElevationDisplay"),
                            childName = "BarrelFlag2",
                            localPos = new Vector3(0.04342F, 0.06776F, 0.00537F),
                            localAngles = new Vector3(332.7342F, 80.7358F, 177.5736F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Box of Dynamite
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.DronesDropDynamite,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DronesDropDynamiteDisplay"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.13253F, -0.00059F, 0.0629F),
                            localAngles = new Vector3(3.66097F, 164.0753F, 270F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Substandard Duplicator
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.Duplicator,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDuplicator"),
                            childName = "Pistol",
                            localPos = new Vector3(-0.05076F, 0.03637F, 0F),
                            localAngles = new Vector3(340F, 270F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Functional Coupler
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.ExtraEquipment,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayExtraEquipment"),
                            childName = "Head",
                            localPos = new Vector3(-0.03882F, 0.06561F, -0.06257F),
                            localAngles = new Vector3(0F, 200F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Faraday Spur
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.JumpDamageStrike,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayJumpDamageStrike"),
                            childName = "FootR",
                            localPos = new Vector3(-0.0085F, -0.0314F, 0F),
                            localAngles = new Vector3(0F, 270F, 180F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayJumpDamageStrike"),
                            childName = "FootL",
                            localPos = new Vector3(0.0185F, -0.0314F, 0F),
                            localAngles = new Vector3(0F, 90F, 180F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            // Encrypted Cerebellum
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.MasterBattery,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayPowerOrbSphere"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Orphaned Core
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.PhysicsProjectile,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("PhysicsProjectileDisplay"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.00519F, 0.11937F, -0.14537F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.025F, 0.025F, 0.025F)
                        }
                    }
                }
            });

            // Prison Matrix
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.PowerCube,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayPowerCube"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Ocular Battery
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.PowerOrbSphere, // CONFIRM
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayPowerOrbSphere"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Sentry Key
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.PowerPyramid,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayPowerPyramid"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Networked Suffering
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.SharedSuffering,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("SharedSufferingDisplay"),
                            childName = "HandR",
                            localPos = new Vector3(-0.00225F, 0.06563F, -0.00772F),
                            localAngles = new Vector3(274.2241F, 180F, 198.6477F),
                            localScale = new Vector3(0.075F, 0.075F, 0.075F)
                        }
                    }
                }
            });

            // Kinetic Dampener
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.ShieldBooster,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayShieldBooster"),
                            childName = "ElbowR",
                            localPos = new Vector3(0F, 0.175F, 0F),
                            localAngles = new Vector3(270F, 90F, 0F),
                            localScale = new Vector3(0.25F, 0.25F, 0.25F)
                        }
                    }
                }
            });

            // Faulty Conductor
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.ShockDamageAura,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("ShockDamageAuraDisplay"),
                            childName = "MuzzlePistol",
                            localPos = new Vector3(0F, 0F, -0.025F),
                            localAngles = new Vector3(270F, 0F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Collector's Compulsion
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.SpeedOnPickup,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("SpeedOnPickupDisplay"), // Hidden
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Hearty Stew
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.Stew,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("StewDisplay"),
                            childName = "KneeR",
                            localPos = new Vector3(-0.08196F, 0.01065F, 0.00918F),
                            localAngles = new Vector3(0F, 0F, 100.0632F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            // Ultimate Meal
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.UltimateMeal,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("UltimateMealDisplay"),
                            childName = "Barrel",
                            localPos = new Vector3(0F, 0.85F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            // Sauteed Worms
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Items.WyrmOnHit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWyrmOnhit"),
                            childName = "Spine1",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Of One Mind
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Equipment.EliteCollectiveEquipment,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteCollectiveHorn"),
                            childName = "Head",
                            localPos = new Vector3(-0.05F, 0.035F, -0.1F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteCollectiveHorn"),
                            childName = "Head",
                            localPos = new Vector3(0.05F, 0.035F, -0.1F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(-0.1F, 0.1F, 0.1F)
                        },
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteCollectiveRing"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.05F, -0.05F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // G-Force Accelerator
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Equipment.GroundEnemies,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGroundEnemies"),
                            childName = "BarrelFlag2",
                            localPos = new Vector3(0.04191F, 0.04009F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            // Dues Ex Machina
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC3Content.Equipment.Parry,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("ParryDisplay"),
                            childName = "PauldronR",
                            localPos = new Vector3(0.17735F, 0.00881F, 0.05689F),
                            localAngles = new Vector3(0F, 107.083F, 270F),
                            localScale = new Vector3(1F, 1F, 1F)
                        }
                    }
                }
            });
            #endregion

            #region DLC4Content Items
            // Ritual Helmet
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.SprintDamage,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySprintDamage"),
                            childName = "Head",
                            localPos = new Vector3(0F, 0.035F, -0.03F),
                            localAngles = new Vector3(0F, 180F, 0F),
                            localScale = new Vector3(0.15F, 0.15F, 0.15F)
                        }
                    }
                }
            });

            // Corpse Lily
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.BlightZone,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBlightZone"), // HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Nightmare Demon
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.DreamDemon,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayDreamDemon"),
                            childName = "Spine2",
                            localPos = new Vector3(-0.00001F, 0.16231F, 0.12922F),
                            localAngles = new Vector3(330F, 0F, 180F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            // Ghost Blades
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.GhostBlades,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGhostBlades"),
                            childName = "Pelvis",
                            localPos = new Vector3(0.133F, -0.0132F, 0.0186F),
                            localAngles = new Vector3(330F, 0F, 0F),
                            localScale = new Vector3(0.33F, 0.33F, 0.33F)
                        }
                    }
                }
            });

            // Totem of Avarice
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.GoldenGoose,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayGoldenGoose"),
                            childName = "Pistol",
                            localPos = new Vector3(-0.033F, 0.272F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Dream Crucible
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.LowHealthOrbSpawner,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayLowHealthOrbSpawner"),
                            childName = "ClavicleL",
                            localPos = new Vector3(-0.05139F, 0.14706F, 0.07265F),
                            localAngles = new Vector3(90F, 0F, 0F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            // Sanguine Chalice
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.SanguineChalice,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySanguineChalice"), // NOT ADJUSTED
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Vengeful Spirit
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.VengefulSpirit,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayVengefulSpirit"), // NOT ADJUSTED
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Vile Censer
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.VileCenser,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayVileCenser"),
                            childName = "BarrelFlag2",
                            localPos = new Vector3(0.03553F, 0.02747F, 0.00725F),
                            localAngles = new Vector3(11.16657F, 359.7756F, 178.8414F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Infernal Mark
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.CausticPheromones,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayCausticPheromones"),
                            childName = "MainHurtbox",
                            localPos = new Vector3(0.52425F, 0F, -0.32883F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.5F, 0.5F, 0.5F)
                        }
                    }
                }
            });

            // Earthbound Vessel
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.RechargeableJump,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRechargeableJump"), // HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Peace Flower
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.HelpWake,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHelpWake"),
                            childName = "HandL",
                            localPos = new Vector3(0.01077F, 0.06848F, -0.00836F),
                            localAngles = new Vector3(0.05866F, 340.5834F, 270.1664F),
                            localScale = new Vector3(0.075F, 0.075F, 0.075F)
                        }
                    }
                }
            });

            // Hex of Blindness
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.Blindness,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBlindness"),
                            childName = "Head",
                            localPos = new Vector3(-0.02674F, 0.06449F, -0.09715F),
                            localAngles = new Vector3(0F, 8.70582F, 0F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            // Hex of Pain
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.HexCurse,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHexCurse"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.12148F, -0.05418F, 0.08185F),
                            localAngles = new Vector3(289.194F, 134.1727F, 161.8817F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            // Hex of Strife
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.HexMountain,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHexMountain"),
                            childName = "ShoulderL",
                            localPos = new Vector3(0F, 0.11687F, 0.04865F),
                            localAngles = new Vector3(0F, 180F, 180F),
                            localScale = new Vector3(0.1F, 0.1F, 0.05F)
                        },

                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHexMountain"),
                            childName = "ShoulderR",
                            localPos = new Vector3(0F, 0.08477F, -0.05679F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.05F)
                        }
                    }
                }
            });

            // Hex of Rain
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.IncreasedDifficulty,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayIncreasedDifficulty"),
                            childName = "Pelvis",
                            localPos = new Vector3(-0.1465F, -0.05848F, 0.03131F),
                            localAngles = new Vector3(272.2971F, 154.8929F, 143.1396F),
                            localScale = new Vector3(0.075F, 0.075F, 0.075F)
                        }
                    }
                }
            });

            // Hex of Famine
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.LowerHealing,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayLowerHealing"),
							childName = "Pelvis",
                            localPos = new Vector3(-0.13786F, -0.06157F, -0.02057F),
                            localAngles = new Vector3(279.5887F, 71.33141F, 184.7751F),
                            localScale = new Vector3(0.075F, 0.065F, 0.075F)
                        }
                    }
                }
            });

            // Hex of Patience
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.OutOfTPRadius,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayOutOfTPRadius"),
							childName = "Head",
                            localPos = new Vector3(0.03037F, 0.12806F, 0.03625F),
                            localAngles = new Vector3(20.14361F, 214.1312F, 13.1394F),
                            localScale = new Vector3(0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            // Hex of Misfortune
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.RandomDebuffOnInteract,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRandomDebuffOnInteract"),
							childName = "HandR",
                            localPos = new Vector3(-0.00011F, 0.06128F, -0.01594F),
                            localAngles = new Vector3(355.3052F, 15.50465F, 0F),
                            localScale = new Vector3(0.1F, 0.1F, 0.05F)
                        }
                    }
                }
            });

            // Hex of Loss
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.RoamingItemDisable,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayRoamingItemDisable"),
							childName = "Head",
                            localPos = new Vector3(-0.02909F, 0.09546F, 0.03612F),
                            localAngles = new Vector3(0F, 160.7602F, 0F),
                            localScale = new Vector3(-0.05F, 0.05F, 0.05F)
                        }
                    }
                }
            });

            // Hex of Acceleration
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.SlipperyGround,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySlipperyGround"),
                            childName = "FootR",
                            localPos = new Vector3(-0.03872F, 0.08104F, -0.00258F),
                            localAngles = new Vector3(52.33519F, 268.3145F, 101.2297F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        },

                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySlipperyGround"),
                            childName = "FootL",
                            localPos = new Vector3(0.03704F, 0.06675F, -0.01994F),
                            localAngles = new Vector3(51.69969F, 53.24987F, 77.20434F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Hex of Leaping
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.WeakAssHamstring,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWeakAssHamstring"),
                            childName = "HipR",
                            localPos = new Vector3(-0.03512F, 0.18756F, 0.06791F),
                            localAngles = new Vector3(350.929F, 0F, 0F),
                            localScale = new Vector3(0.1F, 0.25F, 0.1F)
                        },

                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWeakAssHamstring"), // TEMP
                            childName = "HipL",
                            localPos = new Vector3(-0.03512F, 0.18756F, 0.06791F),
                            localAngles = new Vector3(350.929F, 0F, 0F),
                            localScale = new Vector3(0.1F, 0.25F, 0.1F)
                        }
                    }
                }
            });

            // Mycelium Cap
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.MushShot,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMushShot"),
                            childName = "KneeR",
                            localPos = new Vector3(-0.01551F, 0.02425F, -0.05923F),
                            localAngles = new Vector3(296.0798F, 0F, 0F),
                            localScale = new Vector3(0.025F, 0.025F, 0.025F)
                        },

                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMushShot"),
                            childName = "KneeL",
                            localPos = new Vector3(-0.01385F, 0.02265F, 0.07038F),
                            localAngles = new Vector3(86.55843F, 180F, 180F),
                            localScale = new Vector3(0.025F, 0.025F, 0.025F)
                        }
                    }
                }
            });

            // Whispering Fragment
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.WispOnKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayWispOnKill"), // HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // Totem of Sacrifice
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Equipment.SpawnAltar,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplaySpawnAltar"), // HIDDEN
                            childName = "Pelvis",
                            localPos = new Vector3(0F, 0F, 0F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.01F, 0.01F, 0.01F)
                        }
                    }
                }
            });

            // N'kuhana's Rebirth
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Elites.Death.eliteEquipmentDef,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayEliteDeath"),
                            childName = "Head",
                            localPos = new Vector3(-0.00001F, 0.11784F, -0.02698F),
                            localAngles = new Vector3(0F, 0F, 0F),
                            localScale = new Vector3(0.2F, 0.2F, 0.2F)
                        }
                    }
                }
            });

            // Hex of Mimicry
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.Mimicry,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayMimicry"),
							childName = "HipL",
                            localPos = new Vector3(-0.07667F, 0.13654F, 0.01713F),
                            localAngles = new Vector3(7.0253F, 263.7889F, 258.8107F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Hex of Ossification
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.BarrierEnemiesOnKill,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayBarrierEnemiesOnKill"),
							childName = "HipR",
                            localPos = new Vector3(-0.06441F, 0.05158F, 0F),
                            localAngles = new Vector3(18.34185F, 270F, 180F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });

            // Hex of Haunting
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.HexHaunting,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayHexHaunting"),
							childName = "HandL",
                            localPos = new Vector3(0.00063F, 0.05729F, 0.02076F),
                            localAngles = new Vector3(0F, 346.4554F, 180F),
                            localScale = new Vector3(0.1F, 0.1F, 0.05F)
                        }
                    }
                }
            });

            // Hex of Greed
            itemDisplayRules.Add(new ItemDisplayRuleSet.KeyAssetRuleGroup
            {
                keyAsset = DLC4Content.Items.ShareItemsWithEnemies,
                displayRuleGroup = new DisplayRuleGroup
                {
                    rules = new ItemDisplayRule[]
                    {
                        new ItemDisplayRule
                        {
                            ruleType = ItemDisplayRuleType.ParentedPrefab,
                            followerPrefabAddress = ItemDisplays.LoadDisplayAddress("DisplayShareItemsWithEnemies"),
							childName = "FrontCloakRoot",
                            localPos = new Vector3(0F, -0.04505F, 0.03235F),
                            localAngles = new Vector3(34.9156F, 180F, 180F),
                            localScale = new Vector3(0.1F, 0.1F, 0.1F)
                        }
                    }
                }
            });
            #endregion
        }
    }
}