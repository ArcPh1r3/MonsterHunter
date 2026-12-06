using RoR2.Skills;
using UnityEngine;

namespace MonsterHunter.Content.Weapons.Swaxe
{
    public class IronSwaxe : BaseWeapon<IronSwaxe>
    {
        public override string nameToken => "IRON_SWAXE";
        public override string name => "Swaxe";
        public override string desc => "";
        public override string iconName => "texGreatswordIcon";
        public override GameObject modelPrefab => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<GameObject>("Swaxe_Temp");
        public override SkillDef skillDef => null;
        public override float power => 1f;
        public override float attackSpeed => 1f;
        public override float chargeSpeed => 1f;
        public override AnimatorOverrideController animatorOverride => null;
        public override string[] enchantments => new string[0];
    }
}