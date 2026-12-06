using MonsterHunter.Content.Enchantments;
using RoR2.Skills;
using UnityEngine;

namespace MonsterHunter.Content.Weapons.Greatsword
{
    public class TitanSword : BaseWeapon<TitanSword>
    {
        public override string nameToken => "TITAN_GREATSWORD";
        public override string name => "Titan Sword";
        public override string desc => "Stone Titan greatsword.";
        public override string iconName => "texGreatswordIcon";
        public override GameObject modelPrefab => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<GameObject>("mdlTitanSword");
        public override SkillDef skillDef => Survivors.MonsterHunter.chargeSlashSkillDef;
        public override float power => 1f;
        public override float attackSpeed => 1f;
        public override float chargeSpeed => 1f;
        public override AnimatorOverrideController animatorOverride => null;
        public override string[] enchantments => new string[]
        {
            EnchantmentCatalog.RockSteady,
            EnchantmentCatalog.Ravenous
        };
    }
}