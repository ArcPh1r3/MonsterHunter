using MonsterHunter.Modules;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MonsterHunter.Content.MonsterParts
{
    [RegisterPart(nameof(TitanChunk), 1, "TitanBody")]
    internal class TitanChunk : BaseMonsterPart
    {
        public override string xmlKey => "rob_monHun_titanChunk";
        public override Color32 partColor => new Color32(242, 4, 67, 255);
        public override string partName => "Titanic Chunk";
        public override string partDesc => "Stone Titan material.";
        public override Sprite partIcon => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texTitanIcon");
    }
}
