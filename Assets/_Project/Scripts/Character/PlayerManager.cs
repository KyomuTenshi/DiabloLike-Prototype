using DiabloLike.Core;
using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class PlayerManager : CharacterManager
    {
        [HideInInspector] public PlayerLocomotionManager playerLocomotionManager;
        [HideInInspector] public PlayerNetworkManager playerNetworkManager;
        [HideInInspector] public PlayerCombatManager playerCombatManager;
        [HideInInspector] public PlayerAnimatorManager playerAnimatorManager;

        protected override void Awake()
        {
            base.Awake();

            DontDestroyOnLoad(gameObject);

            playerLocomotionManager = GetComponent<PlayerLocomotionManager>();
            playerNetworkManager = GetComponent<PlayerNetworkManager>();
            playerCombatManager = GetComponent<PlayerCombatManager>();
            playerAnimatorManager = GetComponent<PlayerAnimatorManager>();
        }

        protected override void Update()
        {
            base.Update();

            if (IsOwner)
            {
                playerLocomotionManager.HandleMovement();
                playerCombatManager.CheckForTarget();
            }

            SyncNetworkPositionAndRotation();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            // When this object spawns, if it is our player (not another player in our world), give it to the Input Manager.
            if (IsOwner)
            {
                WorldInputManager.instance.player = this;
            }
        }
    }
}
