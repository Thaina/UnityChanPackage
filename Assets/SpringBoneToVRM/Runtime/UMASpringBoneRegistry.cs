using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpringBoneToVRM
{
    // Spring bone setups per UMA race and wardrobe recipe, so an avatar gets the springs and colliders of what it wears.
    [CreateAssetMenu(menuName = "Spring Bones/UMA Spring Bone Registry")]
    public class UMASpringBoneRegistry : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            [Tooltip("Race name or wardrobe recipe name.")]
            public string key;
            public SpringBoneSetupAsset setup;
        }

        public List<Entry> entries = new List<Entry>();

        public IEnumerable<SpringBoneSetupAsset> For(string key) =>
            entries.Where(e => e.key == key && e.setup != null).Select(e => e.setup);

        public void Set(string key, SpringBoneSetupAsset setup)
        {
            entries.RemoveAll(e => e.key == key);
            if (setup != null) entries.Add(new Entry { key = key, setup = setup });
        }
    }
}
