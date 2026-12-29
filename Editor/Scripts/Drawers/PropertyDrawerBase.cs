using System;
using UnityEngine;
using UnityEditor;
using System.Reflection;
using UnityEditor.Search;
using System.Collections;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using EditorAttributes.Editor.Utility;
using ObjectField = UnityEditor.UIElements.ObjectField;
using Object = UnityEngine.Object;

namespace EditorAttributes.Editor
{
    /// <summary>
    /// The base class all property drawers from the package derive from.
    /// </summary>
    public class PropertyDrawerBase : PropertyDrawer
    {
        internal const string GROUPED_PROPERTY_ID = "GroupedProperty";

        public override VisualElement CreatePropertyGUI(SerializedProperty property) => CreatePropertyField(property);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.PropertyField(position, property, label, true);

            GUIStyle helpBoxStyle = GUI.skin.GetStyle("HelpBox");
            helpBoxStyle.richText = true;

            EditorGUILayout.HelpBox("You cannot use <b>EditorAttributes</b> with <b>ImGUI</b> based editors. " +
                "Convert your editor to <b>UI Toolkit</b> for attributes to work, or remove the attributes from properties drawn by the editor script.", MessageType.Warning);
        }

        /// <summary>
        /// Override this function to customize the copied value from an element with using <see cref="AddPropertyContextMenu(VisualElement, SerializedProperty)"/>.
        /// </summary>
        /// <param name="element">The element on which the context menu was added</param>
        /// <param name="property">The attached serialized property</param>
        /// <returns>The string that will be copied into the clipboard</returns>
        protected virtual string CopyValue(VisualElement element, SerializedProperty property) => GetCopyPropertyValue(property);

        /// <summary>
        /// Override this function to customize the paste behaivour for an element with using <see cref="AddPropertyContextMenu(VisualElement, SerializedProperty)"/>.
        /// </summary>
        /// <param name="element">The element on which the context menu was added</param>
        /// <param name="property">The attached serialized property</param>
        /// <param name="clipboardValue">The current clipboard value</param>
        protected virtual void PasteValue(VisualElement element, SerializedProperty property, string clipboardValue) => SetPropertyValueFromString(clipboardValue, property);

        /// <summary>
        /// Checks to see if the property type is supported by the drawer.
        /// </summary>
        /// <remarks>This always returns true by default, override it to add custom type checks</remarks>
        /// <param name="property">The serialized property to check</param>
        /// <returns>True if the type is supported, false otherwise</returns>
        protected virtual bool IsSupportedPropertyType(SerializedProperty property) => true;

        /// <summary>
        /// Creates a properly binded property field from a serialized property.
        /// </summary>
        /// <param name="property">The serialized property</param>
        /// <param name="label">Custom label override</param>
        /// <returns>The binded property field</returns>
        public static PropertyField CreatePropertyField(SerializedProperty property, string label = "")
        {
            PropertyField propertyField = new(property, string.IsNullOrWhiteSpace(label) ? property.displayName : label);
            propertyField.BindProperty(property.serializedObject);

            return propertyField;
        }

        /// <summary>
        /// Sets the value of a property from a string.
        /// </summary>
        /// <param name="value">The string value to convert</param>
        /// <param name="property">The serialized property to assign the value to</param>
        protected void SetPropertyValueFromString(string value, SerializedProperty property)
        {
            try
            {
                switch (property.propertyType)
                {
                    case SerializedPropertyType.Integer:
                        property.intValue = Convert.ToInt32(value);
                        break;

                    case SerializedPropertyType.Float:
                        property.floatValue = Convert.ToSingle(value);
                        break;

                    case SerializedPropertyType.Boolean:
                        property.boolValue = Convert.ToBoolean(value);
                        break;

                    case SerializedPropertyType.String:
                        property.stringValue = value;
                        break;

                    case SerializedPropertyType.Character:
                        property.intValue = Convert.ToChar(value);
                        break;

                    case SerializedPropertyType.Color:
                        property.colorValue = ColorUtility.TryParseHtmlString(value, out Color color) ? color : Color.white;
                        break;

                    case SerializedPropertyType.Vector2:
                        property.vector2Value = VectorUtils.ParseVector2(value);
                        break;

                    case SerializedPropertyType.Vector3:
                        property.vector3Value = VectorUtils.ParseVector3(value);
                        break;

                    case SerializedPropertyType.Vector4:
                        property.vector4Value = VectorUtils.ParseVector4(value);
                        break;

                    case SerializedPropertyType.Vector2Int:
                        property.vector2IntValue = VectorUtils.ParseVector2Int(value);
                        break;

                    case SerializedPropertyType.Vector3Int:
                        property.vector3IntValue = VectorUtils.ParseVector3Int(value);
                        break;

                    default:
                        Debug.LogWarning($"The type <b>{property.propertyType}</b> is not supported", property.serializedObject.targetObject);
                        break;
                }

                property.serializedObject.ApplyModifiedProperties();
            }
            catch (FormatException)
            {
                Debug.LogError($"Could not convert the value <b>{value}</b> to <b>{property.propertyType}</b>", property.serializedObject.targetObject);
            }
        }

