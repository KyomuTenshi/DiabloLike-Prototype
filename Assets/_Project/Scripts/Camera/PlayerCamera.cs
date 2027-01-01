using DiabloLike.Core;
using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class PlayerCamera : MonoBehaviour
    {
        private PlayerManager player;   // This is what the camera will follow.

        [Header("Speeds")]
        [SerializeField] private float followSmoothSpeed = 1;
        private Vector3 cameraFollowVelocity = Vector3.zero;

        private void Awake()
        {
            if (WorldInputManager.instance != null)
                player = WorldInputManager.instance.player;
        }

        // Why LateUpdate? The player moves in Update. This lets the camera read the final position
        // each frame, preventing stutter caused by the update order.
        private void LateUpdate()
        {
            HandleCameraActions();
        }

        private void HandleCameraActions()
        {
            HandleCameraMovement();
            // HandleCameraRotations
        }

        private void HandleCameraMovement()
        {
            if (player == null)
                return;

            Vector3 targetPosition = Vector3.SmoothDamp(transform.position, player.transform.position, ref cameraFollowVelocity, followSmoothSpeed);
            transform.position = targetPosition;
        }
    }
}
