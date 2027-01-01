using DiabloLike.Core;
using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class CharacterEffectsManager : MonoBehaviour
    {
        private CharacterManager character;

        [Header("TEMPORARY DEBUG")]
        [SerializeField] private bool applyEffect = false;

        protected virtual void Awake()
        {
            character = GetComponent<CharacterManager>();
        }

        private void Update()
        {
            if (!applyEffect)
                return;

            applyEffect = false;

            // Work on a copy, so the shared effect asset is never modified.
            DamageEffect damageEffect = Instantiate(WorldEffectsManager.instance.damageEffect);
            damageEffect.damage = 50;
            ProcessInstantEffect(damageEffect);
            Destroy(damageEffect);
        }

        // There are three kinds of effects:
        // 1. Instant, applied once (taking damage).
        // 2. Static, active while a piece of equipment is worn (bonus skill levels).
        // 3. Timed, applied over a period of time (poison).
        public virtual void ProcessInstantEffect(InstantEffect effect)
        {
            effect.ProcessEffect(character);
        }
    }
}
