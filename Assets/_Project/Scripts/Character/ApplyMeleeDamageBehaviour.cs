using UnityEngine;

namespace DiabloLike.Gameplay
{
    // Sits on an attack state and deals the damage at the moment the swing connects.
    // Used instead of an animation event, so the imported clip does not have to be edited.
    public class ApplyMeleeDamageBehaviour : StateMachineBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float hitTime = 0.3f;

        private bool hasApplied;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            hasApplied = false;
        }

        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (hasApplied || stateInfo.normalizedTime < hitTime)
                return;

            hasApplied = true;

            if (animator.TryGetComponent(out CharacterCombatManager combatManager))
                combatManager.ApplyMeleeDamage();
        }
    }
}
