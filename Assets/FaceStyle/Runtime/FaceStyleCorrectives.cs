using System.Collections.Generic;
using UMA;
using UMA.CharacterSystem;
using UnityEngine;

// Expression correctives of a merged style face. An expression looks different on each face style, so the merged face carries,
// per expression and style component, a blendshape "<expression>@<styleDna>" holding the change of that expression per unit of
// the component. UMA DNA can only drive a shape from DNA, not from another shape's weight, so this component sets
//   weight("<expression>@<styleDna>") = weight("<expression>") * (2 * styleDna - 1)
// every frame after whatever animates the expressions.
[ExecuteAlways]
[DisallowMultipleComponent]
[DefaultExecutionOrder(10000)]
[RequireComponent(typeof(DynamicCharacterAvatar))]
public class FaceStyleCorrectives : MonoBehaviour
{
    public const char Separator = '@';

    struct Link
    {
        public SkinnedMeshRenderer renderer;
        public int corrective, expression, style;
    }

    readonly List<Link> links = new List<Link>();
    readonly List<DnaSetter> style = new List<DnaSetter>();
    // UMA's edit-time builds replace the renderer mesh without raising OnCharacterUpdated; a new mesh means relink.
    readonly List<(SkinnedMeshRenderer renderer, Mesh mesh)> seen = new List<(SkinnedMeshRenderer, Mesh)>();
    UMAData hooked;

    public int LinkCount => links.Count;

    void OnEnable()
    {
        Hook();
        Rebuild();
#if UNITY_EDITOR
        if (!Application.isPlaying) UnityEditor.EditorApplication.update += EditorTick;
#endif
    }

    void OnDisable()
    {
        Unhook();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.update -= EditorTick;
#endif
    }

#if UNITY_EDITOR
    void EditorTick()
    {
        if (this == null) return;
        Hook();
        Apply();
    }
#endif

    void LateUpdate()
    {
        Hook();
        Apply();
    }

    void Hook()
    {
        var avatar = GetComponent<DynamicCharacterAvatar>();
        UMAData data = avatar != null ? avatar.umaData : null;
        if (data == hooked) return;
        Unhook();
        hooked = data;
        if (hooked != null) hooked.OnCharacterUpdated += OnUpdated;
        Rebuild();
    }

    void Unhook()
    {
        if (hooked != null) hooked.OnCharacterUpdated -= OnUpdated;
        hooked = null;
    }

    void OnUpdated(UMAData data) => Rebuild();

    // Finds the corrective shapes on the avatar's renderers and reads the style DNA.
    public void Rebuild()
    {
        links.Clear();
        style.Clear();
        seen.Clear();
        var avatar = GetComponent<DynamicCharacterAvatar>();
        if (avatar == null || avatar.umaData == null) return;
        Dictionary<string, DnaSetter> dna = avatar.GetDNA();
        var styleIndex = new Dictionary<string, int>();
        foreach (SkinnedMeshRenderer r in avatar.umaData.GetRenderers())
        {
            Mesh m = r != null ? r.sharedMesh : null;
            seen.Add((r, m));
            if (m == null) continue;
            var byName = new Dictionary<string, int>();
            for (int i = 0; i < m.blendShapeCount; i++)
            {
                string n = m.GetBlendShapeName(i);
                byName[n] = i;
                int dot = n.LastIndexOf('.');
                if (dot >= 0 && !byName.ContainsKey(n.Substring(dot + 1))) byName[n.Substring(dot + 1)] = i;
            }
            for (int i = 0; i < m.blendShapeCount; i++)
            {
                string n = m.GetBlendShapeName(i);
                int at = n.LastIndexOf(Separator);
                if (at <= 0) continue;
                string expression = n.Substring(0, at), dnaName = n.Substring(at + 1);
                if (!byName.TryGetValue(expression, out int source) || !dna.TryGetValue(dnaName, out DnaSetter setter)) continue;
                if (!styleIndex.TryGetValue(dnaName, out int s))
                {
                    styleIndex[dnaName] = s = style.Count;
                    style.Add(setter);
                }
                links.Add(new Link { renderer = r, corrective = i, expression = source, style = s });
            }
        }
        Apply();
    }

    bool MeshChanged()
    {
        if (hooked == null) return false;
        SkinnedMeshRenderer[] rs = hooked.GetRenderers();
        if (rs == null || rs.Length != seen.Count) return true;
        for (int i = 0; i < rs.Length; i++)
            if (rs[i] != seen[i].renderer || (rs[i] != null && rs[i].sharedMesh != seen[i].mesh)) return true;
        return false;
    }

    void Apply()
    {
        if (MeshChanged()) { Rebuild(); return; }
        foreach (Link l in links)
        {
            if (l.renderer == null) continue;
            float s = 2f * style[l.style].Get() - 1f;
            l.renderer.SetBlendShapeWeight(l.corrective, l.renderer.GetBlendShapeWeight(l.expression) * s);
        }
    }
}
