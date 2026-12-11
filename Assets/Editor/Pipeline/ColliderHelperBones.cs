using System.Collections.Generic;
using System.Linq;
using SpringBoneToVRM;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Collider transforms that exist only in a prefab (Locator_*, head_collider*), copied into a rig copy as leaf bones.
    // A slot that lists them (unweighted) puts them in the UMA skeleton, so VRM colliders sit on real bones and follow DNA.
    public static class ColliderHelperBones
    {
        // Copies the colliders of setupPath whose bone the rig lacks, under their original parent, with the original local pose.
        public static List<Transform> Add(GameObject rig, string setupPath, string originalName, List<string> log)
        {
            var added = new List<Transform>();
            var setup = AssetDatabase.LoadAssetAtPath<SpringBoneSetupAsset>(setupPath);
            GameObject original = string.IsNullOrEmpty(originalName) ? null : GameObject.Find(originalName);
            if (setup == null || original == null) return added;

            var rigBones = SpringBoneSetupApplier.IndexBones(rig.transform);
            var origBones = SpringBoneSetupApplier.IndexBones(original.transform);
            foreach (string name in setup.colliders.Select(c => c.bone).Distinct())
            {
                if (rigBones.ContainsKey(name)) continue;
                if (!origBones.TryGetValue(name, out Transform src) || src.parent == null || !rigBones.TryGetValue(src.parent.name, out Transform parent))
                {
                    log.Add("WARNING: collider bone " + name + " has no parent in the rig, not added");
                    continue;
                }
                var t = new GameObject(name).transform;
                t.SetParent(parent, false);
                t.localPosition = src.localPosition;
                t.localRotation = src.localRotation;
                t.localScale = src.localScale;
                rigBones[name] = t;
                added.Add(t);
            }
            if (added.Count > 0) log.Add("collider helper bones: " + string.Join(", ", added.Select(t => t.parent.name + "/" + t.name)));
            return added;
        }
    }
}
