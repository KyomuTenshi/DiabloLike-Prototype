using UnityEngine;

namespace DiabloLike.Gameplay
{
    [CreateAssetMenu(menuName = "Skills/Basic Attack")]
    public class BasicAttackSkill : Skill
    {
        public override void AttemptToPerformSkill(CharacterManager characterPerformingSkill)
        {
            // 0. If there is no target, simply walk to the clicked area.
            // 1. Check whether we are close enough to the target.
            // 2. If we are not, move to the target.
            // 3. If we are, play the attack animation.
        }

        public override void SuccessfullyPerformSkill(CharacterManager characterPerformingSkill)
        {
            // 1. Check whether the target is within damage range.
            // 2. If it is, apply the damage effect to the target.
        }
    }
}
