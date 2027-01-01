using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiabloLike.Core
{
    public class WorldSaveGameManager : MonoBehaviour
    {
        public static WorldSaveGameManager Instance { get; private set; }

        [Header("World Index")]
        [SerializeField] private int menuSceneIndex = 0;
        [SerializeField] private int worldSceneIndex = 1;

        public int MenuSceneIndex => menuSceneIndex;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void StartNewGame() => SceneManager.LoadScene(worldSceneIndex);
    }
}
