using UnityEngine;
using EditorAttributes;

namespace EditorAttributesSamples
{
    [HelpURL("https://editorattributesdocs.readthedocs.io/en/latest/Attributes/DropdownAttributes/animatorstatedropdown.html")]
    public class AnimatorStateDropdownSample : MonoBehaviour
    {
        [Header("AnimatorStateDropdown Attribute:")]
        [SerializeField] private Animator animator;
        [SerializeField, AnimatorStateDropdown] private int stateHash;
        [SerializeField, AnimatorStateDropdown(nameof(animator))] private string statePath;
    }
}
