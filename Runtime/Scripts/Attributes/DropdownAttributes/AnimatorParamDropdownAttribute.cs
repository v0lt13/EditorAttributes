using UnityEngine;

namespace EditorAttributes
{
    /// <summary>
    /// Attribute to display a dropdown of animator parameters.
    /// </summary>
    public class AnimatorParamDropdownAttribute : PropertyAttribute
    {
        public string AnimatorFieldName { get; }

        /// <summary>
        /// Attribute to display a dropdown of animator parameters.
        /// </summary>
        /// <param name="animatorFieldName">The Animator or RuntimeAnimatorController from which to get the parameters</param>
        public AnimatorParamDropdownAttribute(string animatorFieldName = "") => AnimatorFieldName = animatorFieldName;
    }
}