using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpringBoneToVRM
{
    public enum SpringTarget { Vrm0, Vrm10 }

    // Builds VRM spring bone components on a hierarchy from SpringBoneSetupAssets, resolving bones by name.
    // Everything it creates is tagged with a GeneratedSpringBone marker so it can be removed and rebuilt.
    public static class SpringBoneSetupApplier
    {
        public const string Vrm0HolderName = "secondary";

        public static Dictionary<string, Transform> IndexBones(Transform root)
        {
            var map = new Dictionary<string, Transform>();
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (!map.ContainsKey(t.name)) map[t.name] = t;
            return map;
        }

        public static void Clear(GameObject root)
        {
            foreach (var m in root.GetComponentsInChildren<GeneratedSpringBone>(true))
            {
                if (m == null) continue;
                foreach (Component c in m.created) if (c != null) Destroy(c);
                if (m.createdObject) Destroy(m.gameObject);
                else Destroy(m);
            }
#if VRM10_PRESENT
            var instance = root.GetComponent<UniVRM10.Vrm10Instance>();
            if (instance != null && instance.TryGetComponent<GeneratedSpringBone>(out _) == false)
            {
                instance.SpringBone.Springs.Clear();
                instance.SpringBone.ColliderGroups.Clear();
            }
#endif
        }

        static void Destroy(Object o)
        {
            if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o);
        }

        static GeneratedSpringBone Marker(GameObject go)
        {
            var m = go.GetComponent<GeneratedSpringBone>();
            if (m == null) m = go.AddComponent<GeneratedSpringBone>();
            return m;
        }

        static T Add<T>(GameObject go) where T : Component
        {
            var c = go.AddComponent<T>();
            Marker(go).created.Add(c);
            return c;
        }

        static Transform Resolve(Dictionary<string, Transform> bones, string name, List<string> missing)
        {
            if (!string.IsNullOrEmpty(name) && bones.TryGetValue(name, out var t)) return t;
            missing.Add(name);
            return null;
        }

        // Returns the bone names that could not be found (the skeleton does not contain that slot's bones).
        public static List<string> Apply(GameObject root, IEnumerable<SpringBoneSetupAsset> setups, SpringTarget target, VrmRuntimeContext context = null)
        {
            var missing = new List<string>();
            var bones = IndexBones(root.transform);
            switch (target)
            {
#if UNIVRM_PRESENT
                case SpringTarget.Vrm0: ApplyVrm0(root, setups, bones, missing); break;
#endif
#if VRM10_PRESENT
                case SpringTarget.Vrm10: ApplyVrm10(root, setups, bones, missing, context); break;
#endif
                default: Debug.LogWarning($"{target} package is not installed"); break;
            }
            return missing;
        }

#if UNIVRM_PRESENT
        static void ApplyVrm0(GameObject root, IEnumerable<SpringBoneSetupAsset> setups, Dictionary<string, Transform> bones, List<string> missing)
        {
            Transform holder = root.transform.Find(Vrm0HolderName);
            if (holder == null)
            {
                holder = new GameObject(Vrm0HolderName).transform;
                holder.SetParent(root.transform, false);
                Marker(holder.gameObject).createdObject = true;
            }

            foreach (SpringBoneSetupAsset setup in setups.Where(s => s != null))
            {
                var groups = new Dictionary<int, VRM.VRMSpringBoneColliderGroup>();
                var byBone = setup.colliders.Select((c, i) => (c, i)).GroupBy(x => x.c.bone);
                foreach (var g in byBone)
                {
                    Transform t = Resolve(bones, g.Key, missing);
                    if (t == null) continue;
                    var spheres = new List<VRM.VRMSpringBoneColliderGroup.SphereCollider>();
                    foreach (var (c, _) in g) spheres.AddRange(ToSpheres(c));
                    if (spheres.Count == 0) continue;
                    var group = Add<VRM.VRMSpringBoneColliderGroup>(t.gameObject);
                    group.Colliders = spheres.ToArray();
                    foreach (var (_, i) in g) groups[i] = group;
                }

                foreach (SpringBoneSetupAsset.Chain chain in setup.chains)
                {
                    if (chain.joints.Count == 0) continue;
                    Transform first = Resolve(bones, chain.joints[0].bone, missing);
                    if (first == null) continue;
                    var spring = Add<VRM.VRMSpringBone>(holder.gameObject);
                    spring.m_comment = chain.name;
                    spring.RootBones = new List<Transform> { first };
                    spring.m_stiffnessForce = chain.joints.Average(j => j.stiffness);
                    spring.m_dragForce = chain.joints.Average(j => j.drag);
                    spring.m_hitRadius = chain.joints.Average(j => j.radius);
                    Vector3 g = chain.joints.Aggregate(Vector3.zero, (s, j) => s + j.gravityDir.normalized * j.gravityPower) / chain.joints.Count;
                    spring.m_gravityPower = g.magnitude;
                    spring.m_gravityDir = g.sqrMagnitude > 1e-12f ? g.normalized : Vector3.down;
                    spring.ColliderGroups = chain.colliders.Where(groups.ContainsKey).Select(i => groups[i]).Distinct().ToArray();
                }
            }
        }

        // VRM 0.x only has spheres: a capsule becomes spheres spaced at most one radius apart; planes have no equivalent.
        public static IEnumerable<VRM.VRMSpringBoneColliderGroup.SphereCollider> ToSpheres(SpringBoneSetupAsset.Collider c)
        {
            switch (c.shape)
            {
                case ColliderShape.Sphere:
                    yield return new VRM.VRMSpringBoneColliderGroup.SphereCollider { Offset = Vector3.zero, Radius = c.radius };
                    break;
                case ColliderShape.Capsule:
                    int n = Mathf.Max(2, Mathf.CeilToInt(c.height / Mathf.Max(c.radius, 1e-4f)) + 1);
                    for (int i = 0; i < n; i++)
                        yield return new VRM.VRMSpringBoneColliderGroup.SphereCollider { Offset = new Vector3(0f, c.height * i / (n - 1), 0f), Radius = c.radius };
                    break;
            }
        }
#endif

#if VRM10_PRESENT
        static void ApplyVrm10(GameObject root, IEnumerable<SpringBoneSetupAsset> setups, Dictionary<string, Transform> bones, List<string> missing, VrmRuntimeContext context)
        {
            var instance = EnsureVrm10Instance(root, context);
            if (instance == null) { Debug.LogWarning($"{root.name}: VRM 1.0 spring bones need a humanoid Animator avatar"); return; }

            instance.SpringBone.Springs.Clear();
            instance.SpringBone.ColliderGroups.Clear();
            foreach (SpringBoneSetupAsset setup in setups.Where(s => s != null))
            {
                var colliders = new Dictionary<int, UniVRM10.VRM10SpringBoneCollider>();
                for (int i = 0; i < setup.colliders.Count; i++)
                {
                    SpringBoneSetupAsset.Collider c = setup.colliders[i];
                    Transform t = Resolve(bones, c.bone, missing);
                    if (t == null) continue;
                    var col = Add<UniVRM10.VRM10SpringBoneCollider>(t.gameObject);
                    col.Radius = c.radius;
                    col.ColliderType = c.shape == ColliderShape.Capsule ? UniVRM10.VRM10SpringBoneColliderTypes.Capsule
                        : c.shape == ColliderShape.Plane ? UniVRM10.VRM10SpringBoneColliderTypes.Plane
                        : UniVRM10.VRM10SpringBoneColliderTypes.Sphere;
                    col.Tail = new Vector3(0f, c.height, 0f);
                    col.Normal = c.normal;
                    colliders[i] = col;
                }

                var groupBySet = new Dictionary<string, UniVRM10.VRM10SpringBoneColliderGroup>();
                foreach (SpringBoneSetupAsset.Chain chain in setup.chains)
                {
                    var spring = new UniVRM10.Vrm10InstanceSpringBone.Spring(chain.name);
                    foreach (SpringBoneSetupAsset.Joint j in chain.joints)
                    {
                        Transform t = Resolve(bones, j.bone, missing);
                        if (t == null) { spring = null; break; }
                        spring.Joints.Add(Joint(t, j));
                    }
                    if (spring == null || spring.Joints.Count == 0) continue;

                    Transform last = spring.Joints[spring.Joints.Count - 1].transform;
                    Transform tail = !string.IsNullOrEmpty(chain.tailBone) && bones.TryGetValue(chain.tailBone, out var tb) ? tb : null;
                    if (tail == null)
                    {
                        tail = new GameObject(last.name + "_end").transform;
                        tail.SetParent(last, false);
                        tail.localPosition = chain.tailLocalPosition;
                        Marker(tail.gameObject).createdObject = true;
                    }
                    spring.Joints.Add(Joint(tail, chain.joints[chain.joints.Count - 1]));

                    var used = chain.colliders.Where(colliders.ContainsKey).OrderBy(i => i).ToList();
                    if (used.Count > 0)
                    {
                        string key = string.Join("|", used);
                        if (!groupBySet.TryGetValue(key, out var group))
                        {
                            group = Add<UniVRM10.VRM10SpringBoneColliderGroup>(root);
                            group.Name = chain.name;
                            group.Colliders = used.Select(i => colliders[i]).ToList();
                            groupBySet[key] = group;
                            instance.SpringBone.ColliderGroups.Add(group);
                        }
                        spring.ColliderGroups.Add(group);
                    }
                    instance.SpringBone.Springs.Add(spring);
                }
            }

            // EnsureVrm10Instance disposed the runtime; Vrm10Instance recreates it on its next LateUpdate from the new
            // joints and the then-current pose. Creating it here would capture a pose taken mid UMA build.
        }

        static UniVRM10.VRM10SpringBoneJoint Joint(Transform t, SpringBoneSetupAsset.Joint p)
        {
            var joint = Add<UniVRM10.VRM10SpringBoneJoint>(t.gameObject);
            joint.m_stiffnessForce = p.stiffness;
            joint.m_dragForce = p.drag;
            joint.m_gravityPower = p.gravityPower;
            joint.m_gravityDir = p.gravityDir;
            joint.m_jointRadius = p.radius;
            return joint;
        }

        // Vrm10Instance needs a Humanoid (with a Head bone) and a VRM10Object; created in memory when missing.
        static UniVRM10.Vrm10Instance EnsureVrm10Instance(GameObject root, VrmRuntimeContext context)
        {
            var animator = root.GetComponent<Animator>();
            if (animator == null || animator.avatar == null || !animator.avatar.isHuman) return null;

            var humanoid = root.GetComponent<UniHumanoid.Humanoid>();
            if (humanoid == null) humanoid = root.AddComponent<UniHumanoid.Humanoid>();
            if (!humanoid.AssignBonesFromAnimator()) return null;

            var instance = root.GetComponent<UniVRM10.Vrm10Instance>();
            if (instance == null) instance = root.AddComponent<UniVRM10.Vrm10Instance>();
            // Vrm10Instance.Start disables itself without a VRM10Object. An in-memory object is not saved with the scene,
            // so it is lost on reload (entering play mode); it is re-assigned and the instance re-enabled on every apply.
            // Re-enabling is enough: Start only creates the runtime, which LateUpdate also creates on demand.
            if (instance.Vrm == null)
            {
                UniVRM10.VRM10Object vrm = context != null ? context.vrmObject : null;
                if (vrm == null)
                {
                    vrm = ScriptableObject.CreateInstance<UniVRM10.VRM10Object>();
                    vrm.name = root.name + "_VRM10Object";
                    vrm.hideFlags = HideFlags.DontSave;
                    vrm.Meta.Name = root.name;
                    if (context != null) context.vrmObject = vrm;
                }
                instance.Vrm = vrm;
            }
            if (!instance.enabled) instance.enabled = true;
            // The skeleton was rebuilt: drop the runtime so it is recreated against the new bones and pose.
            instance.DisposeRuntime();
            return instance;
        }
#endif
    }

    // Objects owned by the applier's caller, reused across rebuilds instead of leaking.
    public class VrmRuntimeContext
    {
#if VRM10_PRESENT
        public UniVRM10.VRM10Object vrmObject;
#endif
    }
}
