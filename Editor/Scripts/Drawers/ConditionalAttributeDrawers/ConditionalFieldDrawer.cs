using System;
using UnityEditor;
using System.Reflection;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using System.Collections.Generic;
using EditorAttributes.Editor.Utility;
using Object = UnityEngine.Object;

namespace EditorAttributes.Editor
{
    [CustomPropertyDrawer(typeof(ConditionalFieldAttribute))]
    public class ConditionalFieldDrawer : PropertyDrawerBase
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var conditionalAttribute = attribute as ConditionalFieldAttribute;

            HelpBox errorBox = new();
            PropertyField propertyField = CreatePropertyField(property);

            UpdateVisualElement(propertyField, () =>
            {
                bool canActivateProperty = CanActivateProperty(conditionalAttribute, property, errorBox);

                switch (conditionalAttribute.ConditionResult)
                {
                    case ConditionResult.ShowHide:
                        propertyField.style.display = canActivateProperty ? DisplayStyle.Flex : DisplayStyle.None;
                        break;

                    case ConditionResult.EnableDisable:
                        propertyField.SetEnabled(canActivateProperty);
                        break;
                }

                DisplayErrorBox(propertyField, errorBox);
            });

            return propertyField;
        }

        private bool CanActivateProperty(ConditionalFieldAttribute attribute, SerializedProperty property, HelpBox errorBox)
        {
            List<bool> booleanList = new();
            string[] conditionNames = attribute.ConditionNames;

            foreach (string conditionName in conditionNames)
            {
                MemberInfo memberInfo = ReflectionUtils.GetValidMemberInfo(conditionName, property);

                if (memberInfo == null)
                {
                    errorBox.text = $"The provided condition <b>{conditionName}</b> could not be found";
                    continue;
                }

                Type memberInfoType = ReflectionUtils.GetMemberInfoType(memberInfo);
                object memberInfoValue = ReflectionUtils.GetMemberInfoValue(memberInfo, property);

                if (memberInfoType == typeof(bool))
                {
                    booleanList.Add((bool)memberInfoValue);
                }
                else if (memberInfoType.IsEnum)
                {
                    if (!IsCollectionValid(attribute.EnumValues))
                    {
                        errorBox.text = "An enum condition was passed but no enum values to check against were defined";
                        continue;
                    }

                    if (attribute.EnumValues.Length != conditionNames.Length)
                    {
                        errorBox.text = "The number of the enum values needs to match the number of the given conditions";
                        continue;
                    }

                    booleanList.Add((int)memberInfoValue == attribute.EnumValues[Array.IndexOf(conditionNames, conditionName)]);
                }
                else if (typeof(Object).IsAssignableFrom(memberInfoType))
                {
                    booleanList.Add((Object)memberInfoValue != null);
                }
                else
                {
                    errorBox.text = $"The provided condition <b>{conditionName}</b> is not a valid boolean, enum or Unity object";
                }
            }

            for (int i = 0; i < booleanList.Count; i++)
            {
                if (!(attribute.NegatedValues == null || attribute.NegatedValues.Length == 0))
                {
                    if (attribute.NegatedValues[i])
                        booleanList[i] = !booleanList[i];
                }

                switch (attribute.ConditionType)
                {
                    case ConditionType.AND:
                    {
                        if (!booleanList[i])
                            return false;
                    }
                    continue;

                    case ConditionType.OR:
                    {
                        if (booleanList[i])
                            return true;
                    }
                    continue;

                    case ConditionType.NAND:
                    {
                        if (!booleanList[i])
                            return true;
                    }
                    continue;

                    case ConditionType.NOR:
                    {
                        if (booleanList[i])
                            return false;
                    }
                    continue;
                }
            }

            return attribute.ConditionType switch
            {
                ConditionType.AND => true,
                ConditionType.NOR => true,
                _ => false,
            };
        }
    }
}
