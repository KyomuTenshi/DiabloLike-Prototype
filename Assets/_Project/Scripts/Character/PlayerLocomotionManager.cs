using System.Collections;
using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class PlayerLocomotionManager : MonoBehaviour
    {
        private PlayerManager player;
        private Coroutine hasReachedDestinationCoroutine;
        [SerializeField] private float rotationSpeed = 360f;

        [Header("Movement Position")]
        public Vector3 movementPosition;

        private void Awake()
        {
            player = GetComponent<PlayerManager>();
        }

        public void HandleMovement()
        {
            SyncCharacterWithAgent();
        }

        public void MovePlayerToPosition(Vector3 newPosition)
        {
            player.navMeshAgent.SetDestination(newPosition);

            if (hasReachedDestinationCoroutine != null)
                StopCoroutine(hasReachedDestinationCoroutine);

            player.playerNetworkManager.isMoving.Value = true;
            hasReachedDestinationCoroutine = StartCoroutine(HasReachedDestinationCoroutine());
        }

        private IEnumerator HasReachedDestinationCoroutine()
        {
            // While the path of the NavMesh agent is still being calculated, wait.
            while (player.navMeshAgent.pathPending)
            {
                yield return null;
            }

            while (player.navMeshAgent.remainingDistance > player.navMeshAgent.stoppingDistance)
            {
                yield return null;
            }

            player.playerNetworkManager.isMoving.Value = false;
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
