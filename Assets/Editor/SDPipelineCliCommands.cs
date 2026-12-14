using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Pipeline.Commands;
using UnityEditor;
using UnityEngine;

public static class SDPipelineCliCommands
{
    [Serializable]
    public class MeshInfo
    {
        public string meshName;
        public int vertexCount;
        public int triangleCount;
        public int submeshCount;
        public List<string> blendShapes = new List<string>();
    }

    [Serializable]
    public class MaterialInfo
    {
        public string materialName;
        public string shaderName;
        public List<string> textures = new List<string>();
    }

    [Serializable]
    public class ModelAnalysis
    {
        public string assetPath;
        public string assetGuid;
        public List<MeshInfo> meshes = new List<MeshInfo>();
        public List<MaterialInfo> materials = new List<MaterialInfo>();
        public bool isRigValid;
    }

    [Serializable]
    public class AnalysisReport
    {
        public List<ModelAnalysis> models = new List<ModelAnalysis>();
        public string timestamp;
    }

    [CliCommand("sd", "pilot_build", "Pilot: build UMA race, skin slots, dress slot, materials and recipes from Utc summer", MainThreadRequired = true)]
    public static string PilotBuild() => UnityChan.Pipeline.PilotBuilder.Build();

    [CliCommand("sd", "body_build", "Build the male body race from CharacterCatalog.maleBody: the source body's skin is the race; each character's outfit comes from model_build", MainThreadRequired = true)]
    public static string BodyBuild() => UnityChan.Pipeline.ClothedBodyBuilder.Build(UnityChan.Pipeline.CharacterCatalog.Instance.maleBody);

    [CliCommand("sd", "skin_union", "Race skin = union of every own-outfit character's skin: skin the race lacks becomes <race>_SkinUnion_<model> BaseSkin slots, hidden under the base dress. Run after body_build / pilot_build, before body_style_build and model_build", MainThreadRequired = true)]
    public static string SkinUnion([CliArg("race", "Race (SD_Male, SD_Female_Pilot)")] string race = "SD_Female_Pilot")
        => UnityChan.Pipeline.ClothedBodyBuilder.BuildUnion(race);

    [CliCommand("sd", "outfit_build", "Shared outfits of a shared body (CharacterCatalog outfits, e.g. Utc_Winter_Dress): each model's body cut against the race skin as a Chest wardrobe recipe. Run after skin_union", MainThreadRequired = true)]
    public static string OutfitBuild([CliArg("race", "Race (SD_Female_Pilot)")] string race = "SD_Female_Pilot")
        => UnityChan.Pipeline.ClothedBodyBuilder.BuildOutfits(race);

    [CliCommand("sd", "body_style_build", "Body style: PCA blendshapes on the race's base skin (BodyStyleN DNA) that give it each character's body shape, plus presets. Run after body_build / pilot_build and before model_build", MainThreadRequired = true)]
    public static string BodyStyleBuild([CliArg("race", "Race (SD_Male, SD_Female_Pilot)")] string race = "SD_Male")
        => UnityChan.Pipeline.BodyStyleBuilder.Build(race);

    [CliCommand("sd", "face_analyze", "Face style step 1: compare the head characters' faces (shape, expressions, texture), pick a base face and report PCA / scale parameters per group and across groups. Writes only the report", MainThreadRequired = true)]
    public static string FaceAnalyze() => UnityChan.Pipeline.FaceStyleAnalyzer.Run();

    [CliCommand("sd", "face_build", "Face style step 2: merge each race's head faces into one face (base mesh + PCA style blendshapes driven by FaceStyleN DNA + expression correctives) and write a <prefix>_StyleFace wardrobe recipe per character", MainThreadRequired = true)]
    public static string FaceBuild([CliArg("race", "Only this race (SD_Female_Pilot, SD_Male); empty = all")] string race = "")
        => UnityChan.Pipeline.FaceStyleBuilder.Build(race);

