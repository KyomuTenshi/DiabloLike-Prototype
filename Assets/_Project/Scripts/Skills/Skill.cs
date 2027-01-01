using DiabloLike.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DiabloLike.Gameplay
{
    public class Skill : ScriptableObject
    {
        [Header("Skill Information")]
        public string skillName;
        [TextArea] public string skillDescription;
        public Sprite skillIcon;
        public int skillID; // Used to get the skill from a database when saving and loading.

        [Header("Animation")]
        public string skillAnimation; // Played when attempting to use this skill.

        [Header("Skill Costs")]
        public int baseManaCost = 5;

        // Why both "attempt" and "successfully"? Some skills have a wind up phase where nothing happens until a
        // specific point in the animation, and the character can be knocked out of it before the skill completes.
        public virtual void AttemptToPerformSkill(CharacterManager characterPerformingSkill)
        {
        }

        public virtual void SuccessfullyPerformSkill(CharacterManager characterPerformingSkill)
        {
        }

        public virtual bool CanIPerformThisSkill(CharacterManager characterPerformingSkill)
        {
            // Weapon and mana requirements will be checked here.
            return true;
        }

        public virtual void AttemptToMoveToPosition(CharacterManager characterPerformingSkill)
        {
            if (!characterPerformingSkill.IsOwner)
                return;

            PlayerManager playerPerformingSkill = characterPerformingSkill as PlayerManager;

            if (playerPerformingSkill == null)
                return;

            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            // Character colliders are skipped, so a click next to a character still lands on the ground.
            int walkableLayers = ~WorldUtilityManager.instance.GetCharacterLayers().value;

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, walkableLayers))
                playerPerformingSkill.playerLocomotionManager.movementPosition = hit.point;

            playerPerformingSkill.playerLocomotionManager.MovePlayerToPosition(playerPerformingSkill.playerLocomotionManager.movementPosition);
        }
    }
}
