using UnityEngine;

namespace DiabloLike.Gameplay
{
    [CreateAssetMenu(menuName = "Character Effects/Instant/Damage Effect")]
    public class DamageEffect : InstantEffect
    {
        public int damage = 1;

        public override void ProcessEffect(CharacterManager character)
        {
            // Life is owner written, so only the owner applies the damage.
            if (!character.IsOwner)
                return;

            character.characterNetworkManager.currentLife.Value -= damage;
        }
    }
}