    [CliCommand("sd", "model_build", "Build a character's UMA wardrobe items on its shared body race: face, hair and accessories, plus its own outfit on the male body (Yuji, Jack); a character not on a shared body gets its own race", MainThreadRequired = true)]
    public static string ModelBuild([CliArg("model", "Character name from CharacterCatalog")] string model = "Yuji")
        => UnityChan.Pipeline.ModelRaceBuilder.Build(model);

    [CliCommand("sd", "model_spawn", "Spawn the generated UMA avatar for a built model in the active scene (does not save the scene)", MainThreadRequired = true)]
    public static string ModelSpawn(
        [CliArg("model", "Character name from CharacterCatalog")] string model = "Yuji",
        [CliArg("x", "World X")] string x = "3.5",
        [CliArg("z", "World Z")] string z = "0.5",
        [CliArg("controller", "true to attach a humanoid animator controller, false to stay in T-pose")] string controller = "true",
        [CliArg("face", "Female head models only: wear this character's face (Utc, Misaki, Yuko); default is the model's own")] string face = "",
        [CliArg("hair", "Female head models only: wear this character's hair (Utc, Misaki, Yuko); default is the model's own")] string hair = "",
        [CliArg("style", "true: wear the merged style face (face_build) with the face character's DNA preset instead of its own face mesh")] string style = "false",
        [CliArg("outfit", "Wear this Chest wardrobe recipe of the shared body (e.g. Utc_Winter_Dress); default is the character's own outfit or the body's dress")] string outfit = "")
    {
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        float px = 3.5f, pz = 0.5f;
        float.TryParse(x, System.Globalization.NumberStyles.Float, ci, out px);
        float.TryParse(z, System.Globalization.NumberStyles.Float, ci, out pz);
        return UnityChan.Pipeline.ModelRaceBuilder.Spawn(model, px, pz, controller != "false", face, hair, style == "true", outfit);
    }

    [CliCommand("sd", "spring_extract", "Save the original's spring bones as <prefix>_SpringBones.asset (bone names matched to the spawned UMA avatar) and attach them to it", MainThreadRequired = true)]
    public static string SpringExtract([CliArg("model", "Character name from CharacterCatalog")] string model = "Utc")
        => UnityChan.Pipeline.SpringBoneStep.Extract(model);

    [CliCommand("sd", "spring_split", "Split every character's <prefix>_SpringBones into race, dress and hair setups (colliders shared by bone name) and fill the UMA spring bone registry", MainThreadRequired = true)]
    public static string SpringSplit() => UnityChan.Pipeline.SpringBoneStep.Split();

    [CliCommand("sd", "model_compare", "Compare the spawned UMA avatar with its original FBX, including one blend shape applied on both", MainThreadRequired = true)]
    public static string ModelCompare(
        [CliArg("model", "Yuji or Jack")] string model = "Yuji",
        [CliArg("shape", "Blend shape name to test")] string shape = "EYE_blk")
        => UnityChan.Pipeline.ModelRaceBuilder.Compare(model, shape);

    [CliCommand("sd", "pilot_spawn", "Pilot: spawn a generated UMA avatar in the active scene next to the original (does not save the scene)", MainThreadRequired = true)]
    public static string PilotSpawn(
        [CliArg("x", "World X")] string x = "0",
        [CliArg("z", "World Z")] string z = "1.5",
        [CliArg("controller", "true to attach a humanoid animator controller, false to stay in T-pose")] string controller = "true")
    {
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        float px = 0f, pz = 1.5f;
        float.TryParse(x, System.Globalization.NumberStyles.Float, ci, out px);
        float.TryParse(z, System.Globalization.NumberStyles.Float, ci, out pz);
        return UnityChan.Pipeline.PilotBuilder.Spawn(px, pz, controller != "false");
    }

    [CliCommand("sd", "pilot_diagnose", "Pilot: compare bone positions, bind poses and per-vertex weights between the original and UMA-generated meshes", MainThreadRequired = true)]
    public static string PilotDiagnose() => UnityChan.Pipeline.PilotBuilder.Diagnose();

