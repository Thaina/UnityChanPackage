# UnityChanPackage – pipeline knowledge base

Unity 7000.0.0a16, URP, UMA 3.1.7, UniVRM (VRM10).

## 1. Purpose (from README.md)

- Make all 15 SD Unity-chan FBX models "easier to be managed and utilized in newer version of unity", maintained in git, eventually as a UPM package.
- README TODO list that the pipeline works toward:
  - "Modified fbx to split apart face mesh, head/hair mesh, body mesh, accessories mesh. Because all girls body was actually the same 2 models" (summer + winter body).
  - "Reorganize parts in texture. Implementing system to change skin color and cloth dyed".
  - "Making all the assets become complete modular system".
  - "Convert UnityChanSpringBone into newer system. Such as VRM" (done: VRM10 springs).
  - "Reconfigure spring bone collider correctly", "Find animation for SD male character", "become UPM package".
- Design rules that follow from it:
  - **Skin belongs to the shared race body** (one texture/mask, one skin colour for everyone); characters contribute **head + cloth only**; everything is swappable (UMA wardrobe).
  - The race skin is the **union** of every model's skin; a character's cloth is cut against it (§4, union planner rules).
  - Shape differences of the skin go into **body DNA** (§5), face differences into face style DNA (§6); never into outfit geometry.
  - Outfits that are the same mesh/texture across characters are **shared outfits**; per-character differences that are only painted skin become a skin tint.

## 2. Data: `Assets/Editor/Pipeline/CharacterCatalog.asset`

| Shared body | Source | Race | Folder | Mode |
|---|---|---|---|---|
| female `body` | `Utc_sum_humanoid.fbx` | `SD_Female_Pilot` | `UMA_Content/Pilot_Summer` | submesh split (`outfitPerCharacter=0`), dress recipe `Utc_Summer_Dress`, shared outfit `Utc_Winter_Dress` (`Utc_win_humanoid.fbx`) |
| `maleBody` | `Jack.FBX` | `SD_Male` | `UMA_Content/Male_Body` | clothed body (`outfitPerCharacter=1`) |

Characters (all `head=1`): female Utc, Misaki, Yuko, Marie, Toko, Akaza, SDUnitychan (`ownOutfit`) → `Female_Heads`; male Yuji, Jack → `Male_Heads`.
Shared tintable materials: `SB_Skin→TT_Skin`, `SB_Clothes→TT_Clothes` (plus `WB_Clothes→TT_WB_Clothes` for the winter dress).

## 3. Build flow (`sd` CLI in `Assets/Editor/SDPipelineCliCommands.cs`)

Order: `pilot_build` / `body_build` → `skin_union --race R` → `outfit_build --race R` → `body_style_build --race R` → `model_build --model X` → respawn → `tint_match`. Race builders reset the base recipe, so every later step must be re-run after them.

1. **Analysis (read-only, no builder consumes them):** `analyze`, `profile_mesh`, `classify_garment`, `extract_slots` (writes `ExtractedSlots/`, unused), `compare_bodies`, `body_union`, `repack_plan`, `face_analyze`.
2. **Races:**
   - `pilot_build` → `PilotBuilder.Build`: Utc summer body; submesh 2 = skin → `SD_Skin_arms/legs/neck` (BaseSkin), submeshes 0,1 → `Utc_Summer_Dress` (Outfit, wardrobe Chest). Own race code (not `SaveRace`). wardrobeSlots `{None, Chest}`.
   - `body_build` → `ClothedBodyBuilder.Build`: Jack body; skin = Jack's skin by the union rules (`BodyStyleBuilder.SkinVertices` = `BodySkinUnion.Analyze`, all-skin triangles) → `SD_Male_Skin` (BaseSkin). Weights moved to human bones (`ToHumanBones`).
   - `skin_union --race R` → `ClothedBodyBuilder.BuildUnion`: skin an own-outfit character or shared outfit has beyond the race's own slots (`CutOutfit raceOnly`) → BaseSkin slot `<race>_SkinUnion_<model>`, built at the race rest pose (`PoseOnRace`), weights on human bones, race skin overlay, every UV at the plainest lit skin texel of the race texture (`PlainSkinUv`). The base character's dress (`body.dressRecipe`) hides each union slot fully (`<dress>_Hide_<slot>`).
   - `outfit_build --race R` → `ClothedBodyBuilder.BuildOutfits`: shared outfits (`SharedBody.outfits`, same skeleton as the race) cut against all race skin slots like an own outfit → one slot per material, one hide per base slot, Chest wardrobe recipe. `model_spawn --outfit <name>` wears one; the default stays the dress recipe.
   - `body_style_build --race R` → `BodyStyleBuilder.Build`: body DNA (§5).
