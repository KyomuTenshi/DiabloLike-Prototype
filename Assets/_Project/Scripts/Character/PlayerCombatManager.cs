using System.Collections;
using DiabloLike.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DiabloLike.Gameplay
{
    public class PlayerCombatManager : CharacterCombatManager
    {
        private PlayerManager player;

        protected override void Awake()
        {
            base.Awake();

            player = GetComponent<PlayerManager>();
        }

        public override void AttemptToMoveToTargetPositionAndAttack(CharacterManager attackTarget)
        {
            if (moveToAttackTargetCoroutine != null)
                StopCoroutine(moveToAttackTargetCoroutine);

            moveToAttackTargetCoroutine = StartCoroutine(MoveToAttackTargetCoroutine(attackTarget));
        }

        protected override IEnumerator MoveToAttackTargetCoroutine(CharacterManager attackTarget)
        {
            WeaponItem mainHandWeapon = player.playerInventoryManager.mainWeapon;
            float minimumDistanceRequired = 1;

            // A longer weapon lets the character strike from further away.
            if (mainHandWeapon != null)
                minimumDistanceRequired += mainHandWeapon.addedRange;

            float distanceFromTarget = Vector3.Distance(
                GetMyFrontFacingAttackPosition(attackTarget), GetAttackTargetFrontFacingPosition(attackTarget));

            // The second check ends the approach when the two colliders already overlap.
            float touchingDistance = player.characterCollider.radius + attackTarget.characterCollider.radius;

            while (distanceFromTarget > minimumDistanceRequired &&
                   Vector3.Distance(transform.position, attackTarget.transform.position) > touchingDistance)
            {
                distanceFromTarget = Vector3.Distance(
                    GetMyFrontFacingAttackPosition(attackTarget), GetAttackTargetFrontFacingPosition(attackTarget));
                player.playerLocomotionManager.MovePlayerToPosition(attackTarget.transform.position);
                yield return null;
            }

            Attack(attackTarget);
        }

        protected override IEnumerator AttackCoroutine(CharacterManager attackTarget)
        {
            player.isPerformingAction = true;
            player.playerLocomotionManager.MovePlayerToPosition(transform.position);
            player.playerAnimatorManager.PlayTargetActionAnimation("Test_Attack_01", 0.2f);

            // Without a target (attacking in place), turn towards the mouse.
            while (player.isPerformingAction && attackTarget == null)
            {
                Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

                if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, WorldUtilityManager.instance.GetEnviroLayers()))
                    TrackPosition(hit.point);

                yield return null;
            }

            // With a target, keep facing it for the duration of the attack.
            while (player.isPerformingAction && attackTarget != null)
            {
                TrackPosition(attackTarget.transform.position);
                yield return null;
            }
        }

        private void TrackPosition(Vector3 position)
        {
            Vector3 targetDirection = position - transform.position;
            targetDirection.y = 0;
            targetDirection.Normalize();

            if (targetDirection == Vector3.zero)
                return;

            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, attackTrackingSpeed * Time.deltaTime);
        }

        public void CheckForTarget()
        {
            if (Mouse.current == null || Camera.main == null)
                return;

            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, WorldUtilityManager.instance.GetCharacterLayers()))
            {
                CharacterManager hoveredCharacter = hit.collider.GetComponent<CharacterManager>();

                // The player has a collider on the same layer, and must never become its own target.
                if (hoveredCharacter != null && hoveredCharacter != player)
                    currentTarget = hoveredCharacter;
            }
            else
            {
                currentTarget = null;
            }
        }
    }
}
