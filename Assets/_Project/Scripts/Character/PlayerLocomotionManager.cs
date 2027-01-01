using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class PlayerLocomotionManager : CharacterLocomotionManager
    {
        private PlayerManager player;
        [SerializeField] private float rotationSpeed = 360f;

        [Header("Movement Position")]
        public Vector3 movementPosition;

        protected override void Awake()
        {
            base.Awake();

            player = GetComponent<PlayerManager>();
        }

        public void HandleMovement()
        {
            SyncCharacterWithAgent();
        }

        // Use this if you desire to move the character with root motion (animation movement).
        private void SyncCharacterWithAgent()
        {
            if (player.playerNetworkManager.isMoving.Value)
            {
                // Turn towards the next corner of the path at a limited rate, so root motion cannot circle the target forever.
                Vector3 desiredDestinationDirection = player.navMeshAgent.steeringTarget - player.transform.position;

                if (desiredDestinationDirection.sqrMagnitude > 0.001f)
                {
                    desiredDestinationDirection.y = 0;
                    Quaternion targetRotation = Quaternion.LookRotation(desiredDestinationDirection);

                    transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                }
            }

            player.navMeshAgent.transform.localPosition = Vector3.zero;
            player.navMeshAgent.transform.localRotation = Quaternion.identity;
        }
    }
}
