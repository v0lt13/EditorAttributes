using System;
using UnityEngine;
using UnityEditor;
using System.Reflection;
using UnityEditor.Animations;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using System.Collections.Generic;
using EditorAttributes.Editor.Utility;

namespace EditorAttributes.Editor
{
    /// <summary>
    /// Base class used to implement dropdowns for the animator.
    /// </summary>
    public abstract class AnimatorDropdownDrawer : CollectionDisplayDrawer
    {
        /// <summary>
        /// A map representing the pair of an animator string and hash.
        /// </summary>
        protected readonly Dictionary<int, string> animatorHashToName = new();

        /// <summary>
        /// Use this to initalize the animator field name from the attribute.
        /// </summary>
        protected abstract string AnimatorFieldName { get; }

        /// <summary>
        /// Creates a list of choices for the animator dropdown.
        /// </summary>
        /// <param name="controller">Reference to the animator controller asset</param>
        /// <returns>The choices for the dropdown</returns>
        protected abstract List<string> GetChoices(AnimatorController controller);

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            if (!IsSupportedPropertyType(property))
                return new HelpBox($"{attribute.GetType().Name} can only be attached to a string or int", HelpBoxMessageType.Error);

            VisualElement root = new();
            HelpBox errorBox = new();

            List<string> choices = GetChoices(property, errorBox);
            DropdownField dropdownField = CreateDropdownField(choices, property);

            root.Add(dropdownField);

            UpdateVisualElement(dropdownField, () =>
            {
                List<string> updatedChoices = GetChoices(property, errorBox);

                errorBox.text = string.Empty;
                dropdownField.showMixedValue = property.hasMultipleDifferentValues;

                if (updatedChoices != null)
                {
                    dropdownField.choices = updatedChoices;

                    if (!property.hasMultipleDifferentValues)
                        dropdownField.SetValueWithoutNotify(GetDropdownValue(property, updatedChoices));
                }
                else
                {
                    dropdownField.choices = nullList;
                    dropdownField.SetValueWithoutNotify(nullList[0]);
                }

                DisplayErrorBox(root, errorBox);
            });

            return root;
        }

        protected override void PasteValue(VisualElement element, SerializedProperty property, string clipboardValue)
        {
            var dropdown = element as DropdownField;
            string entryName = clipboardValue;

            if (int.TryParse(clipboardValue, out int entryHash) && animatorHashToName.TryGetValue(entryHash, out string hashedName))
                entryName = hashedName;

            if (dropdown.choices.Contains(entryName))
            {
                dropdown.value = entryName;
            }
            else
            {
                Debug.LogWarning($"Could not paste value <b>{clipboardValue}</b> since it is not available as an option in the dropdown");
            }
        }

        protected override DropdownField CreateDropdownField(List<string> choices, SerializedProperty property)
        {
            bool isValid = choices != null;

            DropdownField dropdownField = new(preferredLabel)
            {
                choices = isValid ? choices : nullList,
                tooltip = property.tooltip,
                showMixedValue = property.hasMultipleDifferentValues
            };

            dropdownField.SetValueWithoutNotify(isValid ? GetDropdownValue(property, choices) : nullList[0]);

            if (!string.IsNullOrEmpty(preferredLabel))
                dropdownField.AddToClassList(DropdownField.alignedFieldUssClassName);

            AddPropertyContextMenu(dropdownField, property);

            dropdownField.TrackPropertyValue(property, (trackedProperty) => SetDropdownValueFromProperty(trackedProperty, dropdownField));
            dropdownField.RegisterValueChangedCallback((_) => SetPropertyValueFromDropdown(property, dropdownField));

            return dropdownField;
        }

        protected override void SetPropertyValueFromDropdown(SerializedProperty property, DropdownField dropdown)
        {
            if (property.hasMultipleDifferentValues)
                return;

            if (property.propertyType is SerializedPropertyType.String)
            {
                property.stringValue = dropdown.value;
            }
            else
            {
                property.intValue = Animator.StringToHash(dropdown.value);
            }

            property.serializedObject.ApplyModifiedProperties();
        }

        protected override void SetDropdownValueFromProperty(SerializedProperty trackedProperty, DropdownField dropdownField)
        {
            if (!dropdownField.enabledSelf)
                return;

            dropdownField.SetValueWithoutNotify(GetDropdownValue(trackedProperty, dropdownField.choices));
        }

