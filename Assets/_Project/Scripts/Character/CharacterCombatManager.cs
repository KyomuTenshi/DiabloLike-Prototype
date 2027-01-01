using System.Collections;
using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class CharacterCombatManager : MonoBehaviour
    {
        protected CharacterManager character;

        [Header("Skills")]
        public Skill primarySkill;
        public Skill secondarySkill;

        [Header("Target")]
        public CharacterManager currentTarget; // The character you are currently mousing over.

        protected Coroutine moveToAttackTargetCoroutine;

        protected virtual void Awake()
        {
            character = GetComponent<CharacterManager>();
        }

        public virtual void AttemptToMoveToTargetPositionAndAttack(CharacterManager attackTarget)
        {
        }

        protected virtual IEnumerator MoveToAttackTargetCoroutine(CharacterManager attackTarget)
        {
            yield return null;
        }

        // The position at the edge of the target's collider that faces this character.
        // "Front" is relative to the attacker: when approaching a target from behind, its back is the front.
        public Vector3 GetAttackTargetFrontFacingPosition(CharacterManager attackTarget)
        {
            if (attackTarget == null)
                return transform.position;

            // How far the character stays from the edge of the target's collider.
            float minimumDistance = 0.1f;

            Vector3 targetsDirection = (transform.position - attackTarget.transform.position).normalized;
            float stoppingDistance = attackTarget.characterCollider.radius + character.characterCollider.radius + minimumDistance;
            return attackTarget.transform.position + targetsDirection * stoppingDistance;
        }
    }
}
