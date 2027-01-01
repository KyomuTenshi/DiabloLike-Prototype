using System.Collections;
using System.Collections.Generic;
using DiabloLike.Core;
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
        [SerializeField] protected float attackRange = 0.5f; // Reach without a weapon.

        [Header("Target")]
        public CharacterManager currentTarget; // The character you are currently mousing over.
        [SerializeField] protected TargetDirection currentTargetDirection; // Shown for debugging.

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

        // DAMAGE TARGET
        public virtual void ApplyMeleeDamage()
        {
            CharacterInventoryManager inventory = character.characterInventoryManager;
            float maximumAttackRange = GetAttackRange(inventory != null ? inventory.mainWeapon : null);

            // How do we want to process melee damage? Check every viable target in a field of view and damage them all?
            // The range is measured between the front edges of the two colliders, so the search has to reach further.
            float searchRadius = maximumAttackRange + character.characterCollider.radius * 2 + 0.2f;
            Collider[] targetColliders = Physics.OverlapSphere(
                character.transform.position, searchRadius, WorldUtilityManager.instance.GetCharacterLayers());

            List<CharacterManager> potentialTargets = new List<CharacterManager>();
            List<TargetDirection> acceptableStrikeDirections = new List<TargetDirection>
            {
                TargetDirection.Forward,
                TargetDirection.ForwardLeft,
                TargetDirection.ForwardRight
            };

            for (int i = 0; i < targetColliders.Length; i++)
            {
                CharacterManager target = targetColliders[i].GetComponent<CharacterManager>();

                // TODO: skip friendly targets that cannot be damaged.
                if (target == null || target == character || potentialTargets.Contains(target))
                    continue;

                float distanceFromTarget = Vector3.Distance(
                    GetMyFrontFacingAttackPosition(target), GetAttackTargetFrontFacingPosition(target));

                if (distanceFromTarget > maximumAttackRange)
                    continue;

                TargetDirection targetDirection = GetAttackTargetDirection(target.transform.position);
                currentTargetDirection = targetDirection;

                if (!acceptableStrikeDirections.Contains(targetDirection))
                    continue;

                potentialTargets.Add(target);
            }

            // Do we want to only damage one target at a time?
            for (int i = 0; i < potentialTargets.Count; i++)
            {
                Debug.Log("DAMAGE TARGET: " + potentialTargets[i].gameObject.name);
            }
        }

        public float GetAttackRange(WeaponItem weapon)
        {
            float maximumAttackRange = attackRange;

            // A longer weapon lets the character strike from further away.
            if (weapon != null)
                maximumAttackRange = attackRange + weapon.addedRange;

            return maximumAttackRange;
        }

        public TargetDirection GetAttackTargetDirection(Vector3 targetPosition)
        {
            Vector3 targetDirection = targetPosition - character.transform.position;
            targetDirection.y = 0;
            targetDirection.Normalize();

            Vector3 forward = character.transform.forward;
            forward.y = 0;
            forward.Normalize();

            Vector3 right = character.transform.right;
            right.y = 0;
            right.Normalize();

            float forwardDot = Vector3.Dot(forward, targetDirection);
            float rightDot = Vector3.Dot(right, targetDirection);

            // 0 degrees is straight ahead, positive angles are to the right.
            float angle = Mathf.Atan2(rightDot, forwardDot) * Mathf.Rad2Deg;

            if (angle >= -22.5f && angle < 22.5f)
                return TargetDirection.Forward;
            if (angle >= 22.5f && angle < 67.5f)
                return TargetDirection.ForwardRight;
            if (angle >= 67.5f && angle < 112.5f)
                return TargetDirection.Right;
            if (angle >= 112.5f && angle < 157.5f)
                return TargetDirection.BackwardRight;
            if (angle >= 157.5f || angle < -157.5f)
                return TargetDirection.Backward;
            if (angle >= -157.5f && angle < -112.5f)
                return TargetDirection.BackwardLeft;
            if (angle >= -112.5f && angle < -67.5f)
                return TargetDirection.Left;

            return TargetDirection.ForwardLeft;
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
