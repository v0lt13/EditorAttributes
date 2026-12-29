using System;
using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Reflection;
using UnityEditor.Build;
using System.Collections;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using EditorAttributes.Editor.Utility;
using Object = UnityEngine.Object;

#if HAS_ADDRESSABLES_PACKAGE
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
#endif

namespace EditorAttributes.Editor
{
    /// <summary>
    /// The class that handles the validation system used by the <see cref="RequiredAttribute"/> and <see cref="ValidateAttribute"/>.
    /// </summary>
#if UNITY_6000_6_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public class EditorValidation : IPreprocessBuildWithReport
    {
        private static int BuildKillers;

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            BuildKillers = 0;

            if (!EditorAttributesSettings.instance.disableBuildValidation)
                ValidateAll();

            if (BuildKillers != 0)
                throw new BuildFailedException("Validation Failed");
        }

        /// <summary>
        /// Validates every asset and scene in the project.
        /// </summary>
        [MenuItem("Tools/EditorValidation/Validate All", priority = 0)]
        public static void ValidateAll()
        {
            ValidateAllAssets();
            ValidateAllScenes();
        }

        /// <summary>
        /// Validates all scenes in the build.
        /// </summary>
        [MenuItem("Tools/EditorValidation/Validate Scenes", priority = 2)]
        public static void ValidateAllScenes()
        {
            DoLegacyValidationWarning();

            int failedValidations = 0;
            int successfulValidations = 0;

            string[] sceneGuids = AssetDatabase.FindAssets("t:Scene");
            Scene[] previouslyOpenedScenes = GetAllOpenedScenes();

            foreach (string sceneGuid in sceneGuids)
            {
                string scenePath = AssetDatabase.GUIDToAssetPath(sceneGuid);

                if (IsPackageAsset(scenePath))
                    continue;

                if (SceneUtility.GetBuildIndexByScenePath(scenePath) == -1 && !IsAddressable(sceneGuid))
                    continue;

                Scene openedScene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);

                ValidateScene(openedScene, ref failedValidations, ref successfulValidations);

                if (previouslyOpenedScenes.All((scene) => scene.path != scenePath))
                    EditorSceneManager.CloseScene(openedScene, true);
            }

