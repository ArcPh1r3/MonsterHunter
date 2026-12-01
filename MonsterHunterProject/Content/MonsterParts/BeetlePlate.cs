using MonsterHunter.Modules;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MonsterHunter.Content.MonsterParts
{
    [RegisterPart(nameof(BeetlePlate), 1, "BeetleQueen2Body")]
    internal class BeetlePlate : BaseMonsterPart
    {
        public override string xmlKey => "rob_monHun_beetlePlate";
        public override Color32 partColor => new Color32(242, 4, 67, 255);
        public override string partName => "Beetle Plate";
        public override string partDesc => "Very rare Beetle Queen material.";
        public override Sprite partIcon => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texQueenIcon");
    }
}
