using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace EditorAttributes.Editor
{
    [CustomPropertyDrawer(typeof(AnimatorStateDropdownAttribute))]
    public class AnimatorStateDropdownDrawer : AnimatorDropdownDrawer
    {
        protected override string AnimatorFieldName => ((AnimatorStateDropdownAttribute)attribute).AnimatorFieldName;

        protected override List<string> GetChoices(AnimatorController controller)
        {
            List<string> choices = new();

            var layers = controller.layers;

            foreach (var layer in layers)
            {
                var stateMachine = layer.syncedLayerIndex >= 0 ? layers[layer.syncedLayerIndex].stateMachine : layer.stateMachine;
                CollectStateNames(stateMachine, layer.name);
            }

            return choices;

            void CollectStateNames(AnimatorStateMachine stateMachine, string path)
            {
                foreach (var childState in stateMachine.states)
                {
                    var statePath = $"{path}.{childState.state.name}";

                    if (_animatorHashToName.TryAdd(Animator.StringToHash(statePath), statePath))
                    {
                        choices.Add(statePath);
                    }
                }

                foreach (var childMachine in stateMachine.stateMachines)
                {
                    CollectStateNames(childMachine.stateMachine, $"{path}.{childMachine.stateMachine.name}");
                }
            }
        }
    }
}
