using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace EditorAttributes.Editor
{
    [CustomPropertyDrawer(typeof(CollectionRangeAttribute))]
    public class CollectionRangeDrawer : PropertyDrawerBase
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            if (!property.isArray)
                return new HelpBox("The CollectionRange Attribute can only be used on collections", HelpBoxMessageType.Error);

            var collectionRangeAttribute = attribute as CollectionRangeAttribute;

            PropertyField propertyField = CreatePropertyField(property);

            ClampCollectionSize(property, collectionRangeAttribute);

            propertyField.RegisterCallbackOnce<GeometryChangedEvent>((callback) =>
            {
                var listView = propertyField.Q<ListView>();

                if (listView == null)
                    return;

                var sizeField = listView.Q<TextField>(className: BaseListView.arraySizeFieldUssClassName);
                sizeField?.SetEnabled(false);

                UpdateButtons();

                propertyField.TrackPropertyValue(property.FindPropertyRelative("Array.size"), (sizeProperty) => UpdateButtons());
                listView.selectionChanged += (selection) => UpdateButtons();

                void UpdateButtons()
                {
                    int selectedItemCount = Mathf.Max(1, listView.selectedIndices.Count());

                    listView.allowAdd = property.arraySize < collectionRangeAttribute.MaxRange;
                    listView.allowRemove = property.arraySize - selectedItemCount >= collectionRangeAttribute.MinRange;
                }
            });

            return propertyField;
        }

        private void ClampCollectionSize(SerializedProperty property, CollectionRangeAttribute collectionRangeAttribute)
        {
            int clampedSize = Mathf.Clamp(property.arraySize, collectionRangeAttribute.MinRange, collectionRangeAttribute.MaxRange);

            if (property.arraySize == clampedSize)
                return;

            property.arraySize = clampedSize;
            property.serializedObject.ApplyModifiedProperties();
        }
    }
}