        protected override bool IsSupportedPropertyType(SerializedProperty property) => property.propertyType is SerializedPropertyType.String or SerializedPropertyType.Integer;

        private string GetDropdownValue(SerializedProperty property, List<string> choices)
        {
            string displayValue;

            if (property.propertyType is SerializedPropertyType.String)
            {
                string name = property.stringValue;

                if (choices.Contains(name))
                    return name;

                displayValue = string.IsNullOrEmpty(name) ? "(unset)" : $"(missing <{name}>)";
            }
            else
            {
                if (animatorHashToName.TryGetValue(property.intValue, out var name))
                    return name;

                displayValue = property.intValue == 0 ? "(unset)" : "(missing)";
            }

            while (choices.Contains(displayValue))
                displayValue += " ";

            return displayValue;
        }

        private List<string> GetChoices(SerializedProperty property, HelpBox errorBox)
        {
            animatorHashToName.Clear();

            RuntimeAnimatorController runtimeController = GetRuntimeAnimatorController(property, errorBox);

            if (runtimeController == null)
                return null;

            AnimatorController editorController = GetEditorController(runtimeController, errorBox);

            if (editorController == null)
                return null;

            return GetChoices(editorController);
        }

        private RuntimeAnimatorController GetRuntimeAnimatorController(SerializedProperty property, HelpBox errorBox)
        {
            string fieldName = AnimatorFieldName;

            if (string.IsNullOrEmpty(fieldName))
            {
                if (property.serializedObject.targetObject is Component component)
                {
                    if (!component.TryGetComponent<Animator>(out var animator))
                    {
                        errorBox.text = "The target object does not have an Animator component";
                        return null;
                    }

                    RuntimeAnimatorController controller = animator.runtimeAnimatorController;

                    if (controller == null)
                    {
                        errorBox.text = "The Animator component does not have a RuntimeAnimatorController assigned";
                        return null;
                    }

                    return controller;
                }

                errorBox.text = "The target object is not a Component";
                return null;
            }

            MemberInfo memberInfo = ReflectionUtils.GetValidMemberInfo(fieldName, property);

            if (memberInfo == null)
            {
                errorBox.text = $"The field <b>{fieldName}</b> could not be found";
                return null;
            }

            Type memberInfoType = ReflectionUtils.GetMemberInfoType(memberInfo);

            if (memberInfoType == typeof(Animator))
            {
                var animator = ReflectionUtils.GetMemberInfoValue(memberInfo, property) as Animator;

                if (animator == null)
                {
                    errorBox.text = $"The provided field <b>{fieldName}</b> is not assigned";
                    return null;
                }

                RuntimeAnimatorController controller = animator.runtimeAnimatorController;

                if (controller == null)
                {
                    errorBox.text = $"The Animator component on field <b>{fieldName}</b> does not have a RuntimeAnimatorController assigned";
                    return null;
                }

                return controller;
            }

            if (typeof(RuntimeAnimatorController).IsAssignableFrom(memberInfoType))
            {
                var controller = ReflectionUtils.GetMemberInfoValue(memberInfo, property) as RuntimeAnimatorController;

                if (controller == null)
                {
                    errorBox.text = $"The provided field <b>{fieldName}</b> is not assigned";
                    return null;
                }

                return controller;
            }

            errorBox.text = $"The provided field <b>{fieldName}</b> is not of type <b>Animator</b> or <b>RuntimeAnimatorController</b>";
            return null;
        }

        private AnimatorController GetEditorController(RuntimeAnimatorController runtimeController, HelpBox errorBox)
        {
            RuntimeAnimatorController controller = runtimeController;

            if (runtimeController is AnimatorOverrideController overrideController)
            {
                controller = overrideController.runtimeAnimatorController;

                if (controller == null)
                {
                    errorBox.text = "Could not resolve the <b>AnimatorController</b> from AnimatorOverrideController. Have you assigned the base Controller?";
                    return null;
                }
            }

            // Hack for having the animator refresh its parameters when editing them in edit mode otherwise the parameters array will be empty
            string controllerPath = AssetDatabase.GetAssetPath(controller);
            var editorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);

            if (editorController == null)
            {
                errorBox.text = $"Could not resolve the <b>AnimatorController</b> asset at path <b>{controllerPath}</b>";
                return null;
            }

            return editorController;
        }
    }
}