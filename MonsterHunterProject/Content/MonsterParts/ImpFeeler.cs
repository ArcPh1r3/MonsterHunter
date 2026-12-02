using MonsterHunter.Modules;
using UnityEngine;

namespace MonsterHunter.Content.MonsterParts
{
    [RegisterPart(nameof(ImpFeeler), 1, "ImpBossBody")]
    internal class ImpFeeler : BaseMonsterPart
    {
        public override string xmlKey => "rob_monHun_impFeeler";
        public override Color32 partColor => new Color32(242, 4, 67, 255);
        public override string partName => "ROB_IMPFEELER_NAME"; // Imp Eye
        public override string partDesc => "ROB_IMPFEELER_DESC"; // Very rare Imp Overlord material.
        public override Sprite partIcon => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texOverlordIcon");
    }
}