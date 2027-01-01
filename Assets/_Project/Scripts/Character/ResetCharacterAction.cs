using UnityEngine;

namespace DiabloLike.Gameplay
{
    // Lives on the Empty state of the Override layer, which is entered once an action animation has finished.
    public class ResetCharacterAction : StateMachineBehaviour
    {
        private CharacterManager character;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (character == null)
                character = animator.GetComponent<CharacterManager>();

            if (character == null)
                return;

            character.isPerformingAction = false;
        }
    }
}
