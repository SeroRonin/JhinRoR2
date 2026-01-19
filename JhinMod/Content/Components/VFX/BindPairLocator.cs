using System;
using UnityEngine;
using System.Collections.Generic;

namespace JhinMod.Content.Components
{
    /// <summary>
    /// Allows binding multiple transforms, instead of just one.
    /// Used to get around the limitation of the skinDef system only allowing mesh and material swapss
    /// </summary>
    [RequireComponent(typeof(ChildLocator))]
    public class BindPairLocator : MonoBehaviour
    {
        // Serializable is needed for BindPairs to be created during Asset assignment
        [Serializable]
        public class BindPair
        {
            public string selfLocatorString;
            public string targetLocatorString;
            public Transform selfTransform;
            public Transform targetTransform;
        }

        public GameObject target;

        public List<BindPair> manualBindPairs = new List<BindPair>();

        /// <summary>
        /// If enabled, BindPairs() will automatically search for matching Transform names between the "armatures" of self and target object
        /// </summary>
        public bool enableAutoBinding = false;
        public List<BindPair> autoBindPairs = new List<BindPair>();

        /// <summary>
        /// List of all objects that form the bound object, used to reference parts or the object as a whole after it has been reparented
        /// </summary>
        public List<GameObject> allObjects = new List<GameObject>();

        public void AssignStringsToTransforms()
        {
            foreach (var pair in manualBindPairs)
            {
                var selfComp = gameObject.GetComponent<ChildLocator>();
                if (selfComp)
                {
                    selfComp.TryFindChild(pair.selfLocatorString, out pair.selfTransform);
                }

                ChildLocator tarComp = target.GetComponentInChildren<ChildLocator>();
                if (tarComp)
                {
                    tarComp.TryFindChild(pair.targetLocatorString, out pair.targetTransform);
                }

                if (!pair.selfTransform || !pair.targetTransform)
                {
                    var selfTransformErrStr = pair.selfTransform ? "" : $" [self: {pair.selfLocatorString} NULL]";
                    var tarTransformErrStr = pair.targetTransform ? "" : $" [target: {pair.targetLocatorString} NULL]";
                    Debug.LogError($"BindPair Transform not found!" + selfTransformErrStr + tarTransformErrStr);
                }
            }
        }

        public BindPair CreateBindPair(string selfLocatorString, string targetLocatorString)
        {
            return new BindPair { selfLocatorString = selfLocatorString, targetLocatorString = targetLocatorString };
        }

        public void AddBindPair(string selfLocatorString, string targetLocatorString)
        {
            foreach ( BindPair bindPair in manualBindPairs)
            {
                if (selfLocatorString == bindPair.selfLocatorString) return;
            }
            var newBindPair = CreateBindPair(selfLocatorString, targetLocatorString);
            manualBindPairs.Add( newBindPair );
        }

        public void BindPairs()
        {
            this.AssignStringsToTransforms();

            ChildLocator selfComp = gameObject.GetComponent<ChildLocator>();
            var selfArmature = selfComp.FindChild("ArmatureRoot");

            if ( selfArmature )
            {
                foreach (var modelFXobj in selfArmature.parent.GetComponentsInChildren<Transform>())
                {
                    allObjects.Add(modelFXobj.gameObject);
                }
            }

            // Bind pairs to respective bones or attachments
            foreach (var pair in manualBindPairs)
            {
                if ( pair.selfTransform && pair.targetTransform )
                {
                    pair.selfTransform.SetParent(pair.targetTransform);
                    pair.selfTransform.position = pair.targetTransform.position;
                    pair.selfTransform.rotation = pair.targetTransform.rotation;
                    pair.selfTransform.localScale = pair.targetTransform.localScale;
                }
            }
            if ( enableAutoBinding )
            {
                ChildLocator tarComp = target.GetComponentInChildren<ChildLocator>();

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
                        foreach ( BindPair bindPair in manualBindPairs )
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

