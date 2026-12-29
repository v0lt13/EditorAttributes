using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.Collections.Generic;

namespace EditorAttributes.Editor
{
    [CustomPropertyDrawer(typeof(AnimatorStateDropdownAttribute))]
    public class AnimatorStateDropdownDrawer : AnimatorDropdownDrawer
    {
        protected override string AnimatorFieldName => ((AnimatorStateDropdownAttribute)attribute).AnimatorFieldName;

        protected override List<string> GetChoices(AnimatorController controller)
        {
            List<string> choices = new();
            AnimatorControllerLayer[] layers = controller.layers;

            foreach (AnimatorControllerLayer layer in layers)
            {
                AnimatorStateMachine stateMachine = layer.syncedLayerIndex >= 0 ? layers[layer.syncedLayerIndex].stateMachine : layer.stateMachine;
                CollectStateNames(stateMachine, layer.name);
            }

            return choices;

            void CollectStateNames(AnimatorStateMachine stateMachine, string path)
            {
                foreach (ChildAnimatorState childState in stateMachine.states)
                {
                    string statePath = $"{path}.{childState.state.name}";

                    if (animatorHashToName.TryAdd(Animator.StringToHash(statePath), statePath))
                        choices.Add(statePath);
                }

                foreach (ChildAnimatorStateMachine childMachine in stateMachine.stateMachines)
                    CollectStateNames(childMachine.stateMachine, $"{path}.{childMachine.stateMachine.name}");
            }
        }
    }
}
