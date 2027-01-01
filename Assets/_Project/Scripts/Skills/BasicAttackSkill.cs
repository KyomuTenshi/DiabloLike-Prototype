using DiabloLike.Core;
using UnityEngine;

namespace DiabloLike.Gameplay
{
    [CreateAssetMenu(menuName = "Skills/Basic Attack")]
    public class BasicAttackSkill : Skill
    {
        public override void AttemptToPerformSkill(CharacterManager characterPerformingSkill)
        {
            if (characterPerformingSkill.isPerformingAction)
                return;

            // Holding shift attacks in place.
            if (WorldInputManager.instance.shift)
            {
                characterPerformingSkill.characterCombatManager.StopMoveAndAttackCoroutine();
                characterPerformingSkill.characterCombatManager.Attack(
                    characterPerformingSkill.characterCombatManager.currentTarget);
                return;
            }

            // 0. If there is no target, simply walk to the clicked area.
            if (characterPerformingSkill.characterCombatManager.currentTarget == null)
            {
                AttemptToMoveToPosition(characterPerformingSkill);
                // Cancel a previous attack approach, if one is still active.
                characterPerformingSkill.characterCombatManager.StopMoveAndAttackCoroutine();
                return;
            }

            // 1. Check whether we are close enough to the target.
            // 2. If we are not, move to the target.
            // 3. If we are, play the attack animation.
            characterPerformingSkill.characterCombatManager.AttemptToMoveToTargetPositionAndAttack(
                characterPerformingSkill.characterCombatManager.currentTarget);
        }

        public override void SuccessfullyPerformSkill(CharacterManager characterPerformingSkill)
        {
            // 1. Check whether the target is within damage range.
            // 2. If it is, apply the damage effect to the target.
        }
    }
}
