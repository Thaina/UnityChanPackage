using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SpringBoneToVRM
{
    public enum Target { Vrm0, Vrm10 }

    // Converts legacy spring bones (UnityChan.SpringBone, and com.unity.springbone when installed) to VRM 0.x or VRM 1.0
    // spring bones, then removes the legacy components. Works on scene objects and on prefab assets selected in the Project.
    // One target per object: both solvers on the same bones would fight each other.
    public static class SpringBoneToVRMConverter
    {
        const string Menu = "Tools/Spring Bones/";

#if UNIVRM_PRESENT
        [MenuItem(Menu + "Convert Selected To VRM 0.x SpringBone")]
        static void MenuVrm0() => Debug.Log(ConvertSelection(Target.Vrm0));
#endif
#if VRM10_PRESENT
        [MenuItem(Menu + "Convert Selected To VRM 1.0 SpringBone")]
        static void MenuVrm10() => Debug.Log(ConvertSelection(Target.Vrm10));
#endif

        public static string ConvertSelection(Target target)
        {
            var log = new List<string>();
            foreach (Object o in Selection.objects)
            {
                string path = AssetDatabase.GetAssetPath(o);
                if (!string.IsNullOrEmpty(path) && path.EndsWith(".prefab")) ConvertPrefabAsset(path, target, log);
                else if (o is GameObject go) Convert(go, target, go.name, log);
            }
            if (log.Count == 0) log.Add("nothing selected");
            return string.Join("\n", log);
        }

        public static void ConvertPrefabAsset(string path, Target target, List<string> log)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                if (Convert(root, target, System.IO.Path.GetFileNameWithoutExtension(path), log))
                    PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        // Returns true when the object was changed.
        public static bool Convert(GameObject root, Target target, string assetName, List<string> log)
        {
            string prefix = root.name + ": ";
            if (PrefabUtility.IsPartOfPrefabInstance(root) && !PrefabUtility.IsOutermostPrefabInstanceRoot(root))
            {
                log.Add(prefix + "select the prefab instance root or the prefab asset");
                return false;
            }

            LegacySpringSetup setup = LegacySpringSetup.Read(root);
            if (setup.IsEmpty) { log.Add(prefix + "no legacy spring bones"); return false; }

            var lines = new List<string>();
            switch (target)
            {
#if UNIVRM_PRESENT
                case Target.Vrm0:
#if VRM10_PRESENT
                    if (Vrm10Writer.HasTarget(root)) { log.Add(prefix + "already has VRM 1.0 spring bones; not adding VRM 0.x"); return false; }
#endif
                    if (Vrm0Writer.HasTarget(root)) { log.Add(prefix + "already has VRMSpringBone; skipped"); return false; }
                    Undo.SetCurrentGroupName("Convert spring bones to VRM 0.x");
                    Vrm0Writer.Write(root, setup, lines);
                    break;
#endif
#if VRM10_PRESENT
                case Target.Vrm10:
#if UNIVRM_PRESENT
                    if (Vrm0Writer.HasTarget(root)) { log.Add(prefix + "already has VRM 0.x VRMSpringBone; not adding VRM 1.0"); return false; }
#endif
                    if (Vrm10Writer.HasTarget(root)) { log.Add(prefix + "already has VRM10SpringBoneJoint; skipped"); return false; }
                    if (!Vrm10Writer.CanWrite(root, out string reason)) { log.Add(prefix + reason); return false; }
                    Undo.SetCurrentGroupName("Convert spring bones to VRM 1.0");
                    Vrm10Writer.Write(root, setup, assetName, lines);
                    break;
#endif
                default:
                    log.Add(prefix + target + " package is not installed");
                    return false;
            }

            int removed = setup.legacyComponents.Distinct().Count(c => c != null);
            setup.RemoveLegacy();
            EditorUtility.SetDirty(root);

            log.Add(prefix + $"{setup.chains.Count} chains, {setup.chains.Sum(c => c.Count)} legacy bones -> {target}; removed {removed} legacy components");
            log.AddRange(lines.Select(l => "  " + l));
            log.AddRange(setup.notes.Distinct().Select(n => "  note: " + n));
            return true;
        }
    }
}