3. **Characters:** `model_build --model X` → `ModelRaceBuilder.BuildHead`: Face/Eye/Hair/Accessory slots + recipes; bones resting differently from the race get `<prefix>_` names.
   - Own outfit (`CharacterCatalog.OwnOutfit`: every character on a clothed shared body, plus characters with `Character.ownOutfit`): `ClothedBodyBuilder.CutOutfit` (§4) against **all** BaseSkin slots of the race → `<prefix>_Outfit` (one slot per source submesh/material; skin beyond the race stays in it with a WARNING to run `skin_union`), accessories, one `MeshHideAsset <prefix>_Outfit_Hide_<baseSlot>` per base skin slot, `<prefix>_SkinUV` mesh. Outfit/accessory slots of an earlier build that are not made again are deleted and unindexed.
   - Accessory = a separate piece (position-welded island of the whole body) with **no skin**, skinned to a non-human bone the main piece does not use (e.g. Jack's Necklace and wrist band, SD Unity-chan's acce_00; SD Unity-chan's stockings are not, they hold thigh skin).
   - Other female characters' body meshes are **skipped** (`PartRole` returns null for "body"): they wear the shared outfits.
   - Builders keep tint conversion: `ModelRaceBuilder.Overlay` leaves an existing `UMAMat_*` on its tintable twin.
4. **Spawn:** `model_spawn --model X [--style true] [--outfit <name>]` → avatar `UMA_X` + `OriginalTintMatcher.Match` + `SpringBoneStep.Attach` (+ `FaceStyleCorrectives` with style).
5. **Springs:** `spring_extract --model X` (needs original + UMA avatar in scene) → `spring_split` → registry; rebuild/respawn so collider helper bones exist.
6. **Tint:** `tint_convert` (selection) → `TintableMaterials.Convert` + `HeadTintMaskBuilder.ApplyToAvatar` + `OriginalTintMatcher.Match`; `tint_match` resyncs colours.
7. **Face style:** `face_analyze` → `face_build --race R` → `model_spawn --style true`.
8. **Verify:** `model_compare`, `compare_render`, `pilot_compare/diagnose/test`.

## 4. Skin vs outfit (union rules)

- **Skin test** (`BodySkinUnion.Analyze`, per vertex): a vertex of any triangle with a "skin" material is skin; otherwise texture: most common hand colour within RGB 0.12 → UV-island majority → **palette** (every colour on the hand's skin islands, lit + shade, within 0.12) → UV-island majority again.
  - Materials come from the **original** in the scene (`ModelRaceBuilder.MaterialMap`, scene object over prefabs): prefabs may use a variant material (e.g. SD Unity-chan's single-material 3D-as-2D one).
- **Cut** (`ClothedBodyBuilder.CutOutfit`, radius **8 mm**, `Radius`), on the race skeleton with the race skin morphed by the character's body DNA:
  - skin = all 3 corners skin and within 8 mm of the race skin → drawn by the race;
  - own skin = all corners skin but off the race skin → belongs in the race union (`skin_union`);
  - outfit = the rest.
- **Hide:** per base slot, base triangles not within 8 mm of the character's own skin.
- The female race skin itself is `PilotBuilder`'s submesh 2; characters are cut against it like on the male race.
- Union slots draw with the race skin material (tint mask R = 1) and carry no painted detail (one plain texel, toon lighting only).
- `body_union` / `repack_plan` (`RepackPlanner`) report the same rules as a dry run (visible/hidden counts).

## 5. Body shape

- **Body DNA** (`BodyStyleBuilder`, `body_style_build`): every other character's skin (baked on the race skeleton) → per base-skin vertex closest own-skin point (30 mm, facing normals; harmonic fill elsewhere) → PCA → `BodyStyleN_pos/_neg` blendshapes on the BaseSkin slots, DNA `BodyStyle` + `<race>_BodyStyleConverter`, presets in `UMA_Content/BodyStyle/<race>/<race>_BodyStyleSet.asset`; `model_spawn` preloads the preset (`keepPredefinedDNA`). A race whose characters all match the base gets no body style (any earlier one is removed). SD_Male has one; SD_Female_Pilot has none (every girl's skin is Utc's).
- Correspondence rules:
  - own body baked with human bones **and the frame above them** at the race rest (`PoseOnRace`; models rotate different root bones);
  - a base vertex follows the character only where the character shows it (on a base triangle with all corners within 8 mm of its own skin, the cut's hide rule) and its closest point on the **whole** body is skin (else filled from neighbours);
  - a point within 0.5 mm is accepted whatever the normals (finger tips);
  - a body within **2 mm** (`SameShape`) of the base everywhere is the base shape (above seam noise, below the smallest real difference).
- `PilotBuilder.PoseRig` (used by `RigCopy`) applies the importer's stored skeleton to human bones and the frame above them only; helper bones below them keep the FBX rest the mesh is bound to (some models store helper bones under a different parent, e.g. Marie/Toko's `J_L_knee`, and applying them moves the mesh).
- `compare_bodies` measures mean shape distance and overlap between two bodies (bind pose).

## 6. Face style (`FaceStyleAnalyzer`, `FaceStyleBuilder`, `Assets/FaceStyle/Runtime`)

- Per race: base face (female Utc, male Jack); correspondence by shared UV or closest 3D (+ weld, island matching, re-targeting); PCA → `FaceStyleN` DNA blendshapes `_pos/_neg` on merged slot `<race>_StyleFace[_i]`; expression correctives `<expr>@FaceStyleN`; converter `<race>_FaceStyleConverter` attached to the race (`AttachTo`, also called by builders).
- Per character wardrobe `<prefix>_StyleFace`: merged slot(s) + own overlay + `<prefix>_StyleFeatures` (own feature triangles, own overlay) + own eye slot. Different UV layouts (Yuji) get textures re-baked onto base UVs (`RebakeTexture`, incl. tint mask & line mask) in `UMA_Content/FaceStyle/<race>/`.
- `face_build` deletes/recreates slot assets → style avatars in the scene must be respawned.

## 7. Tint (`Assets/Shaders/ToonTintable`, `HeadTintMaskBuilder`, `OriginalTintMatcher`)

- Shader (`URP/UniversalToonInput.hlsl` `ApplyToonTint`): `skin = mask.R*_SkinWeight`, `hair = mask.G*_HairWeight*(1-skin)`; `tint = lerp(cloth, _SkinTint/_SkinReference, skin)` then `lerp(tint, _HairTint/_HairReference, hair)`; `albedo*tint` (also shade maps). `_HeadDetail` materials use `headDetailColor` as the "cloth" colour.
- `ToonTintAvatar` (runtime): per-submesh MaterialPropertyBlock with skin/hair/cloth colours; re-applied after every UMA build.
- Masks (`HeadTintMaskBuilder.ApplyToAvatar`): for textures drawn by Face/Hair/BaseSkin slots; R = 1 on BaseSkin UVs (skin by the union rules, shading included), face UV ∩ colour near the median skin; G = hair UV ∩ hue near hair; eyes excluded; dilated 3 px. Shared female materials keep `TintMask_Body`.
  - Outfit-only textures get no colour-based mask by design: skin must come from the race (§1); skin a character has beyond the race goes into the race (`skin_union`), not into an outfit mask.
- `OriginalTintMatcher.Match`: skin colour from `<prefix>_SkinUV` / original body; sets every masked material's `_SkinReference` to it so default = painted look.

## 8. Spring bones

`SpringBoneStep` (extract → split into race / dress / hair / outfit setups) + `UMASpringBoneRegistry` + runtime `UMASpringBones` (re-applies VRM10 springs after each UMA build; package `com.unity.springbone` is a local package, see `Packages/manifest.json`).

## 9. Known issues / risks

- Shared outfits other than the summer dress have no spring setup yet (`spring_extract` needs an avatar wearing them).
- `tint_convert` regenerates the avatar (drops the style-face wardrobe) and `ApplyToAvatar` regenerates face masks over re-baked style-face masks.
- `ToHumanBones` weights on male base skin vs original weights on outfit → possible seam differences (not verified).
- Re-running `pilot_build` resets race wardrobeSlots to `{None, Chest}` until `model_build`.
- Dead/unused: `ModelRaceBuilder` own-race path, `MeshExtractor` output, `ClothingClassifier`/`MeshTopologyProfiler` reports, `MeshSimilarityChecker`; stale help texts (`model_spawn` "Utc, Misaki, Yuko", catalog `head` tooltip).

## 10. Source model facts

- Utc/Misaki/Yuko: identical `_body_summer` / `_body_winter` meshes and `body_sum` / `body_win` textures.
- Marie/Toko: own mesh assets, same surface and the **same** texture files.
- Akaza: same surface; `akaza_bodyS/W` differ only in painted skin, clothes identical → shared outfits + skin tint (`akaza_bodyS/W` only give `OriginalTintMatcher` her skin colour).
- SD Unity-chan (humanoid): own outfit and atlas `utc_all2` (`def_mat` cloth + `skin_mat` skin); her body surface matches Utc's, but her bare shoulders/upper arms/thigh tops are where Utc is clothed → race skin union, hidden under the other girls' dresses.
- Winter and summer bodies of one girl have the same skin surface; by the union rules the winter dress, Marie, Toko, Misaki and Yuko add no skin beyond Utc summer.
- Jack/Yuji: Yuji's skin matches Jack's except a small union part; their shapes differ (male body DNA).

## 11. Working notes

- Unity CLI: `unity command <group> <cmd> --project-path <repo>`; after C# edits run `script recompile` and poll `script recompile_status` until completed before running builders. If it answers `up_to_date` after an edit, Unity missed the change: `AssetDatabase.ImportAsset(path, ForceUpdate)` and wait again (check `Library/ScriptAssemblies/Assembly-CSharp-Editor.dll` is newer than the source).
- Masks of one avatar can be rebuilt without `tint_convert`: `HeadTintMaskBuilder.ApplyToAvatar(avatar.umaData, log)`.
- Scene `Assets/Scenes/AllCharacters.unity` holds the originals the builders read (materials, springs, tint colours).
