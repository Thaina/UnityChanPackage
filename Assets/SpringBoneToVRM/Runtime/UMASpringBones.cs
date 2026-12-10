using System.Collections.Generic;
using UMA;
using UMA.CharacterSystem;
using UnityEngine;

namespace SpringBoneToVRM
{
    // VRM spring bones for a UMA avatar. UMA destroys and recreates its bones (UMAGeneratedBone) on every build, so spring
    // components cannot live on the bones. The setups are stored by bone name and re-applied after each build.
    // Setups whose bones are not in the current skeleton (e.g. hair that is not worn) are skipped.
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(DynamicCharacterAvatar))]
    public class UMASpringBones : MonoBehaviour
    {
        public SpringTarget target = SpringTarget.Vrm0;
        public List<SpringBoneSetupAsset> setups = new List<SpringBoneSetupAsset>();

        // Holds the in-memory VRM10Object that Vrm10Instance requires; recreated after a domain or scene reload.
        readonly VrmRuntimeContext context = new VrmRuntimeContext();

        UMAData hooked;

        // UMAData may not exist yet when this is enabled; hook as soon as it does.
        void LateUpdate() { if (hooked == null) { Hook(); if (hooked != null) Rebuild(); } }

        void OnEnable() { Hook(); Rebuild(); }
        void OnDisable() { Unhook(); SpringBoneSetupApplier.Clear(gameObject); }

        void Hook()
        {
            var avatar = GetComponent<DynamicCharacterAvatar>();
            UMAData data = avatar != null ? avatar.umaData : null;
            if (data == null) data = GetComponent<UMAData>();
            if (data == hooked) return;
            Unhook();
            hooked = data;
            if (hooked != null) hooked.OnCharacterUpdated += OnUpdated;
        }

        void Unhook()
        {
            if (hooked != null) hooked.OnCharacterUpdated -= OnUpdated;
            hooked = null;
        }

        void OnUpdated(UMAData data) => Rebuild();

        public void Rebuild()
        {
            Hook();
            if (hooked == null || hooked.umaRoot == null) return;
            SpringBoneSetupApplier.Clear(gameObject);

            // Only apply setups whose first bone exists: the rest belong to slots that are not currently worn.
            var bones = SpringBoneSetupApplier.IndexBones(hooked.umaRoot.transform);
            var active = setups.FindAll(s => s != null && s.chains.Exists(c => c.joints.Count > 0 && bones.ContainsKey(c.joints[0].bone)));
            List<string> missing = SpringBoneSetupApplier.Apply(gameObject, active, target, context);
            if (missing.Count > 0 && Debug.isDebugBuild)
                Debug.Log($"{name}: {missing.Count} spring bone(s) not in the current skeleton, skipped: {string.Join(", ", missing.GetRange(0, Mathf.Min(6, missing.Count)))}");
        }
    }
}
