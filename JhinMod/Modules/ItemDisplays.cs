using RoR2;
using System;
using System.Collections.Generic;
using UnityEngine;
using RoR2BepInExPack.GameAssetPathsBetter;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using BepInEx.Logging;

namespace JhinMod.Modules
{
    internal static class ItemDisplays
    {
        private static Dictionary<string, GameObject> itemDisplayPrefabs = new Dictionary<string, GameObject>();
        private static Dictionary<string, AssetReferenceGameObject> itemDisplayPrefabAddresses = new Dictionary<string, AssetReferenceGameObject>();
        internal static void PopulateDisplays()
        {
            PopulateFromBody(RoR2_Base_Commando.CommandoBody_prefab);

            PopulateCustomLightningArm();
        }

        private static void PopulateFromBody(string bodyGUID)
        {
            ItemDisplayRuleSet itemDisplayRuleSet = Addressables.LoadAssetAsync<GameObject>(new AssetReferenceGameObject(bodyGUID)).WaitForCompletion().GetComponent<ModelLocator>().modelTransform.GetComponent<CharacterModel>().itemDisplayRuleSet;

            ItemDisplayRuleSet.KeyAssetRuleGroup[] item = itemDisplayRuleSet.keyAssetRuleGroups;

            for (int i = 0; i < item.Length; i++)
            {
                ItemDisplayRule[] rules = item[i].displayRuleGroup.rules;
                string key = item[i].keyAsset.name;
                for (int j = 0; j < rules.Length; j++)
                {
                    if (rules[j].ruleType == ItemDisplayRuleType.ParentedPrefab)
                    {
                        var GO = rules[j].followerPrefabAddress.IsValid() ? rules[j].followerPrefabAddress.OperationHandle.Result as GameObject : rules[j].followerPrefabAddress.LoadAssetAsync<GameObject>().WaitForCompletion();
                        if (GO != null && !itemDisplayPrefabAddresses.ContainsKey(GO.name.ToLowerInvariant()) )
                        {
                            itemDisplayPrefabAddresses[GO.name.ToLowerInvariant()] = rules[j].followerPrefabAddress;
                        }
                    }
                }
            }
        }

        private static void PopulateCustomLightningArm()
        {
            GameObject display = Addressables.LoadAssetAsync<GameObject>(new AssetReferenceGameObject(RoR2_Base_Lightning.DisplayLightningArmRight_prefab)).WaitForCompletion();

            LimbMatcher limbMatcher = display.GetComponent<LimbMatcher>();

            limbMatcher.limbPairs[0].targetChildLimb = "ShoulderRLightning";
            limbMatcher.limbPairs[1].targetChildLimb = "ElbowR";
            limbMatcher.limbPairs[2].targetChildLimb = "HandR";

            itemDisplayPrefabs["displaylightningarmcustom"] = display;
        }

        public static GameObject LoadDisplay(string name) {

            if (itemDisplayPrefabs.ContainsKey(name.ToLowerInvariant())) {

                if (itemDisplayPrefabs[name.ToLowerInvariant()]) {

                    GameObject display = itemDisplayPrefabs[name.ToLowerInvariant()];

                    return display;
                }
            }
            Log.Error("item display " + name + " returned null");
            return null;
        }

        public static AssetReferenceGameObject LoadDisplayAddress(string name)
        {

            if ( itemDisplayPrefabAddresses.ContainsKey(name.ToLowerInvariant() ) )
            {
                if ( itemDisplayPrefabAddresses[name.ToLowerInvariant()] != null )
                {

                    AssetReferenceGameObject display = itemDisplayPrefabAddresses[name.ToLowerInvariant()];
                    return display;
                }
            }
            Log.Error("item display address" + name + " returned null");
            return null;
        }
    }
}