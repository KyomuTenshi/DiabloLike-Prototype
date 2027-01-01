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

        [Header("Movement Position")]
        [SerializeField] private Vector3 movementPosition;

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
            // HandleRightClickAction
            // HandleFKeyAction
        }

        private void HandleLeftClickAction()
        {
            if (!leftClick)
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