        /// <summary>
        /// Gets the value of a serialzied property and returns it as a string.
        /// </summary>
        /// <param name="property">The serialized property to get the value from</param>
        /// <returns>The serialized property value as a string</returns>
        protected string GetPropertyValueAsString(SerializedProperty property) => property.propertyType switch
        {
            SerializedPropertyType.String => property.stringValue,
            SerializedPropertyType.Integer or SerializedPropertyType.LayerMask or SerializedPropertyType.Character => property.intValue.ToString(),
            SerializedPropertyType.Enum => IsPropertyEnumFlag() ? property.enumValueFlag.ToString() : property.enumDisplayNames[property.enumValueIndex],
            SerializedPropertyType.Float => property.floatValue.ToString(),
            SerializedPropertyType.Boolean => property.boolValue.ToString(),
            SerializedPropertyType.Vector2 => property.vector2Value.ToString(),
            SerializedPropertyType.Vector3 => property.vector3Value.ToString(),
            SerializedPropertyType.Vector4 => property.vector4Value.ToString(),
            SerializedPropertyType.Rect => property.vector4Value.ToString(),
            SerializedPropertyType.Bounds => property.boundsValue.ToString(),
            SerializedPropertyType.Color => property.colorValue.ToString(),
            SerializedPropertyType.Gradient => property.gradientValue.ToString(),
            SerializedPropertyType.AnimationCurve => property.animationCurveValue.ToString(),
            SerializedPropertyType.Quaternion => property.quaternionValue.ToString(),
            SerializedPropertyType.Vector2Int => property.vector2IntValue.ToString(),
            SerializedPropertyType.Vector3Int => property.vector3IntValue.ToString(),
            SerializedPropertyType.RectInt => property.rectIntValue.ToString(),
            SerializedPropertyType.BoundsInt => property.boundsIntValue.ToString(),
            SerializedPropertyType.Hash128 => property.hash128Value.ToString(),
            SerializedPropertyType.ArraySize => property.arraySize.ToString(),
            SerializedPropertyType.FixedBufferSize => property.fixedBufferSize.ToString(),
            SerializedPropertyType.ObjectReference => property.objectReferenceValue.ToString(),
            SerializedPropertyType.ExposedReference => property.exposedReferenceValue.ToString(),
            SerializedPropertyType.ManagedReference => property.managedReferenceValue.ToString(),
            _ => string.Empty
        };

        /// <summary>
        /// Finds a nested serialized property.
        /// </summary>
        /// <param name="property">The serialized property</param>
        /// <param name="propertyName">The name of the property to find</param>
        /// <returns>The nested serialized property</returns>
        protected static SerializedProperty FindNestedProperty(SerializedProperty property, string propertyName)
        {
            string propertyPath = property.propertyPath;
            int cutPathIndex = propertyPath.LastIndexOf('.');

            if (cutPathIndex == -1)
            {
                return property.serializedObject.FindProperty(propertyName);
            }
            else
            {
                propertyPath = propertyPath[..cutPathIndex];

                return property.serializedObject.FindProperty(propertyPath).FindPropertyRelative(propertyName);
            }
        }

        /// <summary>
        /// Gets the name of a serialized property accounting for C# properties.
        /// </summary>
        /// <param name="propertyName">The name of the property to look for</param>
        /// <param name="property">The serialized property</param>
        /// <returns>The name of the serialized property</returns>
        public static string GetSerializedPropertyName(string propertyName, SerializedProperty property) => ReflectionUtils.GetValidMemberInfo(propertyName, property) is PropertyInfo ? $"<{propertyName}>k__BackingField" : propertyName;

        /// <summary>
        /// Checks to see if the serialized property is a flagged enum.
        /// </summary>
        /// <returns>True if the serialized property type is a flagged enum</returns>
        protected bool IsPropertyEnumFlag() => fieldInfo.FieldType.IsDefined(typeof(FlagsAttribute), false);

        /// <summary>
        /// Get the element index of the property in a collection.
        /// </summary>
        /// <param name="property">The serialized property</param>
        /// <returns>The index of the property if in an collection, else -1</returns>
        public static int GetCollectionElementIndex(SerializedProperty property)
        {
            string path = property.propertyPath;

            int start = path.LastIndexOf('[');
            int end = path.LastIndexOf(']');

            if (start != -1 && end != -1)
            {
                string indexString = path.Substring(start + 1, end - start - 1);

                if (int.TryParse(indexString, out int index))
                    return index;
            }

            return -1;
        }

