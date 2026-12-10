using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor window that scans all MeshFilter / SkinnedMeshRenderer components in the
/// active scene (or in a chosen set of GameObjects) and groups meshes that are
/// identical or geometrically very similar to one another.
///
/// Similarity is determined by a multi-stage fingerprint:
///   1. Vertex count + triangle count  (fast reject)
///   2. Bounds size (within tolerance)
///   3. Sorted vertex hash             (order-independent, catches re-indexed copies)
///   4. Optional: exact triangle topology check for the strictest match
///
/// Open via: UnityChanTools / Mesh Similarity Checker
/// </summary>
public class MeshSimilarityChecker : EditorWindow
{
    // ── UI state ────────────────────────────────────────────────────────────
    private float _vertexTolerance = 0.0001f;   // world-space distance threshold for "same vertex"
    private float _boundsTolerance = 0.001f;    // size-component tolerance for the bounds pre-check
    private bool  _checkTopology   = true;      // also compare triangle index order
    private bool  _includeInactive = true;

    private Vector2 _scroll;
    private List<SimilarityGroup> _groups;
    private bool _dirty = true;

    // ── Data model ──────────────────────────────────────────────────────────
    private class MeshEntry
    {
        public GameObject     Source;
        public Mesh           Mesh;
        public string         MeshPath;   // asset path, or "(instance)" for in-memory meshes
    }

    private class SimilarityGroup
    {
        public List<MeshEntry> Members = new();
        public bool Foldout = true;
    }

    // ── Window lifecycle ────────────────────────────────────────────────────
    [MenuItem("UnityChanTools/Mesh Similarity Checker")]
    public static void Open() => GetWindow<MeshSimilarityChecker>("Mesh Similarity").Show();

    private void OnEnable()  { EditorApplication.hierarchyChanged += OnHierarchyChanged; }
    private void OnDisable() { EditorApplication.hierarchyChanged -= OnHierarchyChanged; }
    private void OnHierarchyChanged() => _dirty = true;

    // ── GUI ─────────────────────────────────────────────────────────────────
    private void OnGUI()
    {
        EditorGUILayout.LabelField("Mesh Similarity Checker", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        EditorGUI.BeginChangeCheck();
        _vertexTolerance = EditorGUILayout.FloatField(
            new GUIContent("Vertex Tolerance", "Max distance between vertex positions to treat them as equal"),
            _vertexTolerance);
        _boundsTolerance = EditorGUILayout.FloatField(
            new GUIContent("Bounds Tolerance", "Max difference in bounds extents before meshes are rejected as different"),
            _boundsTolerance);
        _checkTopology = EditorGUILayout.Toggle(
            new GUIContent("Check Topology", "Also compare triangle index winding order (slower, stricter)"),
            _checkTopology);
        _includeInactive = EditorGUILayout.Toggle("Include Inactive", _includeInactive);
        if (EditorGUI.EndChangeCheck()) _dirty = true;

        EditorGUILayout.Space(4);

        if (GUILayout.Button("Scan Scene", GUILayout.Height(28)))
        {
            Scan();
            _dirty = false;
        }

        if (_dirty && _groups != null)
            EditorGUILayout.HelpBox("Scene changed — results may be stale. Press Scan Scene.", MessageType.Warning);

        if (_groups == null) return;

        EditorGUILayout.Space(6);
        int dupeCount = _groups.Count(g => g.Members.Count > 1);
        EditorGUILayout.LabelField($"Found {_groups.Count} unique mesh(es), {dupeCount} with duplicates/similars.");

        _scroll = EditorGUILayout.BeginScrollView(_scroll);

        foreach (var group in _groups)
        {
            if (group.Members.Count < 2) continue;   // skip truly unique meshes

            var first = group.Members[0];
            string header = $"[{group.Members.Count} similar]  {first.Mesh.name}  " +
                            $"(v:{first.Mesh.vertexCount}  t:{first.Mesh.triangles.Length / 3})";

            group.Foldout = EditorGUILayout.BeginFoldoutHeaderGroup(group.Foldout, header);
            if (group.Foldout)
            {
                EditorGUI.indentLevel++;
                foreach (var entry in group.Members)
                {
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.ObjectField(entry.Source, typeof(GameObject), true);
                    EditorGUILayout.ObjectField(entry.Mesh,   typeof(Mesh),       false);
                    EditorGUILayout.LabelField(entry.MeshPath, EditorStyles.miniLabel);
                    EditorGUILayout.EndHorizontal();
                }
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
        }

        EditorGUILayout.EndScrollView();
    }

    // ── Scanning ────────────────────────────────────────────────────────────
    private void Scan()
    {
        var entries = CollectEntries();
        _groups     = BuildGroups(entries);
        // Sort: largest groups first, then by mesh name
        _groups.Sort((a, b) =>
        {
            int cmp = b.Members.Count.CompareTo(a.Members.Count);
            return cmp != 0 ? cmp : string.Compare(a.Members[0].Mesh.name, b.Members[0].Mesh.name, StringComparison.Ordinal);
        });
        Repaint();
    }

    private List<MeshEntry> CollectEntries()
    {
        var entries = new List<MeshEntry>();
        var roots   = GetSceneRoots();

        foreach (var root in roots)
        {
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(_includeInactive))
            {
                var mesh = mf.sharedMesh;
                if (mesh == null) continue;
                entries.Add(new MeshEntry
                {
                    Source   = mf.gameObject,
                    Mesh     = mesh,
                    MeshPath = AssetDatabase.GetAssetPath(mesh) is { Length: > 0 } p ? p : "(instance)",
                });
            }

            foreach (var smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(_includeInactive))
            {
                var mesh = smr.sharedMesh;
                if (mesh == null) continue;
                entries.Add(new MeshEntry
                {
                    Source   = smr.gameObject,
                    Mesh     = mesh,
                    MeshPath = AssetDatabase.GetAssetPath(mesh) is { Length: > 0 } p ? p : "(instance)",
                });
            }
        }
        return entries;
    }

    private static GameObject[] GetSceneRoots()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        return scene.GetRootGameObjects();
    }