            Debug.Log($"Scenes Validated: <b>(Failed: {failedValidations}, Succeeded: {successfulValidations}, Total: {failedValidations + successfulValidations})</b>");
        }

        /// <summary>
        /// Validates all scenes currently open.
        /// </summary>
        [MenuItem("Tools/EditorValidation/Validate Open Scenes", priority = 3)]
        public static void ValidateOpenScenes()
        {
            DoLegacyValidationWarning();

            int failedValidations = 0;
            int successfulValidations = 0;

            foreach (Scene openedScene in GetAllOpenedScenes())
                ValidateScene(openedScene, ref failedValidations, ref successfulValidations);

            Debug.Log($"Scenes Validated: <b>(Failed: {failedValidations}, Succeeded: {successfulValidations}, Total: {failedValidations + successfulValidations})</b>");
        }

        /// <summary>
        /// Validates all assets in the project.
        /// </summary>
        [MenuItem("Tools/EditorValidation/Validate Assets", priority = 1)]
        public static void ValidateAllAssets()
        {
            DoLegacyValidationWarning();

            int failedValidations = 0;
            int successfulValidations = 0;

            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");

            foreach (string prefabGuid in prefabGuids)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(prefabGuid);

                if (IsPackageAsset(prefabPath))
                    continue;

                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

                ValidateComponents(prefab.GetComponentsInChildren<Component>(true), ref failedValidations, ref successfulValidations);
            }

            string[] scriptableObjectGuids = AssetDatabase.FindAssets("t:ScriptableObject");

            foreach (string scriptableObjectGuid in scriptableObjectGuids)
            {
                string scriptableObjectPath = AssetDatabase.GUIDToAssetPath(scriptableObjectGuid);

                if (IsPackageAsset(scriptableObjectPath))
                    continue;

                ScriptableObject scriptableObject = AssetDatabase.LoadAssetAtPath<ScriptableObject>(scriptableObjectPath);

                Validate(scriptableObject, ref failedValidations, ref successfulValidations);
            }

            Debug.Log($"Assets Validated: <b>(Failed: {failedValidations}, Succeeded: {successfulValidations}, Total: {failedValidations + successfulValidations})</b>");
        }

        /// <summary>
        /// Validates all fields marked for validation with an attribute.
        /// </summary>
        /// <param name="targetObject">The target object to validate</param>
        /// <param name="failedValidations">The amount of validations that failed</param>
        /// <param name="successfulValidations">The amount of validations that succeded</param>
        public static void Validate(Object targetObject, ref int failedValidations, ref int successfulValidations)
        {
            Type type = targetObject.GetType();
            FieldInfo[] fields = type.GetFields(ReflectionUtils.BINDING_FLAGS);

            foreach (FieldInfo field in fields)
            {
                string validationMessage = $"Validation failed on <b>{type.Name}.{field.Name}</b> in <b>{targetObject.name}</b>: ";

                var requiredAttribute = field.GetCustomAttribute<RequiredAttribute>();

                if (requiredAttribute != null && requiredAttribute.ThrowValidationError)
                {
                    object fieldValue = field.GetValue(targetObject);

                    if (IsNotValid(fieldValue))
                    {
                        if (requiredAttribute.BuildKiller)
                        {
                            BuildKillers++;
                            validationMessage = "<color=#FF0000><b>(Build Killer)</b></color> " + validationMessage;
                        }

                        Debug.LogError($"{validationMessage} Field not assigned", targetObject);
                        failedValidations++;
                    }
                    else
                    {
                        successfulValidations++;
                    }
                }

                var validateAttribute = field.GetCustomAttribute<ValidateAttribute>();

                if (validateAttribute != null)
                {
                    MemberInfo conditionalMember = ReflectionUtils.GetValidMemberInfo(validateAttribute.ConditionName, targetObject);

                    bool validateElements = !validateAttribute.applyToCollection && ReflectionUtils.IsTypeCollection(field.FieldType);
                    int validationCount = validateElements ? (field.GetValue(targetObject) as IList)?.Count ?? 0 : 1;

                    for (int i = 0; i < validationCount; i++)
                    {
                        var parameterValues = validateElements ? new object[] { i } : Array.Empty<object>();

                        if (HasValidationFailed(conditionalMember, targetObject, out ValidationCheck customCheck, parameterValues))
                        {
                            string customMessage = customCheck == null ? validateAttribute.ValidationMessage : customCheck.ValidationMessage;
                            bool isBuildKiller = customCheck == null ? validateAttribute.BuildKiller : customCheck.KillBuild;
                            MessageMode severety = customCheck == null ? validateAttribute.Severety : customCheck.Severety;

                            string message = validateElements ? $"Validation failed on <b>{type.Name}.{field.Name}[{i}]</b> in <b>{targetObject.name}</b>: " : validationMessage;

                            if (isBuildKiller)
                            {
                                BuildKillers++;
                                message = "<color=#FF0000><b>(Build Killer)</b></color> " + message;
                            }

                            switch (severety)
                            {
                                case MessageMode.None:
                                case MessageMode.Log:
                                    Debug.Log(message + customMessage, targetObject);
                                    break;

                                case MessageMode.Warning:
                                    Debug.LogWarning(message + customMessage, targetObject);
                                    break;

                                case MessageMode.Error:
                                    Debug.LogError(message + customMessage, targetObject);
                                    break;
                            }

                            failedValidations++;
                        }
                        else
                        {
                            successfulValidations++;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Checks to see if an asset is inside the Packages folder.
        /// </summary>
        /// <param name="assetPath">The path of the asset</param>
        /// <returns>True if the asset is inside the packages folder</returns>
        public static bool IsPackageAsset(string assetPath) => assetPath.StartsWith("Packages/");

        /// <summary>
        /// Returns an array of all the Scenes currently open in the hierarchy.
        /// </summary>
        /// <returns>Array of Scenes in the Hierarchy</returns>
        public static Scene[] GetAllOpenedScenes()
        {
            var scenes = new Scene[SceneManager.sceneCount];

            for (int i = 0; i < SceneManager.sceneCount; i++)
                scenes[i] = SceneManager.GetSceneAt(i);

            return scenes;
        }

        private static void ValidateScene(Scene scene, ref int failedValidations, ref int successfulValidations)
        {
            GameObject[] rootObjects = scene.GetRootGameObjects();

            foreach (GameObject rootObject in rootObjects)
            {
                // Check all children recursively
                Transform[] childTransforms = rootObject.GetComponentsInChildren<Transform>(true);

                foreach (Transform childTransform in childTransforms)
                    ValidateComponents(childTransform.gameObject.GetComponents<Component>(), ref failedValidations, ref successfulValidations);
            }
        }

        private static void ValidateComponents(Component[] components, ref int failedValidations, ref int successfulValidations)
        {
            foreach (Component component in components)
            {
                if (component == null)
                    continue;

                Validate(component, ref failedValidations, ref successfulValidations);
            }
        }

        private static bool HasValidationFailed(MemberInfo memberInfo, object targetObject, out ValidationCheck customValidationCheck, params object[] methodParameters)
        {
            Type memberInfoType = ReflectionUtils.GetMemberInfoType(memberInfo);
            string errorMessage = $"Couldn't validate condition, check for any error box messages on <b>{targetObject}</b>";

            customValidationCheck = null;

            if (memberInfoType != typeof(bool) && memberInfoType != typeof(ValidationCheck))
            {
                Debug.LogError(errorMessage, (Object)targetObject);
                return true;
            }

            if (memberInfo is MethodInfo method && method.GetParameters().Length != methodParameters.Length)
            {
                Debug.LogError($"Validation method <b>{method.Name}</b> expects {method.GetParameters().Length} parameters but received {methodParameters.Length}.", (Object)targetObject);
                return true;
            }

            object memberInfoValue = ReflectionUtils.GetMemberInfoValue(memberInfo, targetObject, methodParameters);

            if (memberInfoValue is bool conditionValue)
                return EditorAttributesSettings.instance.useLegacyBooleanValidation ? conditionValue : !conditionValue;

            if (memberInfoValue is ValidationCheck validationCheck)
            {
                customValidationCheck = validationCheck;
                return !validationCheck.PassedCheck;
            }

            return false;
        }

        private static bool IsAddressable(string guid)
        {
#if HAS_ADDRESSABLES_PACKAGE
            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;

            if (settings == null)
                return false;

            foreach (AddressableAssetGroup group in settings.groups)
            {
                if (group == null || group.entries.Count == 0)
                    continue;

                foreach (AddressableAssetEntry entry in group.entries)
                {
                    if (entry.guid == guid)
                        return true;
                }
            }
#endif
            return false;
        }

        private static bool IsNotValid(object fieldValue) => fieldValue == null || fieldValue.Equals(null);

        private static void DoLegacyValidationWarning()
        {
            if (EditorAttributesSettings.instance.useLegacyBooleanValidation)
                Debug.LogWarning("You are currently using the legacy boolean validation evaluation where boolean conditions returning true indicate a validation failure. " +
                    "You should disable the <i>useLegacyBooleanValidation</i> option in the project settings and migrate all your project validations to be inverted. " +
                    "This option will be removed in the future and the new validation evaluation will be the default for all projects.");
        }
    }
}