        /// <summary>
        /// Gets the value of a condition for a conditional attribute.
        /// </summary>
        /// <param name="memberInfo">The member info of the condition</param>
        /// <param name="conditionalAttribute">The conditional attribute</param>
        /// <param name="serializedProperty">The serialized property</param>
        /// <param name="errorBox">The error box to display any errors to</param>
        /// <returns>True if the condition is satisfied</returns>
        public static bool GetConditionValue(MemberInfo memberInfo, IConditionalAttribute conditionalAttribute, SerializedProperty serializedProperty, HelpBox errorBox)
        {
            Type memberInfoType = ReflectionUtils.GetMemberInfoType(memberInfo);

            if (memberInfoType == null)
            {
                errorBox.text = $"The provided condition <b>{conditionalAttribute.ConditionName}</b> could not be found";
                return false;
            }

            object memberInfoValue = ReflectionUtils.GetMemberInfoValue(memberInfo, serializedProperty);

            if (memberInfoType == typeof(bool))
            {
                if (memberInfoValue == null)
                    return false;

                return (bool)memberInfoValue;
            }
            else if (memberInfoType.IsEnum)
            {
                if (memberInfoValue == null)
                    return false;

                return (int)memberInfoValue == conditionalAttribute.EnumValue;
            }
            else if (typeof(Object).IsAssignableFrom(memberInfoType))
            {
                return (Object)memberInfoValue != null;
            }

            errorBox.text = $"The provided condition <b>{conditionalAttribute.ConditionName}</b> is not a valid boolean, enum or Unity object";

            return false;
        }

        internal static bool GetConditionValue(MemberInfo memberInfo, IConditionalAttribute conditionalAttribute, object targetObject, HelpBox errorBox) // Internal function used for the button drawer
        {
            Type memberInfoType = ReflectionUtils.GetMemberInfoType(memberInfo);

            if (memberInfoType == null)
            {
                errorBox.text = $"The provided condition <b>{conditionalAttribute.ConditionName}</b> could not be found";
                return false;
            }

            object memberInfoValue = ReflectionUtils.GetMemberInfoValue(memberInfo, targetObject);

            if (memberInfoType == typeof(bool))
            {
                return (bool)memberInfoValue;
            }
            else if (memberInfoType.IsEnum)
            {
                return (int)memberInfoValue == conditionalAttribute.EnumValue;
            }
            else if (typeof(Object).IsAssignableFrom(memberInfoType))
            {
                return (Object)memberInfoValue == null;
            }

            errorBox.text = $"The provided condition <b>{conditionalAttribute.ConditionName}</b> is not a valid boolean, enum or Unity object";
            return false;
        }

        /// <summary>
        /// Displays an error box in the inspector.
        /// </summary>
        /// <param name="root">The root visual element</param>
        /// <param name="errorBox">The help box to displaying the errors</param>
        public static void DisplayErrorBox(VisualElement root, HelpBox errorBox)
        {
            errorBox.messageType = HelpBoxMessageType.Error;

            if (!string.IsNullOrEmpty(errorBox.text))
            {
                AddElement(root, errorBox);
            }
            else
            {
                RemoveElement(root, errorBox);
            }
        }

        /// <summary>
        /// Schedules an action to update.
        /// </summary>
        /// <param name="visualElement">The visual element to schedule the update</param>
        /// <param name="logicToUpdate">The logic to execute on the specified element</param>
        /// <param name="intervalMs">The update interval in milliseconds</param>
        /// <returns>The scheduled visual element item</returns>
        public static IVisualElementScheduledItem UpdateVisualElement(VisualElement visualElement, Action logicToUpdate, long intervalMs = 60L)
        {
            logicToUpdate.Invoke(); // Execute the logic once so we don't have to wait for the first execution of the scheduler
            return visualElement.schedule.Execute(logicToUpdate).Every(intervalMs);
        }

        /// <summary>
        /// Add an element from another visual element if it doesn't exist.
        /// </summary>
        /// <param name="root">The root to add the element on</param>
        /// <param name="element">The element to add</param>
        public static void AddElement(VisualElement root, VisualElement element)
        {
            if (!root.Contains(element))
                root.Add(element);
        }

        /// <summary>
        /// Removes an element from another visual element if it exists.
        /// </summary>
        /// <param name="owner">The owner containing the element</param>
        /// <param name="element">The element to remove</param>
        public static void RemoveElement(VisualElement owner, VisualElement element)
        {
            if (owner.Contains(element))
                owner.Remove(element);
        }

