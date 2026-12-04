using RoR2.Skills;
using UnityEngine;

namespace MonsterHunter.Content.Weapons.Greatsword
{
    public class IronGreatsword : BaseWeapon<IronGreatsword>
    {
        public override string nameToken => "IRON_GREATSWORD";
        public override string name => "Buster Sword";
        public override string desc => "A crude iron greatsword that, despite its mass-produced quality, packs quite a punch.";
        public override string iconName => "texGreatswordIcon";
        public override GameObject modelPrefab => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<GameObject>("mdlBusterSword");
        public override SkillDef skillDef => Survivors.MonsterHunter.chargeSlashSkillDef;
        public override float power => 1f;
        public override float attackSpeed => 1f;
        public override float chargeSpeed => 1f;
        public override AnimatorOverrideController animatorOverride => null;
        public override string[] enchantments => new string[0];
    }
}