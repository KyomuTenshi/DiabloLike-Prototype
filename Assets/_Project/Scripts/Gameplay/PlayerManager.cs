using DiabloLike.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace DiabloLike.Gameplay
{
    public class PlayerManager : NetworkBehaviour
    {
        [HideInInspector] public NavMeshAgent navMeshAgent;
        [HideInInspector] public PlayerLocomotionManager playerLocomotionManager;

        private void Awake()
        {
            // The player is spawned by NetworkManager in the menu and must survive the world load.
            DontDestroyOnLoad(gameObject);

            navMeshAgent = GetComponentInChildren<NavMeshAgent>();
            playerLocomotionManager = GetComponent<PlayerLocomotionManager>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            // Only our own player (not another player in our world) is driven by the Input Manager.
            if (IsOwner)
                InputManager.instance.player = this;
        }
    }
}
