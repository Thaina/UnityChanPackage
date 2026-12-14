using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // The project's characters and shared body, as data: which FBX each UMA character is built from, where its assets
    // go, which scene object is its original, and which materials have shared tintable twins.
    // Adding a character is a new entry here, not a code change.
    public class CharacterCatalog : ScriptableObject
    {
        public const string DefaultPath = "Assets/Editor/Pipeline/CharacterCatalog.asset";

        [Serializable]
        public class Character
        {
            public string model;
            [Tooltip("Source model (FBX) the UMA slots are built from.")]
            public GameObject source;
            public string race;
            [Tooltip("Folder for the generated slots, overlays, materials and recipes.")]
            public string folder;
            [Tooltip("Prefix of the generated slot and recipe names.")]
            public string prefix;
            [Tooltip("True: only face, eyes and hair as wardrobe items on the shared body race. False: own race and body.")]
            public bool head;
            [Tooltip("Name of the original object in the scene (defaults to the model name).")]
            public string sceneName;
            [Tooltip("Renderer of the original's body, if it shares the catalog's skin UV layout (defaults to skinUvRenderer).")]
            public string bodyRenderer;
            [Tooltip("Original's skin material, when its body has another UV layout: the avatar's skin colour is measured on it.")]
            public Material skinMaterial;
            [Tooltip("Skin triangles of the original's body mesh (written by the outfit build): the avatar's skin colour is measured under them.")]
            public Mesh skinUv;
            [Tooltip("Wears its own body minus the race's skin as its outfit (always so on a clothed shared body).")]
            public bool ownOutfit;

            public string SourcePath => source != null ? AssetDatabase.GetAssetPath(source) : null;
            public string SceneName => string.IsNullOrEmpty(sceneName) ? model : sceneName;
        }

        [Serializable]
        public class SharedBody
        {
            [Tooltip("Model the shared body race is built from.")]
            public GameObject source;
            [Tooltip("True: the source body is one clothed mesh. Its skin (by texture colour) is the race, and each character on this body wears its own body minus that skin as an outfit.")]
            public bool outfitPerCharacter;
            public string folder;
            public string race;
            public string dressRecipe;
            public Material skinMaterial;
            public Material clothMaterial;
            [Tooltip("Name of the spawned body-only avatar.")]
            public string objectName;
            [Tooltip("Name of the original object in the scene that the body-only avatar is compared with.")]
            public string sceneName;
            [Tooltip("Further outfits every character on this body can wear, each cut from a model on the same body (sd outfit_build).")]
            public List<SharedOutfit> outfits = new List<SharedOutfit>();

            public string SourcePath => source != null ? AssetDatabase.GetAssetPath(source) : null;
        }

        [Serializable]
        public class SharedOutfit
        {
            [Tooltip("Wardrobe recipe name (wardrobe slot Chest).")]
            public string name;
            [Tooltip("Model wearing the outfit on the shared body; its body minus the race's skin is the outfit.")]
            public GameObject source;
            [Tooltip("Name of the model's original object in the scene (materials).")]
            public string sceneName;

            // The outfit's model as a catalog character, for the skin classification and the outfit cut.
            public Character AsCharacter(SharedBody body) => new Character { model = name, source = source, race = body.race, folder = body.folder, prefix = name, sceneName = sceneName };
        }

        [Serializable]
        public class MaterialPair
        {
            public Material source;
            public Material tintable;
        }

        public SharedBody body = new SharedBody();
        public SharedBody maleBody = new SharedBody();
        public List<Character> characters = new List<Character>();

        public IEnumerable<SharedBody> Bodies => new[] { body, maleBody }.Where(b => b != null && b.source != null);
        public SharedBody BodyFor(Character c) => c != null && c.head ? Bodies.FirstOrDefault(b => b.race == c.race) : null;
        // The character's outfit is its own body cut against the race's skin (ClothedBodyBuilder.CutOutfit).
        public bool OwnOutfit(Character c) { SharedBody b = BodyFor(c); return b != null && (b.outfitPerCharacter || c.ownOutfit); }
        // The character whose original the body is built from.
        public Character BaseOf(SharedBody b) => b != null ? characters.FirstOrDefault(c => c.SceneName == b.sceneName) : null;

        [Tooltip("Folder for the Toon Tintable twins created for source materials not listed below.")]
        public string tintableFolder = "Assets/Shaders/ToonTintable/Materials";
        [Tooltip("Source materials that share one tintable twin across characters (the body skin and cloth).")]
        public List<MaterialPair> sharedTintable = new List<MaterialPair>();

        [Tooltip("Mesh whose skin submesh UVs locate the painted body skin in a body texture (all bodies sharing this UV layout).")]
        public Mesh skinUvMesh;
        public int skinUvSubmesh = 2;
        [Tooltip("Renderer name of the body in the originals that share the skin UV layout (per character: Character.bodyRenderer).")]
        public string skinUvRenderer = "_body_summer";

        public string BodyRendererOf(Character c) => c != null && !string.IsNullOrEmpty(c.bodyRenderer) ? c.bodyRenderer : skinUvRenderer;

        public Character Find(string model) => characters.FirstOrDefault(c => c.model == model);

        public Material SharedTintableFor(Material source) => sharedTintable.FirstOrDefault(p => p.source == source)?.tintable;
        public bool IsShared(Material m) => m != null && sharedTintable.Any(p => p.source == m || p.tintable == m);

        static CharacterCatalog instance;

        // The catalog asset; created with the project's current characters the first time it is needed.
        public static CharacterCatalog Instance
        {
            get
            {
                if (instance != null) return instance;
                string guid = AssetDatabase.FindAssets("t:" + nameof(CharacterCatalog)).FirstOrDefault();
                if (guid != null) instance = AssetDatabase.LoadAssetAtPath<CharacterCatalog>(AssetDatabase.GUIDToAssetPath(guid));
                if (instance == null) instance = CreateDefault();
                return instance;
            }
        }

        static T Load<T>(string path) where T : UnityEngine.Object => AssetDatabase.LoadAssetAtPath<T>(path);

        static CharacterCatalog CreateDefault()
        {
            const string K = "Assets/UnityChan/SD_Kohaku_chanz/", T = "Assets/UnityChan/SD_Toko_chanz/", E = "Assets/UnityChan/SD_EL-Birds/";
            const string Heads = "Assets/UMA_Content/Female_Heads", Body = "SD_Female_Pilot";
            var c = CreateInstance<CharacterCatalog>();
            c.body = new SharedBody
            {
                source = Load<GameObject>(K + "Models/Utc_sum_humanoid.fbx"),
                folder = "Assets/UMA_Content/Pilot_Summer",
                race = Body,
                dressRecipe = "Utc_Summer_Dress",
                skinMaterial = Load<Material>(K + "Models/Materials/SB_Skin.mat"),
                clothMaterial = Load<Material>(K + "Models/Materials/SB_Clothes.mat"),
                objectName = "UMA_Pilot_Utc_Summer",
                sceneName = "Utc_sum_humanoid",
                outfits = new List<SharedOutfit> { new SharedOutfit { name = "Utc_Winter_Dress", source = Load<GameObject>(K + "Models/Utc_win_humanoid.fbx"), sceneName = "Utc_win_humanoid" } },
            };
            const string MaleHeads = "Assets/UMA_Content/Male_Heads", MaleBody = "SD_Male";
            c.maleBody = new SharedBody
            {
                source = Load<GameObject>(T + "Jack/Models/Jack.FBX"),
                outfitPerCharacter = true,
                folder = "Assets/UMA_Content/Male_Body",
                race = MaleBody,
                sceneName = "Jack",
            };
            Character Head(string model, string fbx, string scene) => new Character { model = model, source = Load<GameObject>(fbx), race = Body, folder = Heads, prefix = model, head = true, sceneName = scene };
            Character Male(string model, string fbx) => new Character { model = model, source = Load<GameObject>(fbx), race = MaleBody, folder = MaleHeads, prefix = model, head = true, bodyRenderer = model.ToLowerInvariant() + "_body" };
            c.characters = new List<Character>
            {
                Male("Yuji", E + "Yuji/Models/Yuji.FBX"),
                Male("Jack", T + "Jack/Models/Jack.FBX"),
                Head("Utc", K + "Models/Utc_sum_humanoid.fbx", "Utc_sum_humanoid"),
                Head("Misaki", K + "Models/Misaki_sum_humanoid.fbx", "Misaki_sum_humanoid"),
                Head("Yuko", K + "Models/Yuko_sum_humanoid.fbx", "Yuko_sum_humanoid"),
                Head("Marie", T + "Marie/Models/Marie_sum.FBX", "Marie_sum"),
                Head("Toko", T + "Toko/Models/Toko_sum.FBX", "Toko_sum"),
                Head("Akaza", E + "Akaza/Models/Akaza_sum.FBX", "Akaza_sum"),
                Head("SDUnitychan", "Assets/UnityChan/SD Unity-chan 3D Model Data/Models/SD_unitychan_humanoid.fbx", "SD_unitychan_humanoid"),
            };
            c.Find("SDUnitychan").skinMaterial = Load<Material>("Assets/UnityChan/SD Unity-chan 3D Model Data/Materials/UnityChan/skin_mat.mat");
            c.Find("SDUnitychan").ownOutfit = true;
            c.sharedTintable = new List<MaterialPair>
            {
                new MaterialPair { source = c.body.skinMaterial, tintable = Load<Material>(c.tintableFolder + "/TT_Skin.mat") },
                new MaterialPair { source = c.body.clothMaterial, tintable = Load<Material>(c.tintableFolder + "/TT_Clothes.mat") },
            };
            var utc = Load<GameObject>(K + "Prefabs/Utc_sum_humanoid.prefab");
            c.skinUvMesh = utc != null ? utc.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(r => r.name.StartsWith("_body"))?.sharedMesh : null;
            AssetDatabase.CreateAsset(c, DefaultPath);
            AssetDatabase.SaveAssets();
            return c;
        }
    }
}
