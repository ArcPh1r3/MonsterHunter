using MonsterHunter.Modules;
using UnityEngine;

namespace MonsterHunter.Content.MonsterParts
{
    [RegisterPart(nameof(AncientWispShard), 1, "MoffeinAncientWispBody")]
    internal class AncientWispShard : BaseMonsterPart
    {
        public override string xmlKey => "rob_monHun_ancientWispShard";
        public override Color32 partColor => new Color32(242, 4, 67, 255);
        public override string partName => "ROB_ANCIENTWISPSHARD_NAME"; // Titanic Chunk
        public override string partDesc => "ROB_ANCIENTWISPSHARD_DESC"; // Stone Titan material.
        public override Sprite partIcon => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texTitanIcon");
    }
}