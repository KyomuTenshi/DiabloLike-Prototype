using System.Collections;
using DiabloLike.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DiabloLike.Gameplay
{
    public class PlayerCombatManager : CharacterCombatManager
    {
        public override void AttemptToMoveToTargetPositionAndAttack(CharacterManager attackTarget)
        {
            if (moveToAttackTargetCoroutine != null)
                StopCoroutine(moveToAttackTargetCoroutine);

            moveToAttackTargetCoroutine = StartCoroutine(MoveToAttackTargetCoroutine(attackTarget));
        }

        protected override IEnumerator MoveToAttackTargetCoroutine(CharacterManager attackTarget)
        {
            // Walking into attack range comes next.
            yield return null;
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
