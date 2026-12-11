using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using EditorAttributes.Editor.Utility;

namespace EditorAttributes.Editor
{
    [CustomPropertyDrawer(typeof(ColorFieldAttribute))]
    public class ColorFieldDrawer : PropertyDrawerBase
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var colorFieldAttribute = attribute as ColorFieldAttribute;
            PropertyField propertyField = CreatePropertyField(property);

            ColorField(propertyField, colorFieldAttribute);
            return propertyField;
        }

        internal static void ColorField(VisualElement root, IColorAttribute colorAttribute)
        {
            HelpBox errorBox = new();

            ColorUtils.ApplyColor(root, colorAttribute, errorBox);
            DisplayErrorBox(root, errorBox);
        }
    }
}
