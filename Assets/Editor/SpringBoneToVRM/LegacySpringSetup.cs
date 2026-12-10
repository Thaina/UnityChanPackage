using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpringBoneToVRM
{
    // A legacy collider, in the collider transform's local space.
    public class LegacyCollider
    {
        public Component source;
        public Transform transform;
        public ColliderShape shape;
        public float radius;
        public float height;      // capsule: along local +Y
        public Vector3 normal;    // plane: local
    }

    // One legacy spring bone with parameters already converted to VRM units (per-step displacement equality).
    public class LegacyJoint
    {
        public Transform bone;
        public float stiffness;
        public float drag;
        public float gravityPower;
        public Vector3 gravityDir;
        public float radius;
        public List<LegacyCollider> colliders = new List<LegacyCollider>();
    }

    // Everything read from one object hierarchy: joints grouped into chains (root first, ordered along the hierarchy).
    public class LegacySpringSetup
    {
        public readonly List<List<LegacyJoint>> chains = new List<List<LegacyJoint>>();
        public readonly List<LegacyCollider> colliders = new List<LegacyCollider>();
        public readonly List<Component> legacyComponents = new List<Component>();
        public readonly List<string> notes = new List<string>();

        // Legacy solvers without a fixed time step move a constant distance per rendered frame.
        public const float FrameDependentFps = 60f;

        public bool IsEmpty => chains.Count == 0;

        public static LegacySpringSetup Read(GameObject root)
        {
            var setup = new LegacySpringSetup();
            var joints = new Dictionary<Transform, LegacyJoint>();
            var colliderMap = new Dictionary<Component, LegacyCollider>();

            ReadUnityChan(root, setup, joints, colliderMap);
#if LEGACY_SPRINGBONE_PRESENT
            ReadPackage(root, setup, joints, colliderMap);
#endif
            setup.colliders.AddRange(colliderMap.Values);

            // A chain is a run of legacy bones each parented to the previous one. Branches start new chains.
            foreach (LegacyJoint j in joints.Values.Where(j => j.bone.parent == null || !joints.ContainsKey(j.bone.parent)))
                AddChains(j, joints, setup.chains);

            foreach (string type in new[] { "UnityChan.RandomWind", "UnityChan.SDRandomWind" })
                foreach (Component c in root.GetComponentsInChildren<Component>(true).Where(c => c != null && c.GetType().FullName == type))
                {
                    setup.legacyComponents.Add(c);
                    setup.notes.Add($"{type} on '{c.name}' drives legacy SpringBone.springForce and is removed with it");
                }
            return setup;
        }

        static void AddChains(LegacyJoint start, Dictionary<Transform, LegacyJoint> joints, List<List<LegacyJoint>> chains)
        {
            var chain = new List<LegacyJoint> { start };
            LegacyJoint cur = start;
            while (true)
            {
                var next = Children(cur.bone).Where(joints.ContainsKey).Select(t => joints[t]).ToList();
                if (next.Count == 0) break;
                for (int i = 1; i < next.Count; i++) AddChains(next[i], joints, chains);
                cur = next[0];
                chain.Add(cur);
            }
            chains.Add(chain);
        }

        static IEnumerable<Transform> Children(Transform t)
        {
            for (int i = 0; i < t.childCount; i++) yield return t.GetChild(i);
        }

        // Tail used by the legacy solvers: the single child, or the average of children.
        public static Vector3 LegacyTailPosition(Transform bone)
        {
            var kids = Children(bone).ToList();
            if (kids.Count == 0) return bone.position + bone.right * -0.1f;
            if (kids.Count == 1) return kids[0].position;
            Vector3 avgPos = Vector3.zero; float avgLen = 0f;
            foreach (Transform k in kids) { avgPos += k.position; avgLen += (k.position - bone.position).magnitude; }
            avgPos /= kids.Count; avgLen /= kids.Count;
            return bone.position + (avgPos - bone.position).normalized * avgLen;
        }

        // UnityChan.SpringBone (per rendered frame, no time step):
        //   displacement = (1-drag)*velocity + stiffness*axis + springForce
        // VRM: displacement = (1-drag)*velocity + axis*stiffness*dt + gravityDir*gravityPower*dt
        static void ReadUnityChan(GameObject root, LegacySpringSetup setup, Dictionary<Transform, LegacyJoint> joints, Dictionary<Component, LegacyCollider> colliderMap)
        {
            var bones = root.GetComponentsInChildren<UnityChan.SpringBone>(true);
            foreach (var b in bones)
            {
                var j = new LegacyJoint
                {
                    bone = b.transform,
                    stiffness = b.stiffnessForce * FrameDependentFps,
                    drag = Mathf.Clamp01(b.dragForce),
                    gravityPower = b.springForce.magnitude * FrameDependentFps,
                    gravityDir = b.springForce.sqrMagnitude > 1e-12f ? b.springForce.normalized : Vector3.down,
                    radius = b.radius,
                };
                foreach (var c in (b.colliders ?? new UnityChan.SpringCollider[0]).Where(c => c != null))
                    j.colliders.Add(Collider(c, colliderMap, () => new LegacyCollider { shape = ColliderShape.Sphere, radius = c.radius }));
                joints[b.transform] = j;
                setup.legacyComponents.Add(b);
            }
            if (bones.Length > 0) setup.notes.Add($"UnityChan.SpringBone x{bones.Length}: frame-rate dependent, converted at {FrameDependentFps} fps");
            setup.legacyComponents.AddRange(root.GetComponentsInChildren<UnityChan.SpringManager>(true));
            setup.legacyComponents.AddRange(root.GetComponentsInChildren<UnityChan.SpringCollider>(true));
        }

#if LEGACY_SPRINGBONE_PRESENT
        // Unity.Animations.SpringBones (fixed step dt = 1/simulationFrameRate):
        //   displacement = (1-drag)*velocity + 0.5*dt^2*(k*(rest - tip) + springForce + gravity)
        // A deflection angle a moves the tip by about L*a back toward rest, so the restoring displacement is 0.5*dt^2*k*L*a.
        // VRM restores by stiffness*dt along the rest axis, giving the same per-step correction when stiffness = 0.5*dt*k*L.
        static void ReadPackage(GameObject root, LegacySpringSetup setup, Dictionary<Transform, LegacyJoint> joints, Dictionary<Component, LegacyCollider> colliderMap)
        {
            var managers = root.GetComponentsInChildren<Unity.Animations.SpringBones.SpringManager>(true);
            var manager = managers.FirstOrDefault();
            Vector3 gravity = manager != null ? manager.gravity : new Vector3(0f, -10f, 0f);
            float dt = manager != null && manager.simulationFrameRate > 0 ? 1f / manager.simulationFrameRate : 1f / FrameDependentFps;
            if (manager != null && !manager.enableCollision) setup.notes.Add("legacy SpringManager had collision disabled; colliders are still converted");
            if (manager != null && manager.collideWithGround) setup.notes.Add($"legacy ground collision at y={manager.groundHeight} has no VRM equivalent");

            var bones = root.GetComponentsInChildren<Unity.Animations.SpringBones.SpringBone>(true);
            foreach (var b in bones)
            {
                float length = (LegacyTailPosition(b.transform) - b.transform.position).magnitude;
                Vector3 g = gravity + b.springForce;
                var j = new LegacyJoint
                {
                    bone = b.transform,
                    stiffness = 0.5f * dt * b.stiffnessForce * length,
                    drag = Mathf.Clamp01(b.dragForce),
                    gravityPower = 0.5f * dt * g.magnitude,
                    gravityDir = g.sqrMagnitude > 1e-12f ? g.normalized : Vector3.down,
                    radius = b.radius,
                };
                if (b.yAngleLimits.active || b.zAngleLimits.active) setup.notes.Add($"'{b.name}': legacy angle limits not converted");
                if (b.lengthLimitTargets != null && b.lengthLimitTargets.Any(t => t != null)) setup.notes.Add($"'{b.name}': legacy length limits not converted");
                if (b.pivotNode != null && b.pivotNode != b.transform.parent) setup.notes.Add($"'{b.name}': custom pivot node ignored");
                foreach (var c in (b.sphereColliders ?? new Unity.Animations.SpringBones.SpringSphereCollider[0]).Where(c => c != null))
                    j.colliders.Add(Collider(c, colliderMap, () => new LegacyCollider { shape = ColliderShape.Sphere, radius = c.radius }));
                foreach (var c in (b.capsuleColliders ?? new Unity.Animations.SpringBones.SpringCapsuleCollider[0]).Where(c => c != null))
                    j.colliders.Add(Collider(c, colliderMap, () => new LegacyCollider { shape = ColliderShape.Capsule, radius = c.radius, height = c.height }));
                foreach (var c in (b.panelColliders ?? new Unity.Animations.SpringBones.SpringPanelCollider[0]).Where(c => c != null))
                    j.colliders.Add(Collider(c, colliderMap, () => new LegacyCollider { shape = ColliderShape.Plane, normal = Vector3.forward }));
                joints[b.transform] = j;
                setup.legacyComponents.Add(b);
            }
            setup.legacyComponents.AddRange(managers);
            setup.legacyComponents.AddRange(root.GetComponentsInChildren<Unity.Animations.SpringBones.SpringSphereCollider>(true));
            setup.legacyComponents.AddRange(root.GetComponentsInChildren<Unity.Animations.SpringBones.SpringCapsuleCollider>(true));
            setup.legacyComponents.AddRange(root.GetComponentsInChildren<Unity.Animations.SpringBones.SpringPanelCollider>(true));
            setup.legacyComponents.AddRange(root.GetComponentsInChildren<Unity.Animations.SpringBones.SpringBonePivot>(true));
            foreach (string type in new[] { "Unity.Animations.SpringBones.ForceVolume", "Unity.Animations.SpringBones.WindVolume", "Unity.Animations.SpringBones.SpringColliderDebugger" })
                setup.legacyComponents.AddRange(root.GetComponentsInChildren<Component>(true).Where(c => c != null && c.GetType().FullName == type));
        }
#endif

        static LegacyCollider Collider(Component c, Dictionary<Component, LegacyCollider> map, System.Func<LegacyCollider> make)
        {
            if (map.TryGetValue(c, out var existing)) return existing;
            LegacyCollider lc = make();
            lc.source = c;
            lc.transform = c.transform;
            map[c] = lc;
            return lc;
        }

        public void RemoveLegacy()
        {
            // Bones first so nothing references a removed collider while removing; Undo-aware.
            foreach (Component c in legacyComponents.Distinct().Where(c => c != null)
                         .OrderBy(c => c.GetType().Name.Contains("Collider") ? 1 : 0))
                UnityEditor.Undo.DestroyObjectImmediate(c);
        }
    }
}
