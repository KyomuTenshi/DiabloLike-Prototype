using DiabloLike.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DiabloLike.Core
{
    public class InputManager : MonoBehaviour
    {
        public static InputManager instance;
        private PlayerControls playerControls;
        public PlayerManager player;

        [Header("Inputs")]
        [SerializeField] private bool leftClick = false;
        [SerializeField] private bool holdLeftClick = false;

        [Header("Movement Position")]
        [SerializeField] private Vector3 movementPosition;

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

            // Disable the Input Manager in the menu scene, enable it in every other scene.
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

            // If there is a monster, attack it.
            // If there is an interactable, interact with it.
            // If there is nothing, attempt to move to the position.
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
                movementPosition = hit.point;

            player.playerLocomotionManager.MovePlayerToPosition(movementPosition);
        }

        private void HandleWASDMovement()
        {
            if (!enableWASDMovement || player == null)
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
            if (movementPosition == Vector3.zero)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(movementPosition, 0.2f);
        }
    }
}
