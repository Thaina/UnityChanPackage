using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Asset-folder helpers shared by the pipeline builders.
    public static class AssetUtil
    {
        // Creates every missing folder along an "Assets/..." path.
        public static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }

        // Writes an asset to folder/file, replacing whatever is there. The folder is created if missing.
        public static T Save<T>(T asset, string folder, string file) where T : Object
        {
            EnsureFolder(folder);
            string path = folder + "/" + file;
            if (AssetDatabase.LoadAssetAtPath<Object>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
