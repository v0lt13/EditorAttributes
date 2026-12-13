using UnityEngine;

namespace EditorAttributes
{
    /// <summary>
    /// Attribute to display a dropdown of animator state paths, e.g. for Animator.Play()
    /// </summary>
    public class AnimatorStateDropdownAttribute : PropertyAttribute
    {
        public string AnimatorFieldName { get; }

        /// <summary>
        /// Attribute to display a dropdown of animator state paths
        /// </summary>
        /// <param name="animatorFieldName">The Animator or RuntimeAnimatorController from which to get the states</param>
        public AnimatorStateDropdownAttribute(string animatorFieldName = "") => AnimatorFieldName = animatorFieldName;
    }
}
