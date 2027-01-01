using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace DiabloLike.Gameplay
{
    // Base class for every character in the game, players and A.I alike.
    public class CharacterManager : NetworkBehaviour
    {
        [HideInInspector] public CapsuleCollider characterCollider;
        [HideInInspector] public NavMeshAgent navMeshAgent;
        [HideInInspector] public Animator animator;

        [HideInInspector] public CharacterNetworkManager characterNetworkManager;
        [HideInInspector] public CharacterCombatManager characterCombatManager;
        [HideInInspector] public CharacterAnimatorManager characterAnimatorManager;
        [HideInInspector] public CharacterInventoryManager characterInventoryManager;

        [Header("Flags")]
        public bool isPerformingAction = false;

        protected virtual void Awake()
        {
            navMeshAgent = GetComponentInChildren<NavMeshAgent>();
            animator = GetComponent<Animator>();
            characterCollider = GetComponent<CapsuleCollider>();

            characterNetworkManager = GetComponent<CharacterNetworkManager>();
            characterCombatManager = GetComponent<CharacterCombatManager>();
            characterAnimatorManager = GetComponent<CharacterAnimatorManager>();
            characterInventoryManager = GetComponent<CharacterInventoryManager>();
        }

        protected virtual void Update()
        {
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            characterNetworkManager.isMoving.OnValueChanged += characterNetworkManager.OnIsMovingChanged;
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();

            characterNetworkManager.isMoving.OnValueChanged -= characterNetworkManager.OnIsMovingChanged;
        }

        protected virtual void SyncNetworkPositionAndRotation()
        {
            if (IsOwner)
            {
                characterNetworkManager.networkPosition.Value = transform.position;
                characterNetworkManager.networkRotation.Value = transform.rotation;
            }
            else
            {
                transform.position = Vector3.SmoothDamp(
                    transform.position,
                    characterNetworkManager.networkPosition.Value,
                    ref characterNetworkManager.networkPositionVelocity,
                    characterNetworkManager.networkSmoothTime);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    characterNetworkManager.networkRotation.Value,
                    Time.deltaTime / characterNetworkManager.networkSmoothTime);
            }
        }
    }
}
