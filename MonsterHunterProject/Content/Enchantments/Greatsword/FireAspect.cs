using MonsterHunter.Content.Components;
using RoR2;
using UnityEngine;

namespace MonsterHunter.Content.Enchantments.Greatsword
{
    public class FireAspect : BaseEnchantment<FireAspect>
    {
        public override string nameToken => EnchantmentCatalog.FireAspect;
        public override string name => "Fire Aspect";
        public override string desc => "Ignite on hit.";
        public override string iconName => "texGreatswordIcon";

        public override void OnApplied(MonsterHunterController hunter)
        {
            hunter.gameObject.AddComponent<FireAspectController>();
        }
        public override void OnUnApplied(MonsterHunterController hunter)
        {
            Object.Destroy(hunter.gameObject.GetComponent<FireAspectController>());
        }
    }

    public class FireAspectController : MonoBehaviour, IOnDamageDealtServerReceiver
    {
        public void OnDamageDealtServer(DamageReport damageReport)
        {
            InflictDotInfo info = new InflictDotInfo
            {
                damageMultiplier = 0.2f,
                duration = 3,
                victimObject = damageReport.victim.gameObject,
                dotIndex = DotController.DotIndex.Burn,
                attackerObject = damageReport.attacker
            };
            DotController.InflictDot(ref info);
        }
    }
}