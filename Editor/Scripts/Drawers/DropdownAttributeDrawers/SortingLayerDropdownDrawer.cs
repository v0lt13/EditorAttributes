using System;
using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using System.Collections.Generic;

namespace EditorAttributes.Editor
{
    [CustomPropertyDrawer(typeof(SortingLayerDropdownAttribute))]
    public class SortingLayerDropdownDrawer : PropertyDrawerBase
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            if (!IsSupportedPropertyType(property))
                return new HelpBox("The SortingLayerDropdown Attribute can only be attached to int fields", HelpBoxMessageType.Error);

            MaskField maskField = new(preferredLabel, GetSortingLayerNames(), property.intValue)
            {
                showMixedValue = property.hasMultipleDifferentValues,
                tooltip = property.tooltip
            };

            maskField.AddToClassList(BaseField<Void>.alignedFieldUssClassName);
            AddPropertyContextMenu(maskField, property);

            maskField.RegisterValueChangedCallback((callback) =>
            {
                property.intValue = maskField.value;
                property.serializedObject.ApplyModifiedProperties();
            });

            maskField.TrackPropertyValue(property, (trackedProperty) => maskField.SetValueWithoutNotify(trackedProperty.intValue));

            return maskField;
        }

        protected override void PasteValue(VisualElement element, SerializedProperty property, string clipboardValue)
        {
            var dropdown = element as MaskField;
            base.PasteValue(element, property, clipboardValue);

            try
            {
                dropdown.SetValueWithoutNotify(int.Parse(clipboardValue));
            }
            catch (FormatException)
            {
                // Ignore, error will already be thrown by the base function
            }
        }

        protected override bool IsSupportedPropertyType(SerializedProperty property) => property.propertyType == SerializedPropertyType.Integer;

        private List<string> GetSortingLayerNames()
        {
            List<string> layerList = new();

            foreach (SortingLayer layer in SortingLayer.layers)
                layerList.Add(layer.name);

            return layerList;
        }
    }
}
