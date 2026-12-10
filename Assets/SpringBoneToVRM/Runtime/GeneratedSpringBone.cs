using System.Collections.Generic;
using UnityEngine;

namespace SpringBoneToVRM
{
    // Marks spring bone components created by SpringBoneSetupApplier, so a rebuild removes exactly those.
    [AddComponentMenu("")]
    public class GeneratedSpringBone : MonoBehaviour
    {
        public List<Component> created = new List<Component>();
        // The whole GameObject was created by the applier (a tail bone or the VRM 0.x holder).
        public bool createdObject;
    }
}
