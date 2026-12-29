using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using System.Reflection;
using UnityEngine.UIElements;
using EditorAttributes.Editor.Utility;
using Object = UnityEngine.Object;

namespace EditorAttributes.Editor
{
    public class ButtonDrawer
    {
        internal static VisualElement DrawButton(MethodInfo function, ButtonAttribute buttonAttribute, Object[] targets)
        {
            ParameterInfo[] functionParameters = function.GetParameters();

            if (functionParameters.Length == 0) // Parameterless button
                return MakeButton(function, buttonAttribute, () => PropertyDrawerBase.InvokeFunctionOnAllTargets(targets, function.Name, null, buttonAttribute.MakeDirty));

            object[] parameterValues = functionParameters.Select(GetParameterDefaultValue).ToArray();

            VisualElement root = new();
            VisualElement button = MakeButton(function, buttonAttribute, () => PropertyDrawerBase.InvokeFunctionOnAllTargets(targets, function.Name, parameterValues, buttonAttribute.MakeDirty));
            Foldout foldout = new()
            {
                text = "Parameters",
                value = false
            };

            PropertyDrawerBase.ApplyBoxStyle(root);
            PropertyDrawerBase.ApplyBoxStyle(foldout);

            foldout.style.unityFontStyleAndWeight = FontStyle.Bold;
            foldout.style.paddingLeft = 15f;

            // Create parameter fields
            for (int i = 0; i < functionParameters.Length; i++)
            {
                ParameterInfo parameter = functionParameters[i];
                VisualElement field = PropertyDrawerBase.CreateFieldForType(parameter.ParameterType, parameter.Name, parameterValues[i]);

                int index = i; // Local copy for the lambda

                PropertyDrawerBase.RegisterValueChangedCallbackByType(parameter.ParameterType, field, (valueCallback) => parameterValues[index] = valueCallback);

                field.SetEnabled(targets.Length <= 1);
                field.style.unityFontStyleAndWeight = FontStyle.Normal;

                foldout.Add(field);
            }

            root.Add(button);
            root.Add(foldout);

            return root;
        }

        private static VisualElement MakeButton(MethodInfo function, ButtonAttribute buttonAttribute, Action buttonLogic)
        {
            string buttonLabel = string.IsNullOrWhiteSpace(buttonAttribute.ButtonLabel) ? function.Name : buttonAttribute.ButtonLabel;
            string buttonTooltip = string.Empty;

            var tooltipAttribute = function?.GetCustomAttribute<TooltipAttribute>();

            if (tooltipAttribute != null)
                buttonTooltip = tooltipAttribute.tooltip;

            if (buttonAttribute.IsRepetable)
            {
                RepeatButton repeatButton = new(buttonLogic, buttonAttribute.PressDelay, buttonAttribute.RepetitionInterval)
                {
                    text = buttonLabel,
                    tooltip = buttonTooltip
                };

                repeatButton.style.height = buttonAttribute.ButtonHeight;
                repeatButton.AddToClassList(Button.ussClassName);

                return repeatButton;
            }
            else
            {
                Button button = new(buttonLogic)
                {
                    text = buttonLabel,
                    tooltip = buttonTooltip
                };

                button.style.height = buttonAttribute.ButtonHeight;

                return button;
            }
        }

        private static object GetParameterDefaultValue(ParameterInfo parameter)
        {
            Type parameterType = parameter.ParameterType;

            if (parameter.HasDefaultValue && (parameter.DefaultValue != null || !parameterType.IsValueType))
                return parameter.DefaultValue;

            if (parameterType == typeof(string))
                return string.Empty;

            if (parameterType == typeof(Color))
                return Color.black;

            if (parameterType == typeof(Color32))
                return (Color32)Color.black;

            if (parameterType == typeof(RenderingLayerMask))
                return RenderingLayerMask.defaultRenderingLayerMask;

            if (parameterType == typeof(Gradient))
                return new Gradient();

            if (parameterType == typeof(AnimationCurve))
                return AnimationCurve.Linear(0f, 0f, 1f, 1f);

            if (parameterType.IsClass && parameterType.IsSerializable && !parameterType.IsAbstract && !typeof(Object).IsAssignableFrom(parameterType) && !ReflectionUtils.IsTypeCollection(parameterType) && parameterType.GetConstructor(Type.EmptyTypes) != null)
                return Activator.CreateInstance(parameterType);

            return parameterType.IsValueType ? Activator.CreateInstance(parameterType) : null;
        }
    }
}
