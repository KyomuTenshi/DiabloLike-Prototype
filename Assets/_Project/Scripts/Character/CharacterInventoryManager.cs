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

        public virtual void Start()
        {
            // Once saving and loading exist, these calls move to "load character".
            EquipWeapon(mainWeapon, true);
            EquipWeapon(offWeapon, false);
        }

        public void EquipWeapon(WeaponItem weapon, bool useMainHand)
        {
            if (weapon == null || weapon.weaponModel == null)
                return;

            Transform instantiationLocation = useMainHand
                ? mainWeaponInstantiationLocation
                : offWeaponInstantiationLocation;

            GameObject weaponModel = Instantiate(weapon.weaponModel, instantiationLocation);
            weaponModel.transform.localPosition = Vector3.zero;
            weaponModel.transform.localRotation = Quaternion.identity;
        }
    }
}
