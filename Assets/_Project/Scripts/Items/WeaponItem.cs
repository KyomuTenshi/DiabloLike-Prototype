using UnityEngine;

namespace DiabloLike.Gameplay
{
    [CreateAssetMenu(menuName = "Items/Weapon")]
    public class WeaponItem : EquipmentItem
    {
        [Header("Weapon Model")]
        public GameObject weaponModel;

        [Header("Weapon Information")]
        public int baseDamage = 10;
        public int baseSpeed = 10;
        public float addedRange = 1;
        public bool isTwoHanded = false;

        // TODO: weapon class (axe, two handed sword, bow, etc).
    }
}