        /// <summary>
        /// Gets the string value from a member if the input mode is set to Dynamic.
        /// </summary>
        /// <param name="inputText">The string input that may contain the member name</param>
        /// <param name="property">The serialized property</param>
        /// <param name="dynamicStringAttribute">The dynamic string attribute</param>
        /// <param name="errorBox">The error box to display any errors to</param>
        /// <returns>If the input mode is Constant will return the base input string, if is Dynamic will return the string value of the member</returns>
        public static string GetDynamicString(string inputText, SerializedProperty property, IDynamicStringAttribute dynamicStringAttribute, HelpBox errorBox)
        {
            switch (dynamicStringAttribute.StringInputMode)
            {
                default:
                case StringInputMode.Constant:
                    return inputText;

                case StringInputMode.Dynamic:
                    MemberInfo memberInfo = ReflectionUtils.GetValidMemberInfo(inputText, property);

                    if (memberInfo == null)
                    {
                        errorBox.text = $"The member <b>{inputText}</b> could not be found";
                        return inputText;
                    }

                    object memberValue = ReflectionUtils.GetMemberInfoValue(memberInfo, property);
                    Type memberType = ReflectionUtils.GetMemberInfoType(memberInfo);

                    if (memberValue == null)
                        return inputText;

                    if (memberType == typeof(string))
                        return memberValue.ToString();

                    errorBox.text = $"The member <b>{inputText}</b> needs to return a string";
                    return inputText;
            }
        }

        /// <summary>
        /// Adds the property context menu to a non property element.
        /// </summary>
        /// <param name="element">The element to add the context menu to</param>
        /// <param name="property">The serialized property</param>
        protected void AddPropertyContextMenu(VisualElement element, SerializedProperty property)
        {
            if (element is PropertyField)
                Debug.LogError("Can't add the property context menu to a property field since it already has one by default.");

            element.AddManipulator(new ContextualMenuManipulator((@event) =>
            {
                string searchText = $"h:#{property.serializedObject.targetObject.GetType().Name}.{property.propertyPath}={GetPropertyValueAsString(property).Replace(" ", "")}";

                @event.menu.AppendAction("Copy Property Path", (action) => EditorGUIUtility.systemCopyBuffer = property.propertyPath);
                @event.menu.AppendAction("Search Same Property Value", (action) => SearchService.ShowWindow().SetSearchText(searchText));

                @event.menu.AppendSeparator();

                @event.menu.AppendAction("Copy", (action) => EditorGUIUtility.systemCopyBuffer = CopyValue(element, property));
                @event.menu.AppendAction("Paste", (action) => PasteValue(element, property, ParsePropertyClipboardValue(property, EditorGUIUtility.systemCopyBuffer)));

                @event.menu.AppendSeparator();
            }));
        }

        private string GetCopyPropertyValue(SerializedProperty property)
        {
            string propertyValue = GetPropertyValueAsString(property);

            return property.propertyType switch
            {
                SerializedPropertyType.Vector2 or SerializedPropertyType.Vector2Int => $"Vector2{propertyValue}",
                SerializedPropertyType.Vector3 or SerializedPropertyType.Vector3Int => $"Vector3{propertyValue}",
                SerializedPropertyType.Rect or SerializedPropertyType.RectInt => $"Rect{propertyValue}",
                SerializedPropertyType.Bounds or SerializedPropertyType.BoundsInt => $"Bounds{propertyValue}",
                SerializedPropertyType.Vector4 or SerializedPropertyType.Quaternion => property.type + propertyValue,
                SerializedPropertyType.LayerMask => $"LayerMask({propertyValue})",
                SerializedPropertyType.Enum => $"Enum:{(IsPropertyEnumFlag() ? Convert.ToString(property.enumValueFlag, 2) : propertyValue)}",
                _ => propertyValue
            };
        }

        private string ParsePropertyClipboardValue(SerializedProperty property, string clipboardValue) => property.propertyType switch
        {
            SerializedPropertyType.Vector2 or SerializedPropertyType.Vector2Int => clipboardValue.Replace("Vector2", ""),
            SerializedPropertyType.Vector3 or SerializedPropertyType.Vector3Int => clipboardValue.Replace("Vector3", ""),
            SerializedPropertyType.Rect or SerializedPropertyType.RectInt => clipboardValue.Replace("Rect", ""),
            SerializedPropertyType.Bounds or SerializedPropertyType.BoundsInt => clipboardValue.Replace("Bounds", ""),
            SerializedPropertyType.Vector4 or SerializedPropertyType.Quaternion => clipboardValue.Replace(property.type, ""),
            SerializedPropertyType.LayerMask => clipboardValue.Replace("LayerMask", ""),
            SerializedPropertyType.Enum => clipboardValue.Replace("Enum:", ""),
            _ => clipboardValue
        };

        private protected string CreatePropertySaveKey(SerializedProperty property, string key) => $"{property.serializedObject.targetObject.GetEntityId()}_{property.propertyPath}_{key}";

        /// <summary>
        /// Invokes a function on all specified targets.
        /// </summary>
        /// <param name="targets">The property to get the targets from</param>
        /// <param name="functionName">The name of the function to invoke</param>
        /// <param name="parameterValues">Parameter values for the function</param>
        /// <param name="makeTargetsDirty">Whether to make the targets dirty after invoking the function</param>
        public static void InvokeFunctionOnAllTargets(Object[] targets, string functionName, object[] parameterValues = null, bool makeTargetsDirty = true)
        {
            foreach (Object target in targets)
            {
                MethodInfo methodInfo = ReflectionUtils.FindFunction(functionName, target);

                Undo.RecordObject(target, $"Invoke {functionName}");

                methodInfo.Invoke(target, parameterValues);

                if (makeTargetsDirty)
                    EditorUtility.SetDirty(target);
            }
        }

