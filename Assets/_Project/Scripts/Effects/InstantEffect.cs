using UnityEngine;

namespace DiabloLike.Gameplay
{
    // An effect that is applied once, such as taking damage.
    public class InstantEffect : ScriptableObject
    {
        [Header("Effect ID")]
        public int effectID;

        public virtual void ProcessEffect(CharacterManager character)
        {
        }
    }
}
