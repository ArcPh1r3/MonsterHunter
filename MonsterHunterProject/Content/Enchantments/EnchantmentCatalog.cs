using MonsterHunter.Content.Enchantments;
using RoR2;
using System;
using UnityEngine;

namespace MonsterHunter.Content.Enchantments
{
    public static class EnchantmentCatalog
    {
        public static EnchantmentDef[] enchantmentDefs = new EnchantmentDef[0];

        public const string Focus1 = "FOCUS1";
        public const string Focus2 = "FOCUS2";
        public const string Focus3 = "FOCUS3";
        public const string Fortify = "FORTIFY";
        public const string Agile = "AGILE";
        public const string Ravenous = "RAVENOUS";
        public const string FireAspect = "FIREASPECT";
        public const string RockSteady = "ROCKSTEADY";
        public const string TarMastery = "TARMASTERY";
        public const string MagmaSurge = "MAGMASURGE";
        public const string StormSurge = "STORMSURGE";
        public const string Awaken = "AWAKEN";
        public const string Looting = "Looting";
        public const string DivineBlessing = "DIVINEBLESSING";

        public static void AddEnchantment(EnchantmentDef enchantmentDef)
        {
            Array.Resize(ref enchantmentDefs, enchantmentDefs.Length + 1);

            int index = enchantmentDefs.Length - 1;
            enchantmentDef.index = (ushort)index;

            enchantmentDefs[index] = enchantmentDef;
            enchantmentDef.index = (ushort)index;

            Debug.Log("Added " + enchantmentDef.nameToken + " to Enchantment catalog with index: " + enchantmentDef.index);
        }

        public static EnchantmentDef GetEnchantmentDef(int index)
        {
            return enchantmentDefs[index];
        }

        public static EnchantmentDef GetEnchantmentDef(string enchantmentNameToken)
        {
            for (int i = 0; i < enchantmentDefs.Length; i++)
            {
                if (enchantmentDefs[i] && enchantmentDefs[i].nameToken == enchantmentNameToken) return enchantmentDefs[i];
            }
            return null;
        }
    }
}