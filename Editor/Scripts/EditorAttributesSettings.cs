using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEditor.Build;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using System.Collections.Generic;
using FilePath = UnityEditor.FilePathAttribute;

namespace EditorAttributes.Editor
{
    [@FilePath("ProjectSettings/EditorAttributesSettings.asset", FilePath.Location.ProjectFolder)]
    internal class EditorAttributesSettings : ScriptableSingleton<EditorAttributesSettings>
    {
        private const int CURRENT_SETTINGS_VERSION = 1;

        [SerializeField, HideInInspector] private int settingsVersion;

        [Tooltip("Disables the drawing of the editor by the editor extension script, usefull if you want to override the base UnityEngine.Object yourself.\nNote that some attributes like Button, PropertyOrder and ShowInInspector will stop working.")]
        [SerializeField] internal bool disableEditorExtension;

        [Tooltip("Disables automatic validation when building the project.")]
        [SerializeField] internal bool disableBuildValidation;

        [Tooltip("Use the legacy validation behavior where boolean conditions returning true indicate a validation failure.")]
        [MessageBox("You are currently using the legacy boolean validation evaluation where boolean conditions returning true indicate a validation failure. " +
            "You should disable this setting and migrate all your project validations to be inverted. " +
            "This option will be removed in the future and the new validation evaluation will be the default for all projects.", nameof(useLegacyBooleanValidation), MessageMode.Warning)]
        [SerializeField] internal bool useLegacyBooleanValidation;

        [Tooltip("Time in milliseconds to wait for the asset preview to load, increase this value if the previews are not showing up.")]
        [SerializeField, Suffix("ms")] internal int assetPreviewLoadTime = 20;

        [Space, Tooltip("Define custom units for use with UnitField Attribute.")]
        [SerializeField, DataTable] internal UnitDefinition[] customUnitDefinitions;

        [MessageBox(nameof(messageBoxText), nameof(CheckValidUnitDefinitions), MessageMode.Warning, StringInputMode.Dynamic)]
        [SerializeField] private Void messageBoxHolder;

        private string messageBoxText;

        void OnValidate() => UnitConverter.UnitConversionMap = UnitConverter.GenerateConversionMap();

        [InitializeOnLoadMethod]
        private static void InitializeSettings()
        {
            bool settingsExist = File.Exists(GetFilePath());

            if (instance.settingsVersion >= CURRENT_SETTINGS_VERSION)
                return;

            if (settingsExist)
                instance.MigrateSettings();

            instance.settingsVersion = CURRENT_SETTINGS_VERSION;
            instance.SaveSettings();
        }

        private void MigrateSettings()
        {
            if (settingsVersion < 1)
                useLegacyBooleanValidation = true;
        }

        internal void AddCustomDefinitions()
        {
            HashSet<UnitDefinition> unitDefinitions = UnitConverter.UNIT_DEFINITIONS;

            unitDefinitions.RemoveWhere((unitDefinition) => unitDefinition.unit == Unit.Custom);

            if (customUnitDefinitions == null)
                return;

            foreach (UnitDefinition customUnitDefinition in customUnitDefinitions)
            {
                if (string.IsNullOrWhiteSpace(customUnitDefinition.unitName) || string.IsNullOrWhiteSpace(customUnitDefinition.unitLabel))
                    continue;

                if (customUnitDefinition.category != UnitCategory.Custom)
                {
                    customUnitDefinition.categoryName = customUnitDefinition.category.ToString();
                }
                else if (string.IsNullOrWhiteSpace(customUnitDefinition.unitName))
                {
                    continue;
                }
            }

            unitDefinitions.UnionWith(customUnitDefinitions);
        }

        internal void SaveSettings() => Save(true);

        private bool CheckValidUnitDefinitions()
        {
            if (customUnitDefinitions == null)
                return false;

            foreach (UnitDefinition customUnitDefinition in customUnitDefinitions)
            {
                if (string.IsNullOrWhiteSpace(customUnitDefinition.unitName))
                {
                    messageBoxText = "Custom unit name cannot be empty";
                    return true;
                }

                if (customUnitDefinition.category == UnitCategory.Custom && string.IsNullOrWhiteSpace(customUnitDefinition.categoryName))
                {
                    messageBoxText = "Custom unit category name cannot be empty";
                    return true;
                }

                if (string.IsNullOrWhiteSpace(customUnitDefinition.unitLabel))
                {
                    messageBoxText = "Custom unit label cannot be empty";
                    return true;
                }
            }

            messageBoxText = string.Empty;
            return false;
        }
    }

