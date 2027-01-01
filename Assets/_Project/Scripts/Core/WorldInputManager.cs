using DiabloLike.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DiabloLike.Core
{
    public class WorldInputManager : MonoBehaviour
    {
        public static WorldInputManager instance;
        private PlayerControls playerControls;
        public PlayerManager player;

        [Header("Inputs")]
        [SerializeField] private bool leftClick = false;
        [SerializeField] private bool holdLeftClick = false;
        public bool shift = false;

        [Header("WASD Input")]
        [SerializeField] private bool enableWASDMovement = true;
        [SerializeField] private Vector2 movementInput;
        private bool isMovingWithWASD;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            SceneManager.activeSceneChanged += OnSceneChanged;
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            // Domain reload is disabled in this project, so static events must be cleared by hand.
            SceneManager.activeSceneChanged -= OnSceneChanged;
        }

        private void OnSceneChanged(Scene currentScene, Scene nextScene)
        {
            Scene activeScene = SceneManager.GetActiveScene();

            // Disable the World Input Manager in the menu scene, enable it in every other scene.
            gameObject.SetActive(activeScene.buildIndex != WorldSaveGameManager.Instance.MenuSceneIndex);
        }

        private void OnEnable()
        {
            if (playerControls == null)
            {
                playerControls = new PlayerControls();

                // MOUSE INPUTS
                playerControls.Player.LeftClick.performed += i => leftClick = true;

                playerControls.Player.HoldLeftClick.performed += i => holdLeftClick = true;
                playerControls.Player.HoldLeftClick.canceled += i => HandleCancelHoldLeftClick();

                playerControls.Player.Shift.performed += i => shift = true;
                playerControls.Player.Shift.canceled += i => shift = false;

                // WASD
                playerControls.Player.WASD.performed += i => movementInput = i.ReadValue<Vector2>();
            }

            playerControls.Enable();
        }

        private void OnDisable()
        {
            playerControls?.Disable();
        }

        private void Update()
        {
            HandleInputActions();
        }

        // Called each frame, handles all input related actions.
        private void HandleInputActions()
        {
            HandleLeftClickAction();
            HandleWASDMovement();
            // HandleRightClickAction
            // HandleFKeyAction
        }

        private void HandleLeftClickAction()
        {
            if (!leftClick && !holdLeftClick)
                return;

            leftClick = false;

            if (player == null)
                return;

            // The skill decides what the click means: attack a target, or move to the clicked position.
            player.playerCombatManager.primarySkill.AttemptToPerformSkill(player);
        }

        private void HandleWASDMovement()
        {
            if (!enableWASDMovement || player == null)
                return;

            // An action, such as an attack, cannot be interrupted by moving.
            if (player.isPerformingAction)
                return;

            // When the WASD keys are released, stop once. Doing it every frame would cancel every left click.
            if (movementInput.magnitude < 0.001f)
            {
                if (isMovingWithWASD)
                {
                    isMovingWithWASD = false;
                    player.playerLocomotionManager.MovePlayerToPosition(player.transform.position);
                }

                return;
            }

            isMovingWithWASD = true;

            // Moving by keyboard takes over from an attack approach.
            player.playerCombatManager.StopMoveAndAttackCoroutine();

            // Get the camera's facing direction, but take into account the isometric view.
            Vector3 camerasForwardDirection = Camera.main.transform.forward;
            camerasForwardDirection.y = 0;
            camerasForwardDirection.Normalize();

            Vector3 camerasRightDirection = Camera.main.transform.right;
            camerasRightDirection.y = 0;
            camerasRightDirection.Normalize();

            // Create a direction to move based on the camera's direction and your WASD key input.
            Vector3 moveDirection = (camerasForwardDirection * movementInput.y) + (camerasRightDirection * movementInput.x);

            player.playerLocomotionManager.MovePlayerToPosition(player.transform.position + moveDirection);
        }

        private void HandleCancelHoldLeftClick()
        {
            // If we were holding the click, cancel our movement (a single click still finishes its path).
            if (!holdLeftClick)
                return;

            holdLeftClick = false;

            if (player != null)
                player.playerLocomotionManager.MovePlayerToPosition(player.transform.position);
        }

        // A sphere to visualize where we clicked.
        private void OnDrawGizmos()
        {
            if (player == null || player.playerLocomotionManager.movementPosition == Vector3.zero)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(player.playerLocomotionManager.movementPosition, 0.2f);
        }
    }
}
