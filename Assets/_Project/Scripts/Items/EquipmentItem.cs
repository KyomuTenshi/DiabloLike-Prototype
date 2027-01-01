using UnityEngine;

namespace DiabloLike.Gameplay
{
    // An item the character can wear or wield.
    public class EquipmentItem : Item
    {
        [Header("Requirements")]
        public int characterLevelRequirement;
        public int strengthRequirement;
        public int dexterityRequirement;

        [Header("Sockets")]
        public int maxSockets;

        [Header("Durability")]
        public int durability = 100;

        // TODO: class requirement?
    }
}
