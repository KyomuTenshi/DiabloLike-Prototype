using Unity.Netcode;
using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class CharacterNetworkManager : NetworkBehaviour
    {
        private CharacterManager character;

        [Header("Position")]
        public NetworkVariable<Vector3> networkPosition = new NetworkVariable<Vector3>(Vector3.zero, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public NetworkVariable<Quaternion> networkRotation = new NetworkVariable<Quaternion>(Quaternion.identity, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public float networkSmoothTime = 0.1f;
        public Vector3 networkPositionVelocity;

        [Header("Network Stats")]
        public NetworkVariable<int> maxLife = new NetworkVariable<int>(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public NetworkVariable<int> currentLife = new NetworkVariable<int>(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        // Optionally these stats could live in a separate CharacterStatsManager.

        [Header("Network Flags")]
        public NetworkVariable<bool> isMoving = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        protected virtual void Awake()
        {
            character = GetComponent<CharacterManager>();
        }

        public void OnIsMovingChanged(bool oldStatus, bool newStatus)
        {
            character.animator.SetBool("isMoving", isMoving.Value);
        }

        [ServerRpc]
        public void PlayTargetActionAnimationServerRpc(string animationName, float crossFadeTime)
        {
            if (IsServer)
                PlayTargetActionAnimationClientRpc(animationName, crossFadeTime);
        }

        [ClientRpc]
        private void PlayTargetActionAnimationClientRpc(string animationName, float crossFadeTime)
        {
            // The owner already played the animation locally.
            if (character.IsOwner)
                return;

            character.animator.CrossFade(animationName, crossFadeTime);
        }
    }
}