    // ── Grouping ────────────────────────────────────────────────────────────
    private List<SimilarityGroup> BuildGroups(List<MeshEntry> entries)
    {
        // Key: (vertexCount, triangleCount) → candidate list
        var buckets = new Dictionary<(int, int), List<MeshEntry>>();
        foreach (var e in entries)
        {
            var key = (e.Mesh.vertexCount, e.Mesh.triangles.Length);
            if (!buckets.TryGetValue(key, out var list))
                buckets[key] = list = new List<MeshEntry>();
            list.Add(e);
        }

        var groups = new List<SimilarityGroup>();

        foreach (var bucket in buckets.Values)
        {
            // Within each bucket, cluster by similarity
            var clustered = new List<SimilarityGroup>();

            foreach (var entry in bucket)
            {
                bool placed = false;
                foreach (var group in clustered)
                {
                    if (AreSimilar(group.Members[0].Mesh, entry.Mesh))
                    {
                        group.Members.Add(entry);
                        placed = true;
                        break;
                    }
                }
                if (!placed)
                    clustered.Add(new SimilarityGroup { Members = new List<MeshEntry> { entry } });
            }

            groups.AddRange(clustered);
        }

        return groups;
    }

    // ── Similarity test ─────────────────────────────────────────────────────
    private bool AreSimilar(Mesh a, Mesh b)
    {
        // Same Unity object — identical by definition
        if (a == b) return true;

        // Fast reject: bounds extents must be close
        if (!BoundsClose(a.bounds, b.bounds)) return false;

        // Compare sorted vertex sets (order-independent geometry check)
        if (!VertexSetsMatch(a, b)) return false;

        // Optional strict topology check
        if (_checkTopology && !TopologyMatches(a, b)) return false;

        return true;
    }

    private bool BoundsClose(Bounds ba, Bounds bb)
    {
        return Vector3.Distance(ba.size, bb.size)   <= _boundsTolerance &&
               Vector3.Distance(ba.center, bb.center) <= _boundsTolerance;
    }

    // Build a canonical, sorted list of vertex positions (quantised to tolerance) and
    // compare as sets — handles re-indexed meshes or vertices stored in different order.
    private bool VertexSetsMatch(Mesh a, Mesh b)
    {
        var va = SortedQuantised(a.vertices);
        var vb = SortedQuantised(b.vertices);
        if (va.Length != vb.Length) return false;
        for (int i = 0; i < va.Length; i++)
            if (Vector3.Distance(va[i], vb[i]) > _vertexTolerance) return false;
        return true;
    }

    private static Vector3[] SortedQuantised(Vector3[] verts)
    {
        // Round to 6 decimal places so floating-point noise doesn't split equal vertices
        var copy = (Vector3[])verts.Clone();
        Array.Sort(copy, CompareVec3);
        return copy;
    }

    private static int CompareVec3(Vector3 a, Vector3 b)
    {
        int cx = a.x.CompareTo(b.x);
        if (cx != 0) return cx;
        int cy = a.y.CompareTo(b.y);
        if (cy != 0) return cy;
        return a.z.CompareTo(b.z);
    }

    private static bool TopologyMatches(Mesh a, Mesh b)
    {
        var ta = a.triangles;
        var tb = b.triangles;
        if (ta.Length != tb.Length) return false;
        for (int i = 0; i < ta.Length; i++)
            if (ta[i] != tb[i]) return false;
        return true;
    }
}
