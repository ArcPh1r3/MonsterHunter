using MonsterHunter.Modules;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MonsterHunter.Content.MonsterParts
{
    [RegisterPart(nameof(ImpEye), 1, "ImpBossBody")]
    internal class ImpEye : BaseMonsterPart
    {
        public override string xmlKey => "rob_monHun_impEye";
        public override Color32 partColor => new Color32(242, 4, 67, 255);
        public override string partName => "ROB_IMPEYE_NAME"; // Imp Eye
        public override string partDesc => "ROB_IMPEYE_DESC"; // Very rare Imp Overlord material.
        public override Sprite partIcon => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texOverlordIcon");
    }
}
