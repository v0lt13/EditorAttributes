using UnityEngine;

namespace EditorAttributes
{
    public abstract class AnimatorDropdownAttribute : PropertyAttribute
    {
        public string AnimatorFieldName { get; }

        protected AnimatorDropdownAttribute(string fieldName) => AnimatorFieldName = fieldName;
    }

    /// <summary>
    /// Attribute to display a dropdown of animator state names (valid targets for Animator.Play)
    /// </summary>
    public class AnimatorStateDropdownAttribute : AnimatorDropdownAttribute
    {
        /// <summary>
        /// Attribute to display a dropdown of animator state names (valid targets for Animator.Play)
        /// </summary>
        /// <param name="fieldName">The Animator or RuntimeAnimatorController field to pull the state names from</param>
        public AnimatorStateDropdownAttribute(string fieldName = "") : base(fieldName) { }
    }

    /// <summary>
    /// Attribute to display a dropdown of animator parameters
    /// </summary>
    public class AnimatorParamDropdownAttribute : AnimatorDropdownAttribute
    {
        /// <summary>
        /// Attribute to display a dropdown of animator parameters
        /// </summary>
        /// <param name="fieldName">The Animator or RuntimeAnimatorController field to pull the parameters from</param>
        public AnimatorParamDropdownAttribute(string fieldName = "") : base(fieldName) { }
    }
}