    [CliCommand("sd", "pilot_compare", "Pilot: compare the UMA-generated avatar against the original FBX body in world space", MainThreadRequired = true)]
    public static string PilotCompare() => UnityChan.Pipeline.PilotBuilder.Compare();

    [CliCommand("sd", "pilot_test", "Pilot: generate the pilot avatar with UMA and report renderers, slots and materials", MainThreadRequired = true)]
    public static string PilotTest() => UnityChan.Pipeline.PilotBuilder.Test();

    [CliCommand("sd", "tint_convert", "Convert the selected UMA avatars to Toon Tintable materials and add ToonTintAvatar (per-submesh skin/cloth tint)", MainThreadRequired = true)]
    public static string TintConvert(
        [CliArg("skin", "Skin colour override, e.g. #FEDCB5 (default: the original model's)")] string skin = "",
        [CliArg("cloth", "Cloth colour override, e.g. #FFFFFF (default: the original model's)")] string cloth = "")
        => UnityChan.Pipeline.ToonTintConverter.ConvertSelection(skin, cloth);

    [CliCommand("sd", "tint_match", "Set every tinted UMA avatar in the scene (ToonTintAvatar and face skin references) to the colours of its original model", MainThreadRequired = true)]
    public static string TintMatch() => UnityChan.Pipeline.OriginalTintMatcher.MatchAll();

    [CliCommand("sd", "compare_render", "Render scene objects side by side, each alone and framed, into one PNG. Default: every avatar with a CharacterSource next to its original", MainThreadRequired = true)]
    public static string CompareRender(
        [CliArg("rows", "Rows separated by ';', objects in a row by ',' (e.g. 'Marie_sum,UMA_Marie;Toko_sum,UMA_Toko'). Empty: original,avatar per CharacterSource")] string rows = "",
        [CliArg("output", "PNG path (absolute or relative to the project)")] string output = "Temp/compare_render.png",
        [CliArg("size", "Cell width,height in pixels")] string size = "256,320")
    {
        var list = new List<GameObject[]>();
        var missing = new List<string>();
        if (string.IsNullOrEmpty(rows))
        {
            foreach (var s in UnityEngine.Object.FindObjectsByType<CharacterSource>(FindObjectsInactive.Exclude).OrderBy(s => s.name))
                list.Add(new[] { s.original, s.gameObject });
        }
        else
        {
            foreach (string row in rows.Split(';'))
                list.Add(row.Split(',').Select(n => n.Trim()).Select(n => { var g = GameObject.Find(n); if (g == null) missing.Add(n); return g; }).ToArray());
        }
        if (list.Count == 0) return "ERROR: nothing to render";
        string[] wh = size.Split(',');
        int w = wh.Length > 0 && int.TryParse(wh[0], out int pw) ? pw : 256, h = wh.Length > 1 && int.TryParse(wh[1], out int ph) ? ph : 320;
        Texture2D sheet = UnityChan.Pipeline.IsolatedRender.Sheet(list, w, h, new Color(0.3f, 0.3f, 0.35f));
        string path = Path.IsPathRooted(output) ? output : Path.Combine(Path.GetDirectoryName(Application.dataPath), output);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, sheet.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(sheet);
        return path + "\n" + string.Join("\n", list.Select(r => string.Join(" | ", r.Select(g => g != null ? g.name : "(none)"))))
            + (missing.Count > 0 ? "\nnot found: " + string.Join(", ", missing) : "");
    }

    [CliCommand("sd", "repack_plan", "Dry run: base body from union of visible skin, per-model hide masks, cloth islands, other meshes and textures (writes nothing)", MainThreadRequired = true)]
    public static string RepackPlan(
        [CliArg("base", "Starter base model name")] string baseModel = "Utc_sum_humanoid",
        [CliArg("radius", "Max distance in units for two vertices to count as the same point")] string radius = "0.008",
        [CliArg("exclude", "Comma-separated model names to leave out")] string exclude = "Yuji,Jack")
    {
        float rad = 0.008f;
        float.TryParse(radius, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out rad);
        return UnityChan.Pipeline.RepackPlanner.Run(baseModel, rad, exclude);
    }

