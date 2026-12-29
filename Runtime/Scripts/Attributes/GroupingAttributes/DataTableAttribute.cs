using UnityEngine;

namespace EditorAttributes
{
    /// <summary>
    /// Attribute to draw the members of a serialized struct or class in a table instead of a dropdown.
    /// </summary>
    public class DataTableAttribute : PropertyAttribute
    {
        /// <summary>
        /// Attribute to draw the members of a serialized struct or class in a table instead of a dropdown.
        /// </summary>
        public DataTableAttribute() : base(true) { }
    }
}
