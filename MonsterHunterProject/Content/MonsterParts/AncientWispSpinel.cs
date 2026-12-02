using MonsterHunter.Modules;
using UnityEngine;

namespace MonsterHunter.Content.MonsterParts
{
    [RegisterPart(nameof(AncientWispSpinel), 1, "MoffeinAncientWispBody")]
    internal class AncientWispSpinel : BaseMonsterPart
    {
        public override string xmlKey => "rob_monHun_ancientWispSpinel";
        public override Color32 partColor => new Color32(242, 4, 67, 255);
        public override string partName => "ROB_ANCIENTWISPSPINEL_NAME"; // Titanic Chunk
        public override string partDesc => "ROB_ANCIENTWISPSPINEL_DESC"; // Stone Titan material.
        public override Sprite partIcon => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texTitanIcon");
    }
}