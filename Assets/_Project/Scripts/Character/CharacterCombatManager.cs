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

        [Header("Tracking")]
        public float attackTrackingSpeed = 25f; // How fast the character turns towards its target while attacking.

        [Header("Target")]
        public CharacterManager currentTarget; // The character you are currently mousing over.

        protected Coroutine moveToAttackTargetCoroutine;
        protected Coroutine attackCoroutine;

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

        public virtual void Attack(CharacterManager attackTarget)
        {
            if (attackCoroutine != null)
                StopCoroutine(attackCoroutine);

            attackCoroutine = StartCoroutine(AttackCoroutine(attackTarget));
        }

        protected virtual IEnumerator AttackCoroutine(CharacterManager attackTarget)
        {
            yield return null;
        }

        public void StopMoveAndAttackCoroutine()
        {
            if (moveToAttackTargetCoroutine != null)
                StopCoroutine(moveToAttackTargetCoroutine);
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

        // The position at the front edge of this character's own collider, facing the target.
        public Vector3 GetMyFrontFacingAttackPosition(CharacterManager attackTarget)
        {
            if (attackTarget == null)
                return transform.position;

            float minimumDistance = 0.1f;

            Vector3 targetsDirection = (attackTarget.transform.position - transform.position).normalized;
            float stoppingDistance = character.characterCollider.radius + minimumDistance;
            return transform.position + targetsDirection * stoppingDistance;
        }

        private void OnDrawGizmos()
        {
            // Both positions need the character and collider references, which only exist in Play Mode.
            if (character == null || currentTarget == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(GetAttackTargetFrontFacingPosition(currentTarget), 0.2f);

            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(GetMyFrontFacingAttackPosition(currentTarget), 0.2f);
        }
    }
}