    internal class EditorAttributesSettingsProvider : SettingsProvider
    {
        private const string EDITOR_EXTENSION_DEFINE = "DISABLE_EDITOR_EXTENTION";

        internal EditorAttributesSettingsProvider(string path, SettingsScope scope) : base(path, scope) { }

        public override void OnActivate(string searchContext, VisualElement rootElement)
        {
            SerializedObject serializedObject = new(EditorAttributesSettings.instance);

            Label header = new("Editor Attributes")
            {
                style =
                {
                    fontSize = 19f,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    justifyContent = Justify.FlexEnd,
                    height = 19f,
                    marginTop = 1f,
                    marginLeft = 9f,
                    marginBottom = 12f
                }
            };

            Button helpButton = new(() => Application.OpenURL("https://editorattributesdocs.readthedocs.io/en/latest/GettingStarted/editorattributessettings.html"))
            {
                tooltip = "Open reference for EditorAttributes Settings.",
                style =
                {
                    borderTopLeftRadius = 0f, borderTopRightRadius = 0f, borderBottomLeftRadius = 0f, borderBottomRightRadius = 0f,
                    borderTopWidth = 0f, borderBottomWidth = 0f, borderLeftWidth = 0f, borderRightWidth = 0f,
                    paddingBottom = 0f, paddingTop = 0f, paddingLeft = 0f, paddingRight = 0f,
                    marginTop = 0f, marginBottom = 0f, marginLeft = 0f, marginRight = 0f,
                    width = 16.6f, height = 16.6f,
                    alignSelf = Align.FlexEnd,
                    backgroundColor = Color.clear,
                    backgroundImage = (Texture2D)EditorGUIUtility.IconContent("d__Help@2x").image
                }
            };

            helpButton.RegisterCallback<MouseOverEvent>((callack) => helpButton.style.backgroundColor = new Color(0.3f, 0.3f, 0.3f, 1f));
            helpButton.RegisterCallback<MouseOutEvent>((callack) => helpButton.style.backgroundColor = Color.clear);

            InspectorElement inspectorElement = new(serializedObject);

            inspectorElement.Q<ObjectField>("unity-input-m_Script")?.parent.RemoveFromHierarchy(); // Remove the auto-generated script field
            inspectorElement.Q<Toggle>("unity-input-disableEditorExtension").RegisterValueChangedCallback((changeEvent) => ToggleExtensionDefine(changeEvent.newValue));

            header.Add(helpButton);

            rootElement.Add(header);
            rootElement.Add(inspectorElement);
        }

        public override void OnDeactivate() => EditorAttributesSettings.instance.SaveSettings();

        [SettingsProvider]
        internal static SettingsProvider CreateSettingsProvider() => new EditorAttributesSettingsProvider("Project/EditorAttributes", SettingsScope.Project)
        {
            keywords = new HashSet<string>(new[] { "EditorAttributes", "Editor", "Attributes" })
        };

        private void ToggleExtensionDefine(bool toggle)
        {
            NamedBuildTarget target = NamedBuildTarget.FromBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
            string currentDefines = PlayerSettings.GetScriptingDefineSymbols(target);

            List<string> listedDefines = currentDefines.Split(';').Where((define) => !string.IsNullOrWhiteSpace(define)).ToList();

            if (toggle)
            {
                if (!listedDefines.Contains(EDITOR_EXTENSION_DEFINE))
                    listedDefines.Add(EDITOR_EXTENSION_DEFINE);
            }
            else
            {
                listedDefines.Remove(EDITOR_EXTENSION_DEFINE);
            }

            string newDefines = string.Join(";", listedDefines);

            // Avoid triggering a recompile when nothing has changed.
            if (newDefines != currentDefines)
                PlayerSettings.SetScriptingDefineSymbols(target, newDefines);
        }
    }
}