        /// <summary>
        /// Applies the help box style to a visual element.
        /// </summary>
        /// <param name="visualElement">The element to apply the style to</param>
        public static void ApplyBoxStyle(VisualElement visualElement)
        {
            Color boxBackgroundColor = EditorGUIUtility.isProSkin ? new(63f / 255f, 63f / 255f, 63f / 255f) : new(202f / 255f, 202f / 255f, 202f / 255f);

            visualElement.AddToClassList(HelpBox.ussClassName);

            visualElement.style.paddingRight = 5f;
            visualElement.style.alignItems = Align.Stretch;
            visualElement.style.flexDirection = FlexDirection.Column;
            visualElement.style.backgroundColor = boxBackgroundColor;
        }

        /// <summary>
        /// Creates a field for a specific type.
        /// </summary>
        /// <typeparam name="T"> The type of the field to create</typeparam>
        /// <param name="fieldName">The name of the field</param>
        /// <param name="fieldValue">The default value of the field</param>
        /// <param name="showMixedValue">Whether to show the mixed value state for the field</param>
        /// <returns>A visual element of the appropriate field</returns>
        public static VisualElement CreateFieldForType<T>(string fieldName, object fieldValue, bool showMixedValue = false) => CreateFieldForType(typeof(T), fieldName, fieldValue, showMixedValue);

