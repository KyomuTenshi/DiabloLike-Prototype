using DiabloLike.Gameplay;
using UnityEngine;

namespace DiabloLike.Core
{
    public class WorldEffectsManager : MonoBehaviour
    {
        public static WorldEffectsManager instance;

        [Header("Instant Effects")]
        public DamageEffect damageEffect;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
