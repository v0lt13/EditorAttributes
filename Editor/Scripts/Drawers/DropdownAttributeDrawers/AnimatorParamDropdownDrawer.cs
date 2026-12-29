using UnityEditor;
using UnityEditor.Animations;
using System.Collections.Generic;

namespace EditorAttributes.Editor
{
    [CustomPropertyDrawer(typeof(AnimatorParamDropdownAttribute))]
    public class AnimatorParamDropdownDrawer : AnimatorDropdownDrawer
    {
        protected override string AnimatorFieldName => ((AnimatorParamDropdownAttribute)attribute).AnimatorFieldName;

        protected override List<string> GetChoices(AnimatorController controller)
        {
            List<string> choices = new();

            foreach (var parameter in controller.parameters)
            {
                choices.Add(parameter.name);
                animatorHashToName[parameter.nameHash] = parameter.name;
            }

            return choices;
        }
    }
}
