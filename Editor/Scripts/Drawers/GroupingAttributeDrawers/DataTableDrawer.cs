using System;
using UnityEngine;
using UnityEditor;
using System.Reflection;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using EditorAttributes.Editor.Utility;

namespace EditorAttributes.Editor
{
    [CustomPropertyDrawer(typeof(DataTableAttribute))]
    public class DataTableDrawer : PropertyDrawerBase
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            if (!IsSupportedPropertyType(property))
                return new HelpBox("The DataTable Attribute can only be attached to serialized structs or classes and collections containing them", HelpBoxMessageType.Error);

            bool isCollection = property.isArray;

            MultiColumnListView table = new()
            {
                headerTitle = preferredLabel,
                showFoldoutHeader = isCollection,
                showBoundCollectionSize = isCollection,
                showAddRemoveFooter = isCollection,
                showAlternatingRowBackgrounds = AlternatingRowBackground.ContentOnly,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                selectionType = isCollection ? SelectionType.Multiple : SelectionType.None,
                reorderable = isCollection
            };

            table.columns.resizable = true;
            table.columns.reorderable = true;

            if (isCollection)
            {
                table.bindingPath = property.propertyPath;
            }
            else
            {
                table.itemsSource = new int[] { 0 };
                table.style.backgroundColor = EditorGUIUtility.isProSkin ? new Color(63f / 255f, 63f / 255f, 63f / 255f) : new Color(202f / 255f, 202f / 255f, 202f / 255f);
            }

            if (isCollection && property.arraySize == 0)
            {
                CreateEmptyCollectionColumns(table, property);
            }
            else
            {
                using SerializedProperty element = isCollection ? property.GetArrayElementAtIndex(0) : property.Copy();

                int initialDepth = element.depth;
                bool enterChildren = true;

                while (element.NextVisible(enterChildren) && element.depth > initialDepth)
                {
                    enterChildren = false;
                    AddColumn(table, property, element.name, element.displayName);
                }
            }

            return table;
        }

        protected override bool IsSupportedPropertyType(SerializedProperty property) => property.propertyType == SerializedPropertyType.Generic;

        private void CreateEmptyCollectionColumns(MultiColumnListView table, SerializedProperty property)
        {
            Type collectionType = fieldInfo.FieldType;
            Type elementType = collectionType.IsArray ? collectionType.GetElementType() : collectionType.GetGenericArguments()[0];

            foreach (FieldInfo field in ReflectionUtils.GetSerializableFields(elementType))
                AddColumn(table, property, field.Name, ObjectNames.NicifyVariableName(field.Name));
        }

        private void AddColumn(MultiColumnListView table, SerializedProperty property, string propertyName, string displayName)
        {
            bool isCollection = property.isArray;
            string propertyPath = property.propertyPath;
            SerializedObject serializedObject = property.serializedObject;

            Column column = new()
            {
                name = propertyName,
                title = displayName,
                stretchable = true,
                resizable = true,
                sortable = false,
                minWidth = 60f,
                makeCell = () => new VisualElement(),
                bindCell = (cell, index) =>
                {
                    cell.Unbind();
                    cell.Clear();

                    using SerializedProperty tableProperty = serializedObject.FindProperty(propertyPath);

                    if (tableProperty == null || (isCollection && index >= tableProperty.arraySize))
                        return;

                    using SerializedProperty element = isCollection ? tableProperty.GetArrayElementAtIndex(index) : tableProperty.Copy();
                    using SerializedProperty cellProperty = element.FindPropertyRelative(propertyName);

                    if (cellProperty == null)
                        return;

                    cell.Add(CreateCellField(cellProperty));
                },
                unbindCell = (cell, index) =>
                {
                    cell.Unbind();
                    cell.Clear();
                }
            };

            table.columns.Add(column);
        }

        private VisualElement CreateCellField(SerializedProperty property, bool showLabel = false)
        {
            if (!showLabel && property.propertyType == SerializedPropertyType.Generic && !property.isArray)
            {
                VisualElement root = new();

                using SerializedProperty serializedProperty = property.Copy();

                int initialDepth = serializedProperty.depth;
                bool enterChildren = true;

                while (serializedProperty.NextVisible(enterChildren) && serializedProperty.depth > initialDepth)
                {
                    enterChildren = false;
                    root.Add(CreateCellField(serializedProperty, true));
                }

                root.RegisterCallbackOnce<GeometryChangedEvent>((callback) => UpdateVisualElement(root, () => RemoveFieldAlignment(root), 100L));

                return root;
            }

            bool isFoldoutProperty = property.propertyType == SerializedPropertyType.Generic;

            PropertyField propertyField = new()
            {
                label = showLabel || isFoldoutProperty ? property.displayName : string.Empty,
                style =
                {
                    flexGrow = 1f,
                    minWidth = 0f,
                    marginRight = 5f,
                }
            };

            propertyField.BindProperty(property.Copy());

            if (isFoldoutProperty)
            {
                propertyField.style.paddingLeft = 15f;
            }
            else if (!showLabel)
            {
                propertyField.style.paddingTop = 2f;
                propertyField.style.paddingBottom = 2f;

                propertyField.RegisterCallbackOnce<GeometryChangedEvent>((callback) =>
                {
                    UpdateVisualElement(propertyField, () =>
                    {
                        var label = propertyField.Q<Label>(className: PropertyField.labelUssClassName);

                        if (label != null)
                            label.style.display = DisplayStyle.None;
                    }, 100L);
                });
            }

            return propertyField;
        }

        private void RemoveFieldAlignment(VisualElement root)
        {
            var alignedFields = root.Query<VisualElement>(className: BaseField<Void>.alignedFieldUssClassName).ToList();

            foreach (VisualElement alignedField in alignedFields)
            {
                alignedField.RemoveFromClassList(BaseField<Void>.alignedFieldUssClassName);

                var alignedFieldLabel = alignedField.Q<Label>(className: BaseField<Void>.labelUssClassName);

                if (alignedFieldLabel == null)
                    continue;

                alignedFieldLabel.style.width = 0f;
                alignedFieldLabel.style.minWidth = 80f;
                alignedFieldLabel.style.marginRight = 50f;
            }
        }
    }
}