    [CliCommand("sd", "body_union", "Isolate exposed skin per model and union it onto a base model (read-only, no extrapolation)", MainThreadRequired = true)]
    public static string BodyUnion(
        [CliArg("base", "Base model name (the starter base; change later)")] string baseModel = "Utc_sum_humanoid",
        [CliArg("tolerance", "Skin colour distance (0..1 RGB) for texture-based classification")] string tolerance = "0.12",
        [CliArg("radius", "Max distance in units for two vertices to count as the same point")] string radius = "0.008",
        [CliArg("exclude", "Comma-separated model names to leave out (the male bodies)")] string exclude = "Yuji,Jack",
        [CliArg("band", "Height band size in units for the coverage report")] string band = "0.05",
        [CliArg("axis", "Up axis in model root space: x, y, z or auto")] string axis = "y")
    {
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        float tol = 0.12f, rad = 0.008f, bandSize = 0.05f;
        float.TryParse(tolerance, System.Globalization.NumberStyles.Float, ci, out tol);
        float.TryParse(radius, System.Globalization.NumberStyles.Float, ci, out rad);
        float.TryParse(band, System.Globalization.NumberStyles.Float, ci, out bandSize);
        int axisIndex = axis == "x" ? 0 : axis == "y" ? 1 : axis == "z" ? 2 : -1;
        return UnityChan.Pipeline.BodySkinUnion.Run(baseModel, tol, rad, exclude, bandSize, axisIndex);
    }

    [CliCommand("sd", "compare_bodies", "Compare skin geometry and rig across all SD models and group them into shape families", MainThreadRequired = true)]
    public static string CompareBodies(
        [CliArg("reference", "Reference model name")] string reference = "SD_unitychan_humanoid",
        [CliArg("threshold", "Family threshold in milli-units (1 unit = 1000)")] string threshold = "2",
        [CliArg("radius", "Max distance in units for two vertices to count as matching")] string radius = "0.02")
    {
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        float t = 2f, r = 0.02f;
        float.TryParse(threshold, System.Globalization.NumberStyles.Float, ci, out t);
        float.TryParse(radius, System.Globalization.NumberStyles.Float, ci, out r);
        return UnityChan.Pipeline.BodyShapeComparer.Run(reference, t, r);
    }

    [CliCommand("sd", "classify_garment", "Classify a mesh island or model into Shirt, LongShirt, Dress, Skirt, or Pants with UMA slot suggestions", MainThreadRequired = true)]
    public static string ClassifyGarment(
        [CliArg("path", "FBX asset path")] string path = "Assets/UnityChan/SD_Kohaku_chanz/Models/Utc_sum_humanoid.fbx",
        [CliArg("mesh", "Target mesh name")] string mesh = "_body_summer")
    {
        var prof = UnityChan.Pipeline.MeshTopologyProfiler.Profile(path, mesh);
        var report = new UnityChan.Pipeline.ClothingClassifier.ClassificationReport();

        var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var smrs = go.GetComponentsInChildren<SkinnedMeshRenderer>();
        var smr = smrs.FirstOrDefault(s => s.name == mesh || (s.sharedMesh != null && s.sharedMesh.name == mesh));
        Transform[] bones = smr != null ? smr.bones : new Transform[0];
        string modelName = Path.GetFileNameWithoutExtension(path);

        foreach (var island in prof.islands)
        {
            var classification = UnityChan.Pipeline.ClothingClassifier.Classify(modelName, island, bones);
            report.garments.Add(classification);
        }

        return JsonUtility.ToJson(report, true);
    }

