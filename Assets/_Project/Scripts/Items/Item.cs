using UnityEngine;

namespace DiabloLike.Gameplay
{
    // Base class of everything that can be picked up and carried.
    public class Item : ScriptableObject
    {
        [Header("Item Information")]
        public string itemName;
        public int itemID; // Used by the save system to save and load items.
        public Sprite itemIcon;

        [Header("Treasure Class")]
        public int treasureClass;

        // TODO: item rarity, base shop value, stackable items (javelins, throwing axes, etc).
    }
}
