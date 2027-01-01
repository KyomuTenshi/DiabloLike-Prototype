using System.Collections;
using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class CharacterLocomotionManager : MonoBehaviour
    {
        private CharacterManager character;
        protected Coroutine hasReachedDestinationCoroutine;

        protected virtual void Awake()
        {
            character = GetComponent<CharacterManager>();
        }

        public void MovePlayerToPosition(Vector3 newPosition)
        {
            character.navMeshAgent.SetDestination(newPosition);

            if (hasReachedDestinationCoroutine != null)
                StopCoroutine(hasReachedDestinationCoroutine);

            character.characterNetworkManager.isMoving.Value = true;
            hasReachedDestinationCoroutine = StartCoroutine(HasReachedDestinationCoroutine());
        }

        protected IEnumerator HasReachedDestinationCoroutine()
        {
            // While the path of the NavMesh agent is still being calculated, wait.
            while (character.navMeshAgent.pathPending)
            {
                yield return null;
            }

            while (character.navMeshAgent.remainingDistance > character.navMeshAgent.stoppingDistance)
            {
                yield return null;
            }

            character.characterNetworkManager.isMoving.Value = false;
        }
    }
}
