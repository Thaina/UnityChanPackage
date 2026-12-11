using System.Collections.Generic;
using System.Linq;
using SpringBoneToVRM;
using UMA;
using UMA.CharacterSystem;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Spring bones for the UMA avatars. Each character's springs and colliders are read once into <prefix>_SpringBones
    // (the source), then split by UMA part: colliders and body springs with the race, the skirt with the dress, hair springs
    // with the hair recipe. UMASpringBones applies the setups of the race and the worn wardrobe through the registry.
    public static class SpringBoneStep
    {
        public const SpringTarget Target = SpringTarget.Vrm10;
        public const string RegistryPath = "Assets/UMA_Content/UMASpringBoneRegistry.asset";

        public static string AssetPath(CharacterCatalog.Character cfg, string prefix = null) => cfg.folder + "/" + (prefix ?? cfg.prefix) + "_SpringBones.asset";
        public static string RaceSetupPath(string folder, string race) => folder + "/" + race + "_SpringBones.asset";
        public static string HairSetupPath(CharacterCatalog.Character cfg) => cfg.folder + "/" + cfg.prefix + "_Hair_SpringBones.asset";
        static string OutfitSetupPath(CharacterCatalog.Character cfg) => cfg.folder + "/" + cfg.prefix + "_Outfit_SpringBones.asset";
        static string HairRecipeName(CharacterCatalog.Character cfg) => cfg.head ? cfg.prefix + "_Hair" : cfg.model + "_Hair";

        // Needs the original in the scene with legacy spring bones, and the spawned UMA avatar (for the skeleton's bone names).
        public static string Extract(string model)
        {
            CharacterCatalog.Character cfg = ModelRaceBuilder.For(model);
            if (cfg == null) return "ERROR: unknown model '" + model + "'";
            GameObject original = GameObject.Find(cfg.SceneName);
            if (original == null) return "ERROR: original '" + cfg.SceneName + "' not in the scene";
            GameObject avatarGo = GameObject.Find("UMA_" + cfg.model);
            var avatar = avatarGo != null ? avatarGo.GetComponent<DynamicCharacterAvatar>() : null;
            if (avatar == null || avatar.umaData == null || avatar.umaData.umaRoot == null) return "ERROR: spawn and build UMA_" + cfg.model + " first";

            var bones = SpringBoneSetupApplier.IndexBones(avatar.umaData.umaRoot.transform);
            // The head builder prefixes bones whose rest pose differs from the race; the prefixed bone is this character's.
            string pre = cfg.prefix + "_";
            System.Func<string, string> rename = n => bones.ContainsKey(pre + n) ? pre + n : n;

            var log = new List<string>();
            SpringBoneSetupAsset asset = SpringBoneSetupExtractor.Extract(original, AssetPath(cfg), log, rename);
            if (asset != null) log.Add("run spring_split next to update the race, dress and hair setups");
            return string.Join("\n", log);
        }

        // Splits every character's source setup by UMA part and fills the registry. Needs the originals in the scene
        // (to tell hair from body by the Head bone, and to find what a dropped collider was attached to).
        public static string Split()
        {
            var log = new List<string>();
            var cat = CharacterCatalog.Instance;
            var registry = AssetDatabase.LoadAssetAtPath<UMASpringBoneRegistry>(RegistryPath);
            if (registry == null) { registry = ScriptableObject.CreateInstance<UMASpringBoneRegistry>(); AssetDatabase.CreateAsset(registry, RegistryPath); }
            registry.entries.RemoveAll(e => e.setup == null);

            // A shared body race is its base character's: its colliders, and on the female body its non-hair springs (the skirt) on the dress.
            var races = new Dictionary<string, (SpringBoneSetupAsset setup, Dictionary<string, Transform> bones, int dressChains)>();
            foreach (CharacterCatalog.SharedBody body in cat.Bodies)
            {
                CharacterCatalog.Character bodyCfg = cat.BaseOf(body);
                var bodySource = bodyCfg != null ? AssetDatabase.LoadAssetAtPath<SpringBoneSetupAsset>(AssetPath(bodyCfg)) : null;
                GameObject bodyOriginal = GameObject.Find(body.sceneName);
                if (bodySource == null || bodyOriginal == null) { log.Add($"ERROR: {body.race}: base character's spring setup or original '{body.sceneName}' missing"); continue; }
                var bodyBones = SpringBoneSetupApplier.IndexBones(bodyOriginal.transform);
                Transform bodyHead = HeadOf(bodyOriginal);

                var raceSetup = New(bodySource.colliders.Select(Clone), null);
                Save(registry, body.race, raceSetup, RaceSetupPath(body.folder, body.race), log);
                int dressChains = 0;
                if (!body.outfitPerCharacter)
                {
                    var dress = New(null, bodySource.chains.Where(ch => !IsHair(ch, bodyCfg, bodyBones, bodyHead))
                        .Select(ch => CloneChain(ch, bodySource, n => new[] { n })));
                    Save(registry, body.dressRecipe, dress, body.folder + "/" + body.dressRecipe + "_SpringBones.asset", log);
                    dressChains = dress.chains.Count;
                }
                races[body.race] = (raceSetup, bodyBones, dressChains);
            }

            foreach (CharacterCatalog.Character cfg in cat.characters)
            {
                var source = AssetDatabase.LoadAssetAtPath<SpringBoneSetupAsset>(AssetPath(cfg));
                GameObject original = GameObject.Find(cfg.SceneName);
                if (source == null || original == null) { log.Add($"[{cfg.model}] no source setup or original, skipped"); continue; }
                var bones = SpringBoneSetupApplier.IndexBones(original.transform);
                Transform head = HeadOf(original);
                var hairChains = source.chains.Where(ch => IsHair(ch, cfg, bones, head)).ToList();

                if (!cfg.head)
                {
                    // Own race: all colliders and the non-hair springs with the race, hair springs with the hair recipe.
                    var race = AssetDatabase.LoadAssetAtPath<RaceData>(cfg.folder + "/" + cfg.race + ".asset");
                    string raceName = race != null ? race.raceName : cfg.race;
                    var own = New(source.colliders.Select(Clone), source.chains.Except(hairChains).Select(ch => CloneChain(ch, source, n => new[] { n })));
                    Save(registry, raceName, own, RaceSetupPath(cfg.folder, cfg.race), log);
                    Save(registry, HairRecipeName(cfg), New(null, hairChains.Select(ch => CloneChain(ch, source, n => new[] { n }))), HairSetupPath(cfg), log);
                    continue;
                }

                // Head on the shared body: keep only colliders under the head that the race does not have. A body collider the
                // race lacks (Akaza's capsules) is replaced by the race's colliders on the same bone or on helpers of that bone.
                CharacterCatalog.SharedBody shared = cat.BodyFor(cfg);
                if (shared == null || !races.TryGetValue(shared.race, out var raceInfo)) { log.Add($"[{cfg.model}] no race setup for {cfg.race}, skipped"); continue; }
                SpringBoneSetupAsset raceSetupOf = raceInfo.setup;
                Dictionary<string, Transform> bodyBones = raceInfo.bones;
                var raceNames = new HashSet<string>(raceSetupOf.colliders.Select(c => c.bone));
                string pre = cfg.prefix + "_";
                string Strip(string n) => n.StartsWith(pre) ? n.Substring(pre.Length) : n;
                var ownColliders = source.colliders.Where(c => !raceNames.Contains(Strip(c.bone))
                    && bones.TryGetValue(Strip(c.bone), out Transform t) && head != null && t.IsChildOf(head)).Select(Clone).ToList();
                var ownNames = new HashSet<string>(ownColliders.Select(c => c.bone));
                var dropped = new HashSet<string>();
                IEnumerable<string> Map(string n)
                {
                    if (ownNames.Contains(n)) return new[] { n };
                    string s = Strip(n);
                    if (raceNames.Contains(s)) return new[] { s };
                    string parent = bones.TryGetValue(s, out Transform t) && t.parent != null ? t.parent.name : null;
                    var sub = raceSetupOf.colliders.Select(c => c.bone).Where(b => b == parent
                        || (bodyBones.TryGetValue(b, out Transform bt) && bt.parent != null && bt.parent.name == parent)).ToList();
                    if (sub.Count == 0) dropped.Add(n);
                    return sub;
                }
                var hair = New(ownColliders, hairChains.Select(ch => CloneChain(ch, source, Map)));
                var renamed = PrefixedSlotBones(cfg);
                string Prefixed(string n) => renamed.Contains(pre + n) ? pre + n : n;
                Rename(hair, Prefixed);
                Save(registry, HairRecipeName(cfg), hair, HairSetupPath(cfg), log);
                var bodyChains = source.chains.Except(hairChains).ToList();
                if (shared.outfitPerCharacter)
                {
                    var outfit = New(null, bodyChains.Select(ch => CloneChain(ch, source, Map)));
                    Rename(outfit, Prefixed);
                    Save(registry, cfg.prefix + "_Outfit", outfit, OutfitSetupPath(cfg), log);
                }
                else if (bodyChains.Count > 0) log.Add($"  {cfg.model}: {bodyChains.Count} body chain(s) not used (the shared dress has {raceInfo.dressChains})");
                if (dropped.Count > 0) log.Add($"  {cfg.model}: collider(s) with no race equivalent: {string.Join(", ", dropped)}");
            }

            EditorUtility.SetDirty(registry);
            AssetDatabase.SaveAssets();
            return string.Join("\n", log);
        }

        public static void Attach(DynamicCharacterAvatar avatar, List<string> log)
        {
            var registry = AssetDatabase.LoadAssetAtPath<UMASpringBoneRegistry>(RegistryPath);
            if (registry == null) return;
            var springs = avatar.GetComponent<UMASpringBones>();
            if (springs == null) springs = Undo.AddComponent<UMASpringBones>(avatar.gameObject);
            springs.target = Target;
            springs.registry = registry;
            springs.setups = new List<SpringBoneSetupAsset>();
            springs.Rebuild();
            EditorUtility.SetDirty(springs);
            log.Add("spring bones: " + string.Join(", ", springs.ActiveSetups().Select(s => s.name)) + " (" + Target + ")");
        }

        static Transform HeadOf(GameObject original)
        {
            var animator = original.GetComponentInChildren<Animator>();
            return animator != null && animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.Head) : null;
        }

        static bool IsHair(SpringBoneSetupAsset.Chain chain, CharacterCatalog.Character cfg, Dictionary<string, Transform> bones, Transform head)
        {
            if (head == null || chain.joints.Count == 0) return false;
            string n = chain.joints[0].bone, pre = cfg.prefix + "_";
            if (n.StartsWith(pre) && !bones.ContainsKey(n)) n = n.Substring(pre.Length);
            return bones.TryGetValue(n, out Transform t) && t.IsChildOf(head);
        }

        // Bones the head builder renamed with the character's prefix (rest pose differs from the race), read from its built slots.
        static HashSet<string> PrefixedSlotBones(CharacterCatalog.Character cfg)
        {
            string pre = cfg.prefix + "_";
            return new HashSet<string>(AssetDatabase.FindAssets("t:SlotDataAsset", new[] { cfg.folder })
                .Select(g => AssetDatabase.LoadAssetAtPath<SlotDataAsset>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(s => s != null && s.name.StartsWith(pre) && s.meshData?.umaBones != null)
                .SelectMany(s => s.meshData.umaBones.Select(b => b.name)).Where(n => n.StartsWith(pre)));
        }

        static void Rename(SpringBoneSetupAsset setup, System.Func<string, string> f)
        {
            foreach (var c in setup.colliders) c.bone = f(c.bone);
            foreach (var ch in setup.chains)
            {
                foreach (var j in ch.joints) j.bone = f(j.bone);
                if (!string.IsNullOrEmpty(ch.tailBone)) ch.tailBone = f(ch.tailBone);
                ch.colliderBones = ch.colliderBones.Select(f).ToList();
            }
        }

        static SpringBoneSetupAsset New(IEnumerable<SpringBoneSetupAsset.Collider> colliders, IEnumerable<SpringBoneSetupAsset.Chain> chains)
        {
            var a = ScriptableObject.CreateInstance<SpringBoneSetupAsset>();
            if (colliders != null) a.colliders.AddRange(colliders);
            if (chains != null) a.chains.AddRange(chains);
            return a;
        }

        static SpringBoneSetupAsset.Collider Clone(SpringBoneSetupAsset.Collider c) => JsonUtility.FromJson<SpringBoneSetupAsset.Collider>(JsonUtility.ToJson(c));

        // Collider references become bone names, so a chain can use colliders from the race setup.
        static SpringBoneSetupAsset.Chain CloneChain(SpringBoneSetupAsset.Chain ch, SpringBoneSetupAsset owner, System.Func<string, IEnumerable<string>> map)
        {
            var c = JsonUtility.FromJson<SpringBoneSetupAsset.Chain>(JsonUtility.ToJson(ch));
            c.colliderBones = ch.ColliderBoneNames(owner).SelectMany(map).Distinct().ToList();
            c.colliders.Clear();
            return c;
        }

        static void Save(UMASpringBoneRegistry registry, string key, SpringBoneSetupAsset setup, string path, List<string> log)
        {
            setup.name = System.IO.Path.GetFileNameWithoutExtension(path);
            AssetUtil.Save(setup, System.IO.Path.GetDirectoryName(path).Replace('\\', '/'), System.IO.Path.GetFileName(path));
            registry.Set(key, setup);
            log.Add($"{key} -> {setup.name}: {setup.chains.Count} chains, {setup.colliders.Count} colliders");
        }
    }
}
