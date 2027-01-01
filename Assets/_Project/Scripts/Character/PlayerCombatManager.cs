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
            float minimumDistanceRequired = 1; // TODO: get this from the weapon being used.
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

            // Attack
            player.playerLocomotionManager.MovePlayerToPosition(transform.position);
            player.playerAnimatorManager.PlayTargetActionAnimation("Test_Attack_01", 0.2f);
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
                currentTarget = hoveredCharacter == character ? null : hoveredCharacter;
            }
            else
            {
                currentTarget = null;
            }
        }
    }
}
