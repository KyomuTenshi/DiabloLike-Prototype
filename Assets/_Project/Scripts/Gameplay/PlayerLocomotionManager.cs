using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class PlayerLocomotionManager : MonoBehaviour
    {
        private PlayerManager player;

        private void Awake()
        {
            player = GetComponent<PlayerManager>();
        }

        public void MovePlayerToPosition(Vector3 newPosition)
        {
            player.navMeshAgent.SetDestination(newPosition);
        }
    }
}
