using DiabloLike.Core;
using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class PlayerManager : CharacterManager
    {
        [HideInInspector] public PlayerLocomotionManager playerLocomotionManager;
        [HideInInspector] public PlayerNetworkManager playerNetworkManager;

        protected override void Awake()
        {
            base.Awake();

            DontDestroyOnLoad(gameObject);

            playerLocomotionManager = GetComponent<PlayerLocomotionManager>();
            playerNetworkManager = GetComponent<PlayerNetworkManager>();
        }

        protected override void Update()
        {
            base.Update();

            if (IsOwner)
                playerLocomotionManager.HandleMovement();

            SyncNetworkPositionAndRotation();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            // When this object spawns, if it is our player (not another player in our world), give it to the Input Manager.
            if (IsOwner)
            {
                InputManager.instance.player = this;
            }
        }
    }
}
