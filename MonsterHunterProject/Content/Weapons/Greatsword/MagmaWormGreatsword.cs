using MonsterHunter.Content.Enchantments;
using RoR2.Skills;
using UnityEngine;

namespace MonsterHunter.Content.Weapons.Greatsword
{
    public class MagmaWormGreatsword : BaseWeapon<MagmaWormGreatsword>
    {
        public override string nameToken => "MAGMAWORM_GREATSWORD";
        public override string name => "Magma Worm Sword";
        public override string desc => "Magma Worm greatsword.";
        public override string iconName => "texGreatswordIcon";
        public override GameObject modelPrefab => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<GameObject>("mdlMagmaSword");
        public override SkillDef skillDef => Survivors.MonsterHunter.chargeSlashSkillDef;
        public override float power => 1f;
        public override float attackSpeed => 1f;
        public override float chargeSpeed => 1f;
        public override AnimatorOverrideController animatorOverride => null;
        public override string[] enchantments => new string[]
        {
            EnchantmentCatalog.Focus3,
            EnchantmentCatalog.FireAspect,
            EnchantmentCatalog.MagmaSurge,
            EnchantmentCatalog.Agile
        };
    }
}