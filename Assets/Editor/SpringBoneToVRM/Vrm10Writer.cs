#if VRM10_PRESENT
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UniHumanoid;
using UnityEditor;
using UnityEngine;
using UniVRM10;

namespace SpringBoneToVRM
{
    // VRM 1.0: per-joint parameters, native sphere/capsule/plane colliders. Vrm10Instance runs the springs and requires
    // a Humanoid with a Head bone and a VRM10Object, so those are created when missing.
    public static class Vrm10Writer
    {
        public const string ObjectFolder = "Assets/VRM10Objects";

        public static bool HasTarget(GameObject root) => root.GetComponentsInChildren<VRM10SpringBoneJoint>(true).Length > 0;

        public static bool CanWrite(GameObject root, out string reason)
        {
            var animator = root.GetComponent<Animator>();
            if (root.GetComponent<Humanoid>() == null && (animator == null || animator.avatar == null || !animator.avatar.isHuman))
            {
                reason = "VRM 1.0 needs a humanoid Animator avatar (Vrm10Instance requires a Humanoid with a Head bone)";
                return false;
            }
            reason = null;
            return true;
        }

        public static void Write(GameObject root, LegacySpringSetup setup, string assetName, List<string> log)
        {
            Vrm10Instance instance = EnsureInstance(root, assetName, log);

            var colliderByLegacy = new Dictionary<LegacyCollider, VRM10SpringBoneCollider>();
            foreach (LegacyCollider c in setup.colliders)
            {
                var col = Undo.AddComponent<VRM10SpringBoneCollider>(c.transform.gameObject);
                col.Offset = Vector3.zero;
                col.Radius = c.radius;
                switch (c.shape)
                {
                    case ColliderShape.Sphere: col.ColliderType = VRM10SpringBoneColliderTypes.Sphere; break;
                    case ColliderShape.Capsule:
                        col.ColliderType = VRM10SpringBoneColliderTypes.Capsule;
                        col.Tail = new Vector3(0f, c.height, 0f);
                        break;
                    case ColliderShape.Plane:
                        col.ColliderType = VRM10SpringBoneColliderTypes.Plane;
                        col.Normal = c.normal;
                        break;
                }
                colliderByLegacy[c] = col;
            }
            int planes = setup.colliders.Count(c => c.shape == ColliderShape.Plane);
            if (planes > 0) log.Add($"VRM10: {planes} panel collider(s) became infinite planes (legacy panels were finite)");

            // One collider group per distinct set of colliders used by a chain; chains with the same set share it.
            var groupBySet = new Dictionary<string, VRM10SpringBoneColliderGroup>();
            Undo.RecordObject(instance, "Spring bones");
            instance.SpringBone.Springs.Clear();
            instance.SpringBone.ColliderGroups.Clear();

            foreach (List<LegacyJoint> chain in setup.chains)
            {
                var spring = new Vrm10InstanceSpringBone.Spring(chain[0].bone.name);
                foreach (LegacyJoint j in chain) spring.Joints.Add(AddJoint(j.bone, j));

                // VRM 1.0 needs a tail joint after the last simulated bone; its parameters are not used for simulation.
                LegacyJoint last = chain[chain.Count - 1];
                Transform tail = TailOf(last.bone, log);
                spring.Joints.Add(AddJoint(tail, last));

                var used = chain.SelectMany(j => j.colliders).Distinct().Where(colliderByLegacy.ContainsKey).ToList();
                if (used.Count > 0)
                {
                    string key = string.Join("|", used.Select(c => setup.colliders.IndexOf(c)).OrderBy(i => i));
                    if (!groupBySet.TryGetValue(key, out var group))
                    {
                        group = Undo.AddComponent<VRM10SpringBoneColliderGroup>(root);
                        group.Name = chain[0].bone.name;
                        group.Colliders = used.Select(c => colliderByLegacy[c]).ToList();
                        groupBySet[key] = group;
                        instance.SpringBone.ColliderGroups.Add(group);
                    }
                    spring.ColliderGroups.Add(group);
                }
                instance.SpringBone.Springs.Add(spring);
            }
            EditorUtility.SetDirty(instance);
            log.Add($"VRM10: {setup.chains.Count} springs, {setup.chains.Sum(c => c.Count + 1)} joints, {colliderByLegacy.Count} colliders, {groupBySet.Count} collider groups");
        }

        static VRM10SpringBoneJoint AddJoint(Transform t, LegacyJoint p)
        {
            var joint = t.GetComponent<VRM10SpringBoneJoint>();
            if (joint == null) joint = Undo.AddComponent<VRM10SpringBoneJoint>(t.gameObject);
            joint.m_stiffnessForce = p.stiffness;
            joint.m_dragForce = p.drag;
            joint.m_gravityPower = p.gravityPower;
            joint.m_gravityDir = p.gravityDir;
            joint.m_jointRadius = p.radius;
            return joint;
        }

        // The legacy tail: the only child, else a new end bone placed where the legacy solver put the tail.
        static Transform TailOf(Transform bone, List<string> log)
        {
            if (bone.childCount == 1) return bone.GetChild(0);
            string name = bone.name + "_end";
            Transform existing = bone.Find(name);
            if (existing != null) return existing;
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Create tail");
            go.transform.SetParent(bone, false);
            go.transform.position = LegacySpringSetup.LegacyTailPosition(bone);
            log.Add($"VRM10: created tail '{name}' ({(bone.childCount - 1 == 0 ? "leaf bone" : "bone had several children")})");
            return go.transform;
        }

        static Vrm10Instance EnsureInstance(GameObject root, string assetName, List<string> log)
        {
            var humanoid = root.GetComponent<Humanoid>();
            if (humanoid == null)
            {
                humanoid = Undo.AddComponent<Humanoid>(root);
                humanoid.AssignBonesFromAnimator();
                log.Add("VRM10: added Humanoid from the Animator avatar");
            }
            var instance = root.GetComponent<Vrm10Instance>();
            if (instance == null)
            {
                instance = Undo.AddComponent<Vrm10Instance>(root);
                log.Add("VRM10: added Vrm10Instance");
            }
            if (instance.Vrm == null)
            {
                if (!AssetDatabase.IsValidFolder(ObjectFolder)) AssetDatabase.CreateFolder("Assets", Path.GetFileName(ObjectFolder));
                string path = $"{ObjectFolder}/{assetName}.asset";
                var vrm = AssetDatabase.LoadAssetAtPath<VRM10Object>(path);
                if (vrm == null)
                {
                    vrm = ScriptableObject.CreateInstance<VRM10Object>();
                    vrm.Meta.Name = assetName;
                    vrm.Meta.Version = "1.0";
                    vrm.Meta.Authors = new List<string> { "migrated from legacy SpringBone" };
                    AssetDatabase.CreateAsset(vrm, path);
                    log.Add("VRM10: created " + path);
                }
                instance.Vrm = vrm;
            }
            return instance;
        }
    }
}
#endif
