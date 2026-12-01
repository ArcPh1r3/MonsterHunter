using MonsterHunter.Modules;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MonsterHunter.Content.MonsterParts
{
    [RegisterPart(nameof(BeetleCarapace), 1, "BeetleQueen2Body")]
    internal class BeetleCarapace : BaseMonsterPart
    {
        public override string xmlKey => "rob_monHun_beetleCarapace";
        public override Color32 partColor => new Color32(242, 4, 67, 255);
        public override string partName => "ROB_BEETLECARAPACE_NAME"; // Beetle Carapace
        public override string partDesc => "ROB_BEETLECARAPACE_DESC"; // Beetle Queen material.
        public override Sprite partIcon => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texQueenIcon");
    }
}