        /// <summary>
        /// Creates a field for a specific type.
        /// </summary>
        /// <param name="fieldType">The type of the field to create</param>
        /// <param name="fieldName">The name of the field</param>
        /// <param name="fieldValue">The default value of the field</param>
        /// <param name="showMixedValue">Whether to show the mixed value state for the field</param>
        /// <returns>A visual element of the appropriate field</returns>
        public static VisualElement CreateFieldForType(Type fieldType, string fieldName, object fieldValue, bool showMixedValue = false)
        {
            VisualElement field;
            fieldName = ObjectNames.NicifyVariableName(fieldName);

            if (fieldType == typeof(string))
            {
                field = new TextField(fieldName) { value = (string)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(char))
            {
                field = new TextField(fieldName) { value = fieldValue.ToString(), showMixedValue = showMixedValue, maxLength = 1 };
            }
            else if (fieldType == typeof(byte) || fieldType == typeof(sbyte) || fieldType == typeof(short) || fieldType == typeof(ushort) || fieldType == typeof(int))
            {
                field = new IntegerField(fieldName) { value = Convert.ToInt32(fieldValue), showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(uint))
            {
                field = new UnsignedIntegerField(fieldName) { value = (uint)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(long))
            {
                field = new LongField(fieldName) { value = (long)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(ulong))
            {
                field = new UnsignedLongField(fieldName) { value = (ulong)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(float))
            {
                field = new FloatField(fieldName) { value = (float)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(double))
            {
                field = new DoubleField(fieldName) { value = (double)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(bool))
            {
                field = new Toggle(fieldName) { value = (bool)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType.IsEnum)
            {
                if (fieldType.IsDefined(typeof(FlagsAttribute), false))
                    return new EnumFlagsField(fieldName, (Enum)fieldValue) { showMixedValue = showMixedValue };

                return new EnumField(fieldName, (Enum)fieldValue) { showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(Vector2))
            {
                field = new Vector2Field(fieldName) { value = (Vector2)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(Vector2Int))
            {
                field = new Vector2IntField(fieldName) { value = (Vector2Int)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(Vector3))
            {
                field = new Vector3Field(fieldName) { value = (Vector3)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(Vector3Int))
            {
                field = new Vector3IntField(fieldName) { value = (Vector3Int)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(Vector4))
            {
                field = new Vector4Field(fieldName) { value = (Vector4)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(Color))
            {
                field = new ColorField(fieldName) { value = (Color)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(Color32))
            {
                field = new ColorField(fieldName) { value = (Color32)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(Gradient))
            {
                field = new GradientField(fieldName) { value = (Gradient)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(AnimationCurve))
            {
                field = new CurveField(fieldName) { value = (AnimationCurve)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(LayerMask))
            {
                return new LayerMaskField(fieldName, (LayerMask)fieldValue) { showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(RenderingLayerMask))
            {
                field = new RenderingLayerMaskField(fieldName) { value = (RenderingLayerMask)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(Rect))
            {
                field = new RectField(fieldName) { value = (Rect)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(RectInt))
            {
                field = new RectIntField(fieldName) { value = (RectInt)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(Bounds))
            {
                field = new BoundsField(fieldName) { value = (Bounds)fieldValue, showMixedValue = showMixedValue };
            }
            else if (fieldType == typeof(BoundsInt))
            {
                field = new BoundsIntField(fieldName) { value = (BoundsInt)fieldValue, showMixedValue = showMixedValue };
            }
            else if (typeof(Object).IsAssignableFrom(fieldType))
            {
                field = new ObjectField(fieldName)
                {
                    objectType = fieldType,
                    value = (Object)fieldValue,
                    allowSceneObjects = true,
                    showMixedValue = showMixedValue
                };
            }
            else if (fieldType.IsSerializable && !ReflectionUtils.IsTypeCollection(fieldType) && !fieldType.IsPrimitive)
            {
                if (fieldValue == null)
                    return new HelpBox($"The serialized object <b>{fieldName}</b> is null.", HelpBoxMessageType.Warning);

                Foldout serializedObjectFoldout = new() { text = fieldName };
                serializedObjectFoldout.contentContainer.userData = fieldValue;

                foreach (FieldInfo nestedField in ReflectionUtils.GetSerializableFields(fieldType))
                {
                    VisualElement createdField = CreateFieldForType(nestedField.FieldType, nestedField.Name, nestedField.GetValue(fieldValue), showMixedValue);

                    createdField.userData = nestedField;

                    serializedObjectFoldout.Add(createdField);
                }

                return serializedObjectFoldout;
            }
            else
            {
                return new HelpBox($"The type <b>{fieldType}</b> is not supported", HelpBoxMessageType.Error);
            }

            field.AddToClassList(BaseField<Void>.alignedFieldUssClassName);
            return field;
        }

        /// <summary>
        /// Registers a value changed callback for field of a specific type.
        /// </summary>
        /// <typeparam name="T">The type of the value</typeparam>
        /// <param name="field">The visual element of the field</param>
        /// <param name="valueCallback">The callback action</param>
        public static void RegisterValueChangedCallbackByType<T>(VisualElement field, Action<object> valueCallback) => RegisterValueChangedCallbackByType(typeof(T), field, valueCallback);

        /// <summary>
        /// Registers a value changed callback for field of a specific type.
        /// </summary>
        /// <param name="fieldType">The type of the value</param>
        /// <param name="field">The visual element of the field</param>
        /// <param name="valueCallback">The callback action</param>
        public static void RegisterValueChangedCallbackByType(Type fieldType, VisualElement field, Action<object> valueCallback)
        {
            if (fieldType == typeof(string))
            {
                field.RegisterCallback<ChangeEvent<string>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(char))
            {
                field.RegisterCallback<ChangeEvent<string>>((callback) => valueCallback.Invoke(string.IsNullOrEmpty(callback.newValue) ? '\0' : callback.newValue[0]));
            }
            else if (fieldType == typeof(byte))
            {
                RegisterClampedInteger(byte.MinValue, byte.MaxValue, (value) => (byte)value);
            }
            else if (fieldType == typeof(sbyte))
            {
                RegisterClampedInteger(sbyte.MinValue, sbyte.MaxValue, (value) => (sbyte)value);
            }
            else if (fieldType == typeof(short))
            {
                RegisterClampedInteger(short.MinValue, short.MaxValue, (value) => (short)value);
            }
            else if (fieldType == typeof(ushort))
            {
                RegisterClampedInteger(ushort.MinValue, ushort.MaxValue, (value) => (ushort)value);
            }
            else if (fieldType == typeof(int))
            {
                field.RegisterCallback<ChangeEvent<int>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(uint))
            {
                field.RegisterCallback<ChangeEvent<uint>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(long))
            {
                field.RegisterCallback<ChangeEvent<long>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(ulong))
            {
                field.RegisterCallback<ChangeEvent<ulong>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(float))
            {
                field.RegisterCallback<ChangeEvent<float>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(double))
            {
                field.RegisterCallback<ChangeEvent<double>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(bool))
            {
                field.RegisterCallback<ChangeEvent<bool>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType.IsEnum)
            {
                field.RegisterCallback<ChangeEvent<Enum>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(Vector2))
            {
                field.RegisterCallback<ChangeEvent<Vector2>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(Vector2Int))
            {
                field.RegisterCallback<ChangeEvent<Vector2Int>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(Vector3))
            {
                field.RegisterCallback<ChangeEvent<Vector3>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(Vector3Int))
            {
                field.RegisterCallback<ChangeEvent<Vector3Int>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(Vector4))
            {
                field.RegisterCallback<ChangeEvent<Vector4>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(Color))
            {
                field.RegisterCallback<ChangeEvent<Color>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(Color32))
            {
                field.RegisterCallback<ChangeEvent<Color>>((callback) => valueCallback.Invoke((Color32)callback.newValue));
            }
            else if (fieldType == typeof(Gradient))
            {
                field.RegisterCallback<ChangeEvent<Gradient>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(AnimationCurve))
            {
                field.RegisterCallback<ChangeEvent<AnimationCurve>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(LayerMask))
            {
                field.RegisterCallback<ChangeEvent<int>>((callback) => valueCallback.Invoke((LayerMask)callback.newValue));
            }
            else if (fieldType == typeof(RenderingLayerMask))
            {
                field.RegisterCallback<ChangeEvent<uint>>((callback) => valueCallback.Invoke((RenderingLayerMask)callback.newValue));
            }
            else if (fieldType == typeof(Rect))
            {
                field.RegisterCallback<ChangeEvent<Rect>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(RectInt))
            {
                field.RegisterCallback<ChangeEvent<RectInt>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(Bounds))
            {
                field.RegisterCallback<ChangeEvent<Bounds>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (fieldType == typeof(BoundsInt))
            {
                field.RegisterCallback<ChangeEvent<BoundsInt>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (typeof(Object).IsAssignableFrom(fieldType))
            {
                field.RegisterCallback<ChangeEvent<Object>>((callback) => valueCallback.Invoke(callback.newValue));
            }
            else if (field is Foldout foldout)
            {
                foreach (VisualElement child in foldout.contentContainer.Children())
                {
                    if (child.userData is not FieldInfo nestedField || child is HelpBox)
                        continue;

                    RegisterValueChangedCallbackByType(nestedField.FieldType, child, (value) =>
                    {
                        object currentObject = foldout.contentContainer.userData;

                        if (currentObject == null)
                            return;

                        nestedField.SetValue(currentObject, value);
                        valueCallback.Invoke(currentObject);
                    });
                }
            }

            void RegisterClampedInteger(int minValue, int maxValue, Func<int, object> converter)
            {
                field.RegisterCallback<ChangeEvent<int>>((callback) =>
                {
                    int value = Mathf.Clamp(callback.newValue, minValue, maxValue);

                    if (value != callback.newValue)
                        ((IntegerField)field).SetValueWithoutNotify(value);

                    valueCallback.Invoke(converter(value));
                });
            }
        }

        /// <summary>
        /// Gets the label of the appropriate field.
        /// </summary>
        /// <param name="field">The visual element of the field</param>
        /// <returns>The field label</returns>
        public static string GetFieldLabel(VisualElement field) => field switch
        {
            TextField textField => textField.label,
            IntegerField integerField => integerField.label,
            UnsignedIntegerField unsignedIntegerField => unsignedIntegerField.label,
            LongField longField => longField.label,
            UnsignedLongField unsignedLongField => unsignedLongField.label,
            FloatField floatField => floatField.label,
            DoubleField doubleField => doubleField.label,
            Toggle toggle => toggle.label,
            EnumField enumField => enumField.label,
            EnumFlagsField enumFlagsField => enumFlagsField.label,
            Vector2Field vector2Field => vector2Field.label,
            Vector2IntField vector2IntField => vector2IntField.label,
            Vector3Field vector3Field => vector3Field.label,
            Vector3IntField vector3IntField => vector3IntField.label,
            Vector4Field vector4Field => vector4Field.label,
            ColorField colorField => colorField.label,
            GradientField gradientField => gradientField.label,
            CurveField curveField => curveField.label,
            LayerMaskField layerMaskField => layerMaskField.label,
            RenderingLayerMaskField renderingLayerMaskField => renderingLayerMaskField.label,
            RectField rectField => rectField.label,
            RectIntField rectIntField => rectIntField.label,
            BoundsField boundsField => boundsField.label,
            BoundsIntField boundsIntField => boundsIntField.label,
            ObjectField objectField => objectField.label,
            Foldout foldout => foldout.text,
            _ => null,
        };

        /// <summary>
        /// Gets the value of the appropriate field.
        /// </summary>
        /// <param name="field">The visual element of the field</param>
        /// <returns>The field value</returns>
        public static object GetFieldValue(VisualElement field) => field switch
        {
            TextField textField => textField.value,
            IntegerField integerField => integerField.value,
            UnsignedIntegerField unsignedIntegerField => unsignedIntegerField.value,
            LongField longField => longField.value,
            UnsignedLongField unsignedLongField => unsignedLongField.value,
            FloatField floatField => floatField.value,
            DoubleField doubleField => doubleField.value,
            Toggle toggle => toggle.value,
            EnumField enumField => enumField.value,
            EnumFlagsField enumFlagsField => enumFlagsField.value,
            Vector2Field vector2Field => vector2Field.value,
            Vector2IntField vector2IntField => vector2IntField.value,
            Vector3Field vector3Field => vector3Field.value,
            Vector3IntField vector3IntField => vector3IntField.value,
            Vector4Field vector4Field => vector4Field.value,
            ColorField colorField => colorField.value,
            GradientField gradientField => gradientField.value,
            CurveField curveField => curveField.value,
            LayerMaskField layerMaskField => (LayerMask)layerMaskField.value,
            RenderingLayerMaskField renderingLayerMaskField => (RenderingLayerMask)renderingLayerMaskField.value,
            RectField rectField => rectField.value,
            RectIntField rectIntField => rectIntField.value,
            BoundsField boundsField => boundsField.value,
            BoundsIntField boundsIntField => boundsIntField.value,
            ObjectField objectField => objectField.value,
            Foldout foldout => foldout.contentContainer.userData,
            _ => null,
        };

        /// <summary>
        /// Sets the value of the appropriate field.
        /// </summary>
        /// <param name="field">The visual element of the field</param>
        /// <param name="value">The value to set</param>
        /// <param name="notify">Whether to call the value change callback when setting the value</param>
        public static void SetFieldValue(VisualElement field, object value, bool notify = false)
        {
            switch (field)
            {
                case TextField textField:
                    SetValue(textField, value?.ToString() ?? string.Empty);
                    break;

                case IntegerField integerField:
                    SetValue(integerField, Convert.ToInt32(value));
                    break;

                case UnsignedIntegerField unsignedIntegerField:
                    SetValue(unsignedIntegerField, (uint)value);
                    break;

                case LongField longField:
                    SetValue(longField, (long)value);
                    break;

                case UnsignedLongField unsignedLongField:
                    SetValue(unsignedLongField, (ulong)value);
                    break;

                case FloatField floatField:
                    SetValue(floatField, (float)value);
                    break;

                case DoubleField doubleField:
                    SetValue(doubleField, (double)value);
                    break;

                case Toggle toggle:
                    SetValue(toggle, (bool)value);
                    break;

                case EnumField enumField:
                    SetValue(enumField, (Enum)value);
                    break;

                case EnumFlagsField enumFlagsField:
                    SetValue(enumFlagsField, (Enum)value);
                    break;

                case Vector2Field vector2Field:
                    SetValue(vector2Field, (Vector2)value);
                    break;

                case Vector2IntField vector2IntField:
                    SetValue(vector2IntField, (Vector2Int)value);
                    break;

                case Vector3Field vector3Field:
                    SetValue(vector3Field, (Vector3)value);
                    break;

                case Vector3IntField vector3IntField:
                    SetValue(vector3IntField, (Vector3Int)value);
                    break;

                case Vector4Field vector4Field:
                    SetValue(vector4Field, (Vector4)value);
                    break;

                case ColorField colorField:
                    SetValue(colorField, value is Color32 color32 ? (Color)color32 : (Color)value);
                    break;

                case GradientField gradientField:
                    SetValue(gradientField, (Gradient)value);
                    break;

                case CurveField curveField:
                    SetValue(curveField, (AnimationCurve)value);
                    break;

                case LayerMaskField layerMaskField:
                    SetValue(layerMaskField, value is LayerMask layerMask ? layerMask.value : (int)value);
                    break;

                case RenderingLayerMaskField renderingLayerMaskField:
                    SetValue(renderingLayerMaskField, value is RenderingLayerMask renderingLayerMask ? renderingLayerMask.value : (uint)value);
                    break;

                case RectField rectField:
                    SetValue(rectField, (Rect)value);
                    break;

                case RectIntField rectIntField:
                    SetValue(rectIntField, (RectInt)value);
                    break;

                case BoundsField boundsField:
                    SetValue(boundsField, (Bounds)value);
                    break;

                case BoundsIntField boundsIntField:
                    SetValue(boundsIntField, (BoundsInt)value);
                    break;

                case ObjectField objectField:
                    SetValue(objectField, (Object)value);
                    break;

                case Foldout foldout:
                    foldout.contentContainer.userData = value;

                    if (value == null)
                        break;

                    foreach (VisualElement child in foldout.contentContainer.Children())
                    {
                        if (child.userData is not FieldInfo nestedField || child is HelpBox)
                            continue;

                        SetFieldValue(child, nestedField.GetValue(value), notify);
                    }
                    break;
            }

            void SetValue<T>(INotifyValueChanged<T> targetField, T fieldValue)
            {
                if (notify)
                {
                    targetField.value = fieldValue;
                }
                else
                {
                    targetField.SetValueWithoutNotify(fieldValue);
                }
            }
        }

        /// <summary>
        /// Bind a field to the target member value.
        /// </summary>
        /// <param name="field">The field visual element</param>
        /// <param name="memberInfo">The member to bind</param>
        /// <param name="targetObject">The target object of the member</param>
        public static void BindFieldToMember(VisualElement field, MemberInfo memberInfo, object targetObject)
        {
            UpdateVisualElement(field, () =>
            {
                object memberValue = ReflectionUtils.GetMemberInfoValue(memberInfo, targetObject);
                SetFieldValue(field, memberValue);
            });
        }

        #region NON_GUI_RELATED_UTILITY_FUNCITONS

        /// <summary>
        /// A short handy version of Debug.Log.
        /// </summary>
        /// <param name="message">The message to print</param>
        protected static void Print(object message) => Debug.Log(message);

        /// <summary>
        /// Checks if a collection is null or has no members.
        /// </summary>
        /// <param name="collection">The collection to check</param>
        /// <returns>False is the collection is null or has no members, true otherwise</returns>
        public static bool IsCollectionValid(ICollection collection) => collection != null && collection.Count != 0;
        #endregion
    }
}
