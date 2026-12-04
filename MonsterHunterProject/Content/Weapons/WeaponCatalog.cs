using RoR2;
using System;
using UnityEngine;

namespace MonsterHunter.Content.Greatswords
{
    public static class WeaponCatalog
    {
        public static WeaponDef[] weaponDefs = new WeaponDef[0];

        public static void AddWeapon(WeaponDef weaponDef, bool addItem = true)
        {
            Array.Resize(ref weaponDefs, weaponDefs.Length + 1);

            int index = weaponDefs.Length - 1;
            weaponDef.index = (ushort)index;

            weaponDefs[index] = weaponDef;
            weaponDef.index = (ushort)index;

            Debug.Log("Added " + weaponDef.nameToken + " to Weapon catalog with index: " + weaponDef.index);
        }

        public static WeaponDef GetWeaponDef(string weaponNameToken)
        {
            for (int i = 0; i < weaponDefs.Length; i++)
            {
                if (weaponDefs[i] && weaponDefs[i].nameToken.Contains(weaponNameToken)) return weaponDefs[i];
            }
            return null;
        }

        public static WeaponDef GetWeaponDef(int index)
        {
            return weaponDefs[index];
        }
    }
}