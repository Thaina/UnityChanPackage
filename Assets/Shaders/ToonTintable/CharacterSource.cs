using UnityEngine;

// Records which character a generated avatar was built from and which scene object is its original, so tools that
// compare or match the avatar to its original look it up here instead of guessing from object names.
[DisallowMultipleComponent]
public class CharacterSource : MonoBehaviour
{
    [Tooltip("Character entry name in the CharacterCatalog.")]
    public string model;
    [Tooltip("The original model in the scene (may be empty if it is not in the scene).")]
    public GameObject original;
}