    [CliCommand("sd", "extract_slots", "Extract segmented mesh islands into standalone Meshes and UMA SlotDataAssets from a recipe JSON or recipe file", MainThreadRequired = true)]
    public static string ExtractSlots(
        [CliArg("recipe", "JSON string or path to a recipe .json file")] string recipe)
    {
        if (string.IsNullOrEmpty(recipe))
        {
            return "{\"success\": false, \"message\": \"recipe argument is required.\"}";
        }

        string jsonContent = recipe;
        if (File.Exists(recipe))
        {
            jsonContent = File.ReadAllText(recipe);
        }

        var recipeObj = JsonUtility.FromJson<UnityChan.Pipeline.MeshExtractor.ExtractionRecipe>(jsonContent);
        if (recipeObj == null)
        {
            return "{\"success\": false, \"message\": \"Failed to parse recipe JSON.\"}";
        }

        var result = UnityChan.Pipeline.MeshExtractor.Extract(recipeObj);
        return JsonUtility.ToJson(result, true);
    }

    [CliCommand("sd", "profile_mesh", "Profile mesh topology, islands, material boundaries, and bone influences", MainThreadRequired = true)]
    public static string ProfileMesh(
        [CliArg("path", "FBX asset path (defaults to SD_unitychan_humanoid.fbx)")] string path = "Assets/UnityChan/SD Unity-chan 3D Model Data/Models/SD_unitychan_humanoid.fbx",
        [CliArg("mesh", "Target mesh name (defaults to _body)")] string mesh = "_body",
        [CliArg("tolerance", "Weld tolerance in meters (default 0.0005)")] string tolerance = "0.0005")
    {
        float tol = 0.0005f;
        float.TryParse(tolerance, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out tol);
        var report = UnityChan.Pipeline.MeshTopologyProfiler.Profile(path, mesh, tol);
        return JsonUtility.ToJson(report, true);
    }

    [CliCommand("sd", "analyze", "Analyze SD Unity-chan FBX models for UMA modular extraction", MainThreadRequired = true)]
    public static string AnalyzeModels([CliArg("filter", "Optional folder or model name filter")] string filter = "UnityChan")
    {
        var report = new AnalysisReport();
        report.timestamp = DateTime.UtcNow.ToString("o");

        string[] guids;
        if (string.IsNullOrEmpty(filter) || filter == "all")
        {
            guids = AssetDatabase.FindAssets("t:Model", new[] { "Assets/UnityChan" });
        }
        else
        {
            guids = AssetDatabase.FindAssets("t:Model " + filter, new[] { "Assets/UnityChan" });
        }

        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) && !path.EndsWith(".obj", StringComparison.OrdinalIgnoreCase))
                continue;

            var modelAnalysis = new ModelAnalysis
            {
                assetPath = path,
                assetGuid = guid
            };

            var objects = AssetDatabase.LoadAllAssetsAtPath(path);
            foreach (var obj in objects)
            {
                if (obj is Mesh mesh)
                {
                    var mInfo = new MeshInfo
                    {
                        meshName = mesh.name,
                        vertexCount = mesh.vertexCount,
                        triangleCount = mesh.triangles.Length / 3,
                        submeshCount = mesh.subMeshCount
                    };
                    for (int i = 0; i < mesh.blendShapeCount; i++)
                    {
                        mInfo.blendShapes.Add(mesh.GetBlendShapeName(i));
                    }
                    modelAnalysis.meshes.Add(mInfo);
                }
                else if (obj is Material mat)
                {
                    var matInfo = new MaterialInfo
                    {
                        materialName = mat.name,
                        shaderName = mat.shader != null ? mat.shader.name : "None"
                    };
                    if (mat.HasProperty("_MainTex") && mat.GetTexture("_MainTex") != null)
                    {
                        matInfo.textures.Add(AssetDatabase.GetAssetPath(mat.GetTexture("_MainTex")));
                    }
                    modelAnalysis.materials.Add(matInfo);
                }
            }

            modelAnalysis.isRigValid = modelAnalysis.meshes.Count > 0;
            report.models.Add(modelAnalysis);
        }

        return JsonUtility.ToJson(report, true);
    }
}
