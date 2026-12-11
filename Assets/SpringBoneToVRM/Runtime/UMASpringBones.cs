using System.Collections.Generic;
using System.Linq;
using UMA;
using UMA.CharacterSystem;
using UnityEngine;

namespace SpringBoneToVRM
{
    // VRM spring bones for a UMA avatar. UMA destroys and recreates its bones (UMAGeneratedBone) on every build, so spring
    // components cannot live on the bones. The setups are stored by bone name and re-applied after each build, chosen
    // from the registry by race and worn wardrobe recipes.
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(DynamicCharacterAvatar))]
    public class UMASpringBones : MonoBehaviour
    {
        // VRM 1.0: per-joint parameters, capsule and plane colliders, and scaling with UMA DNA.
        public SpringTarget target = SpringTarget.Vrm10;
        [Tooltip("VRM 1.0: scale spring parameters and collider radii with the bones' scale (UMA DNA height, head size).")]
        public bool supportsScalingAtRuntime = true;
        [Tooltip("Setups for the avatar's race and each worn wardrobe recipe.")]
        public UMASpringBoneRegistry registry;
        [Tooltip("Extra setups applied regardless of what is worn.")]
        public List<SpringBoneSetupAsset> setups = new List<SpringBoneSetupAsset>();

        // Holds the in-memory VRM10Object that Vrm10Instance requires; recreated after a domain or scene reload.
        readonly VrmRuntimeContext context = new VrmRuntimeContext();

        UMAData hooked;

        // UMAData may not exist yet when this is enabled; hook as soon as it does.
        void LateUpdate() { if (hooked == null) { Hook(); if (hooked != null) Rebuild(); } }

        void OnEnable() { Hook(); Rebuild(); }
        void OnDisable()
        {
            Unhook();
            // Unity forbids DestroyImmediate while the GameObject is being deactivated or destroyed (edit mode);
            // clear on the next editor tick instead. A destroyed avatar takes its generated springs with it.
            if (Application.isPlaying || gameObject.activeInHierarchy) { SpringBoneSetupApplier.Clear(gameObject); return; }
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall += () => { if (this != null && !isActiveAndEnabled) SpringBoneSetupApplier.Clear(gameObject); };
#endif
        }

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

            List<string> missing = SpringBoneSetupApplier.Apply(gameObject, ActiveSetups().Distinct().ToList(), target, context);
            missing = missing.Distinct().ToList();
            ApplyModelSettings();
            if (missing.Count > 0 && Debug.isDebugBuild)
                Debug.Log($"{name}: {missing.Count} spring bone(s) not in the current skeleton, skipped: {string.Join(", ", missing.GetRange(0, Mathf.Min(6, missing.Count)))}");
        }

        void ApplyModelSettings()
        {
#if VRM10_PRESENT
            if (target != SpringTarget.Vrm10 || GetComponent<UniVRM10.Vrm10Instance>() == null) return;
            var settings = GetComponent<Vrm10ModelSettings>();
            if (settings == null) settings = gameObject.AddComponent<Vrm10ModelSettings>();
            settings.supportsScalingAtRuntime = supportsScalingAtRuntime;
#endif
        }

        public IEnumerable<SpringBoneSetupAsset> ActiveSetups()
        {
            foreach (var s in setups) if (s != null) yield return s;
            if (registry == null) yield break;
            var avatar = GetComponent<DynamicCharacterAvatar>();
            if (avatar == null) yield break;
            if (avatar.activeRace != null)
                foreach (var s in registry.For(avatar.activeRace.name)) yield return s;
            // WardrobeRecipes is filled by UMA's delayed rebuild; until then the preload list is what will be worn.
            IEnumerable<string> worn = avatar.WardrobeRecipes.Count > 0
                ? avatar.WardrobeRecipes.Values.Where(r => r != null).Select(r => r.name)
                : avatar.preloadWardrobeRecipes.recipes.Select(r => r._recipeName);
            foreach (string recipe in worn)
                foreach (var s in registry.For(recipe)) yield return s;
        }
    }
}
