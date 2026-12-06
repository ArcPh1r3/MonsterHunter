using MonsterHunter.Content.Enchantments;
using RoR2.Skills;
using UnityEngine;

namespace MonsterHunter.Content.Weapons.Swaxe
{
    public class FireSwaxe : BaseWeapon<FireSwaxe>
    {
        public override string nameToken => "FIRE_SWAXE";
        public override string name => "fire_swaxe";
        public override string desc => "";
        public override string iconName => "texGreatswordIcon";
        public override GameObject modelPrefab => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<GameObject>("Swaxe_Fire");
        public override SkillDef skillDef => null;
        public override float power => 1f;
        public override float attackSpeed => 1f;
        public override float chargeSpeed => 1f;
        public override AnimatorOverrideController animatorOverride => null;
        public override string[] enchantments => new string[]
        {
            EnchantmentCatalog.FireAspect
        };
    }
}