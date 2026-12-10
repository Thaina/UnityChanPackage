using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SpringBoneToVRM
{
    // Saves a prefab's legacy spring bones as a bone-name SpringBoneSetupAsset, for skeletons that are rebuilt (UMA).
    public static class SpringBoneSetupExtractor
    {
        [MenuItem("Tools/Spring Bones/Extract Setup Asset From Selected Prefab")]
        static void Menu()
        {
            var log = new List<string>();
            foreach (Object o in Selection.objects)
            {
                string path = AssetDatabase.GetAssetPath(o);
                if (!path.EndsWith(".prefab")) { log.Add(o.name + ": select a prefab asset"); continue; }
                string outPath = Path.ChangeExtension(path, null) + "_SpringBones.asset";
                Extract(AssetDatabase.LoadAssetAtPath<GameObject>(path), outPath, log);
            }
            Debug.Log(string.Join("\n", log));
        }

        public static SpringBoneSetupAsset Extract(GameObject prefab, string outPath, List<string> log, System.Func<string, string> rename = null)
        {
            rename = rename ?? (n => n);
            LegacySpringSetup setup = LegacySpringSetup.Read(prefab);
            if (setup.IsEmpty) { log.Add(prefab.name + ": no legacy spring bones"); return null; }

            var asset = AssetDatabase.LoadAssetAtPath<SpringBoneSetupAsset>(outPath);
            bool created = asset == null;
            if (created) asset = ScriptableObject.CreateInstance<SpringBoneSetupAsset>();
            asset.chains.Clear();
            asset.colliders.Clear();

            var colliderIndex = new Dictionary<LegacyCollider, int>();
            foreach (LegacyCollider c in setup.colliders)
            {
                colliderIndex[c] = asset.colliders.Count;
                asset.colliders.Add(new SpringBoneSetupAsset.Collider
                {
                    bone = rename(c.transform.name), shape = c.shape, radius = c.radius, height = c.height, normal = c.normal,
                });
            }
            foreach (List<LegacyJoint> chain in setup.chains)
            {
                LegacyJoint last = chain[chain.Count - 1];
                var ch = new SpringBoneSetupAsset.Chain
                {
                    name = rename(chain[0].bone.name),
                    tailBone = last.bone.childCount == 1 ? rename(last.bone.GetChild(0).name) : "",
                    tailLocalPosition = last.bone.InverseTransformPoint(LegacySpringSetup.LegacyTailPosition(last.bone)),
                    colliders = chain.SelectMany(j => j.colliders).Distinct().Select(c => colliderIndex[c]).OrderBy(i => i).ToList(),
                };
                foreach (LegacyJoint j in chain)
                    ch.joints.Add(new SpringBoneSetupAsset.Joint
                    {
                        bone = rename(j.bone.name), stiffness = j.stiffness, drag = j.drag,
                        gravityPower = j.gravityPower, gravityDir = j.gravityDir, radius = j.radius,
                    });
                asset.chains.Add(ch);
            }

            if (created) AssetDatabase.CreateAsset(asset, outPath);
            else EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
            log.Add($"{prefab.name}: {asset.chains.Count} chains, {asset.chains.Sum(c => c.joints.Count)} joints, {asset.colliders.Count} colliders -> {outPath}");
            log.AddRange(setup.notes.Distinct().Select(n => "  note: " + n));
            return asset;
        }
    }
}
