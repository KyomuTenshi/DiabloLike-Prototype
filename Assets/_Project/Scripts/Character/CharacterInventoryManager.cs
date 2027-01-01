using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class CharacterInventoryManager : MonoBehaviour
    {
        [Header("Weapons")]
        public WeaponItem mainWeapon;
        public Transform mainWeaponInstantiationLocation;
        public WeaponItem offWeapon;
        public Transform offWeaponInstantiationLocation;
    }
}
