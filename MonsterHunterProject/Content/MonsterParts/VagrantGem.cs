using MonsterHunter.Modules;
using UnityEngine;

namespace MonsterHunter.Content.MonsterParts
{
    [RegisterPart(nameof(VagrantGem), 1, "VagrantBody")]
    internal class VagrantGem : BaseMonsterPart
    {
        public override string xmlKey => "rob_monHun_vagrantGem";
        public override Color32 partColor => new Color32(242, 4, 67, 255);
        public override string partName => "ROB_VAGRANTGEM_NAME"; // Titanic Chunk
        public override string partDesc => "ROB_VAGRANTGEM_DESC"; // Stone Titan material.
        public override Sprite partIcon => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texTitanIcon");
    }
}