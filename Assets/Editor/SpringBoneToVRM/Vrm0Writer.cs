#if UNIVRM_PRESENT
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using VRM;

namespace SpringBoneToVRM
{
    // VRM 0.x: one VRMSpringBone per chain on a "secondary" child. VRMSpringBone settings are per spring, so chain
    // parameters are averaged. VRM 0.x colliders are spheres only: capsules become a row of spheres, planes are skipped.
    public static class Vrm0Writer
    {
        public const string HolderName = "secondary";

        public static bool HasTarget(GameObject root) => root.GetComponentsInChildren<VRMSpringBone>(true).Length > 0;

        public static void Write(GameObject root, LegacySpringSetup setup, List<string> log)
        {
            Transform holder = root.transform.Find(HolderName);
            if (holder == null)
            {
                var go = new GameObject(HolderName);
                Undo.RegisterCreatedObjectUndo(go, "Create " + HolderName);
                go.transform.SetParent(root.transform, false);
                holder = go.transform;
            }

            var groups = new Dictionary<Transform, VRMSpringBoneColliderGroup>();
            var spheres = new Dictionary<Transform, List<VRMSpringBoneColliderGroup.SphereCollider>>();
            int skippedPlanes = 0;
            foreach (LegacyCollider c in setup.colliders)
            {
                if (!spheres.TryGetValue(c.transform, out var list)) spheres[c.transform] = list = new List<VRMSpringBoneColliderGroup.SphereCollider>();
                switch (c.shape)
                {
                    case ColliderShape.Sphere:
                        list.Add(new VRMSpringBoneColliderGroup.SphereCollider { Offset = Vector3.zero, Radius = c.radius });
                        break;
                    case ColliderShape.Capsule:
                        // Spheres spaced at most one radius apart along local +Y keep the gaps shallower than ~13% of the radius.
                        int n = Mathf.Max(2, Mathf.CeilToInt(c.height / Mathf.Max(c.radius, 1e-4f)) + 1);
                        for (int i = 0; i < n; i++)
                            list.Add(new VRMSpringBoneColliderGroup.SphereCollider { Offset = new Vector3(0f, c.height * i / (n - 1), 0f), Radius = c.radius });
                        break;
                    case ColliderShape.Plane:
                        skippedPlanes++;
                        break;
                }
            }
            foreach (var kv in spheres.Where(kv => kv.Value.Count > 0))
            {
                var group = Undo.AddComponent<VRMSpringBoneColliderGroup>(kv.Key.gameObject);
                group.Colliders = kv.Value.ToArray();
                groups[kv.Key] = group;
            }
            if (skippedPlanes > 0) log.Add($"VRM0: {skippedPlanes} panel collider(s) skipped (VRM 0.x has spheres only)");

            foreach (List<LegacyJoint> chain in setup.chains)
            {
                var spring = Undo.AddComponent<VRMSpringBone>(holder.gameObject);
                spring.m_comment = chain[0].bone.name;
                spring.RootBones = new List<Transform> { chain[0].bone };
                spring.m_stiffnessForce = chain.Average(j => j.stiffness);
                spring.m_dragForce = chain.Average(j => j.drag);
                spring.m_hitRadius = chain.Average(j => j.radius);
                Vector3 g = chain.Aggregate(Vector3.zero, (s, j) => s + j.gravityDir * j.gravityPower) / chain.Count;
                spring.m_gravityPower = g.magnitude;
                spring.m_gravityDir = g.sqrMagnitude > 1e-12f ? g.normalized : Vector3.down;
                spring.ColliderGroups = chain.SelectMany(j => j.colliders).Select(c => c.transform).Distinct()
                    .Where(groups.ContainsKey).Select(t => groups[t]).ToArray();

                // VRMSpringBone simulates every descendant of the root; report bones the legacy setup left static.
                var legacyBones = new HashSet<Transform>(chain.Select(j => j.bone));
                int extra = chain[0].bone.GetComponentsInChildren<Transform>(true).Count(t => !legacyBones.Contains(t) && t.childCount > 0);
                if (extra > 0) log.Add($"VRM0: '{chain[0].bone.name}' also simulates {extra} descendant bone(s) that were static in the legacy setup");
                float spread = chain.Max(j => j.stiffness) - chain.Min(j => j.stiffness);
                if (spread > 1e-3f) log.Add($"VRM0: '{chain[0].bone.name}' stiffness varied per bone ({chain.Min(j => j.stiffness):F3}..{chain.Max(j => j.stiffness):F3}), averaged");
            }
            log.Add($"VRM0: {setup.chains.Count} VRMSpringBone, {groups.Count} collider groups");
        }
    }
}
#endif
