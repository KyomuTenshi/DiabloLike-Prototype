using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class CharacterCombatManager : MonoBehaviour
    {
        [Header("Skills")]
        public Skill primarySkill;
        public Skill secondarySkill;

        [Header("Target")]
        public CharacterManager currentTarget;
    }
}
