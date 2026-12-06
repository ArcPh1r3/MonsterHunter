using MonsterHunter.Content.Greatswords;
using RoR2;
using RoR2.Skills;
using System;
using UnityEngine;

namespace MonsterHunter.Content.Components
{
    public class MonsterHunterPassive : MonoBehaviour
    {
        public GenericSkill weaponSkillSlot;

        public bool TryGetWeaponFromSkillSlot(out WeaponDef weapon)
        {
            if (weaponSkillSlot)
            {
                weapon = (weaponSkillSlot.skillDef as WeaponSkillDef)?.weaponDef;
                return weapon != null;
            }
            weapon = null;
            return false;
        }
    }
}