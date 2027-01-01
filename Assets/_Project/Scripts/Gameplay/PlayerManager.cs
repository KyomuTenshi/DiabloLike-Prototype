using DiabloLike.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace DiabloLike.Gameplay
{
    public class PlayerManager : NetworkBehaviour
    {
        [HideInInspector] public NavMeshAgent navMeshAgent;
        [HideInInspector] public Animator animator;
        [HideInInspector] public PlayerLocomotionManager playerLocomotionManager;
        [HideInInspector] public PlayerNetworkManager playerNetworkManager;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);

            navMeshAgent = GetComponentInChildren<NavMeshAgent>();
            animator = GetComponent<Animator>();
            playerLocomotionManager = GetComponent<PlayerLocomotionManager>();
            playerNetworkManager = GetComponent<PlayerNetworkManager>();
        }

        private void Update()
        {
            if (IsOwner)
            {
                playerLocomotionManager.HandleMovement();

                playerNetworkManager.networkPosition.Value = transform.position;
                playerNetworkManager.networkRotation.Value = transform.rotation;
            }
            else
            {
                transform.position = Vector3.SmoothDamp(
                    transform.position,
                    playerNetworkManager.networkPosition.Value,
                    ref playerNetworkManager.networkPositionVelocity,
                    playerNetworkManager.networkSmoothTime);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    playerNetworkManager.networkRotation.Value,
                    Time.deltaTime / playerNetworkManager.networkSmoothTime);
            }
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            // When this object spawns, if it is our player (not another player in our world), give it to the Input Manager.
            if (IsOwner)
            {
                InputManager.instance.player = this;
            }

            playerNetworkManager.isMoving.OnValueChanged += playerNetworkManager.OnIsMovingChanged;
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();

            playerNetworkManager.isMoving.OnValueChanged -= playerNetworkManager.OnIsMovingChanged;
        }
    }
}
