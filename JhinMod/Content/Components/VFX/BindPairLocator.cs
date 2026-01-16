using System;
using UnityEngine;
using System.Collections.Generic;

namespace JhinMod.Content.Components
{
    /// <summary>
    /// Component that allows binding multiple transforms, instead of just one
    /// </summary>
    [RequireComponent(typeof(ChildLocator))]
    public class BindPairLocator : MonoBehaviour
    {
        [Serializable]
        public class BindPair
        {
            public string selfLocatorString;
            public string targetLocatorString;
            public Transform selfTransform;
            public Transform targetTransform;
        }

        public GameObject target;

        [SerializeField]
        public List<BindPair> bindPairs = new List<BindPair>();

        public bool enableAutoBinding = false;
        public List<BindPair> autoBindPairs = new List<BindPair>();

        public void AssignStringsToTransforms()
        {
            // Bind pairs to respective bones or attachments
            foreach (var pair in this.bindPairs)
            {
                Transform child1 = null;
                Transform child2 = null;

                var selfComp = this.gameObject.GetComponent<ChildLocator>();
                if (selfComp)
                {
                    child1 = selfComp.FindChild(pair.selfLocatorString);
                }

                ChildLocator tarComp = target.GetComponentInChildren<ChildLocator>();
                if (tarComp)
                {
                    child2 = tarComp.FindChild(pair.targetLocatorString);
                }

                if (child1 != null)
                {
                    pair.selfTransform = child1;
                }
                if (child2 != null)
                {
                    pair.targetTransform = child2;
                }
            }
        }

        public BindPair CreateBindPair(string selfLocatorString, string targetLocatorString)
        {
            return new BindPair { selfLocatorString = selfLocatorString, targetLocatorString = targetLocatorString };
        }

        public void AddBindPair(string selfLocatorString, string targetLocatorString)
        {
            var newBindPair = CreateBindPair(selfLocatorString, targetLocatorString);
            this.bindPairs.Add( newBindPair );
        }

        public void AddBindPair(string locatorString)
        {
            var newBindPair = CreateBindPair(locatorString, locatorString);
            this.bindPairs.Add(newBindPair);
        }

        public void AddBindPairs( string[] locatorStrings)
        {
            foreach (var locatorString in locatorStrings)
            {
                var newBindPair = CreateBindPair(locatorString, locatorString);
                this.bindPairs.Add(newBindPair);
            }
        }

        public void BindPairs()
        {
            this.AssignStringsToTransforms();
            // Bind pairs to respective bones or attachments
            foreach (var pair in this.bindPairs)
            {
                if ( pair.selfTransform != null && pair.targetTransform != null )
                {
                    pair.selfTransform.SetParent(pair.targetTransform);
                    pair.selfTransform.position = pair.targetTransform.position;
                    pair.selfTransform.rotation = pair.targetTransform.rotation;
                    pair.selfTransform.localScale = pair.targetTransform.localScale;
                }
            }
            if ( enableAutoBinding )
            {
                ChildLocator selfComp = gameObject.GetComponent<ChildLocator>();
                ChildLocator tarComp = target.GetComponentInChildren<ChildLocator>();

                var selfArmature = selfComp.FindChild("ArmatureRoot");
                var targetArmature = tarComp.FindChild("ArmatureRoot");

                if ( selfArmature && targetArmature )
                {
                    var targetBones = new Dictionary<string, Transform>();
                    foreach (Transform bone in targetArmature.GetComponentsInChildren<Transform>())
                    {
                        targetBones.TryAdd(bone.name, bone);
                    }

                    var selfBones = selfArmature.GetComponentsInChildren<Transform>();
                    foreach (Transform bone in selfBones)
                    {
                        foreach ( BindPair bindPair in bindPairs )
                        {
                            if (bindPair.selfTransform.name == bone.name) continue;
                        }

                        Transform targetBone;
                        if ( !targetBones.TryGetValue(bone.name, out targetBone) )
                        {
                            continue;
                        }

                        bone.SetParent(targetBone);
                        bone.position = targetBone.position;
                        bone.rotation = targetBone.rotation;
                        bone.localScale = targetBone.localScale;
                    }
                }
            }
        }
    }
}

