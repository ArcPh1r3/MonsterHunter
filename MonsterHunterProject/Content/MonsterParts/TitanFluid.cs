using MonsterHunter.Modules;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MonsterHunter.Content.MonsterParts
{
    [RegisterPart(nameof(TitanFluid), 1, "TitanBody")]
    internal class TitanFluid : BaseMonsterPart
    {
        public override string xmlKey => "rob_monHun_titanFluid";
        public override Color32 partColor => new Color32(242, 4, 67, 255);
        public override string partName => "Distilled Blast Fluid";
        public override string partDesc => "Very rare Stone Titan material.";
        public override Sprite partIcon => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texColossusIcon");
    }
}
