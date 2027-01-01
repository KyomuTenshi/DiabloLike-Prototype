using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class PlayerManager : MonoBehaviour
    {
        private void Awake()
        {
            // The player is spawned by NetworkManager in the menu and must survive the world load.
            DontDestroyOnLoad(gameObject);
        }
    }
}
