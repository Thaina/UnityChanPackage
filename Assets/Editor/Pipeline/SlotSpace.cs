using UnityEngine;

namespace UnityChan.Pipeline
{
    // UMA treats slot vertices as being in the avatar root's space: it builds the renderer's localBounds straight from
    // them (rotating only when RaceData.FixupRotations is on). FBX meshes from Max/Blender sit under a node rotated
    // 270 degrees on X, so their mesh space is Z-up while the avatar is Y-up; left as is, the bounds lie on their side.
    // Moving the vertices into root space and folding the inverse into the bind poses keeps skinning identical.
    public static class SlotSpace
    {
        // meshToRoot: the mesh's space expressed in the root's space (root.worldToLocalMatrix * renderer.localToWorldMatrix).
        public static void ToRootSpace(Mesh mesh, Matrix4x4 meshToRoot)
        {
            Matrix4x4 rootToMesh = meshToRoot.inverse;
            // Directions use the inverse transpose so non-uniform scale stays correct.
            Matrix4x4 normalMatrix = rootToMesh.transpose;

            Vector3[] v = mesh.vertices;
            for (int i = 0; i < v.Length; i++) v[i] = meshToRoot.MultiplyPoint3x4(v[i]);
            mesh.vertices = v;

            Vector3[] n = mesh.normals;
            if (n.Length == v.Length)
            {
                for (int i = 0; i < n.Length; i++) n[i] = normalMatrix.MultiplyVector(n[i]).normalized;
                mesh.normals = n;
            }

            Vector4[] t = mesh.tangents;
            if (t.Length == v.Length)
            {
                for (int i = 0; i < t.Length; i++)
                {
                    Vector3 d = meshToRoot.MultiplyVector(t[i]).normalized;
                    t[i] = new Vector4(d.x, d.y, d.z, t[i].w);
                }
                mesh.tangents = t;
            }

            if (mesh.blendShapeCount > 0)
            {
                int count = mesh.blendShapeCount;
                var names = new string[count];
                var weights = new float[count][];
                var dv = new Vector3[count][][]; var dn = new Vector3[count][][]; var dt = new Vector3[count][][];
                for (int s = 0; s < count; s++)
                {
                    names[s] = mesh.GetBlendShapeName(s);
                    int frames = mesh.GetBlendShapeFrameCount(s);
                    weights[s] = new float[frames];
                    dv[s] = new Vector3[frames][]; dn[s] = new Vector3[frames][]; dt[s] = new Vector3[frames][];
                    for (int f = 0; f < frames; f++)
                    {
                        weights[s][f] = mesh.GetBlendShapeFrameWeight(s, f);
                        dv[s][f] = new Vector3[v.Length]; dn[s][f] = new Vector3[v.Length]; dt[s][f] = new Vector3[v.Length];
                        mesh.GetBlendShapeFrameVertices(s, f, dv[s][f], dn[s][f], dt[s][f]);
                        for (int i = 0; i < v.Length; i++)
                        {
                            dv[s][f][i] = meshToRoot.MultiplyVector(dv[s][f][i]);
                            dn[s][f][i] = normalMatrix.MultiplyVector(dn[s][f][i]);
                            dt[s][f][i] = meshToRoot.MultiplyVector(dt[s][f][i]);
                        }
                    }
                }
                mesh.ClearBlendShapes();
                for (int s = 0; s < count; s++)
                    for (int f = 0; f < weights[s].Length; f++)
                        mesh.AddBlendShapeFrame(names[s], weights[s][f], dv[s][f], dn[s][f], dt[s][f]);
            }

            Matrix4x4[] bind = mesh.bindposes;
            for (int i = 0; i < bind.Length; i++) bind[i] = bind[i] * rootToMesh;
            mesh.bindposes = bind;

            mesh.RecalculateBounds();
        }
    }
}
