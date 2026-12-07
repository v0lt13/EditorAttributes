using UnityEngine.UIElements;
using EditorAttributes.Editor.Utility;

namespace EditorAttributes.Editor
{
    public class GUIColorDrawer
    {
        internal static void ColorField(VisualElement root, IColorAttribute colorAttribute)
        {
            HelpBox errorBox = new();

            EditorExtension.GlobalColor = ColorUtils.GetColorFromAttribute(colorAttribute, errorBox);
            ColorUtils.ApplyColor(root, colorAttribute, errorBox);
            PropertyDrawerBase.DisplayErrorBox(root, errorBox);
        }
    }
}
