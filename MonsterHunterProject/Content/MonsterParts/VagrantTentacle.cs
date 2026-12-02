using MonsterHunter.Modules;
using UnityEngine;

namespace MonsterHunter.Content.MonsterParts
{
    [RegisterPart(nameof(VagrantTentacle), 1, "VagrantBody")]
    internal class VagrantTentacle : BaseMonsterPart
    {
        public override string xmlKey => "rob_monHun_vagrantTentacle";
        public override Color32 partColor => new Color32(242, 4, 67, 255);
        public override string partName => "ROB_VAGRANTTENTACLE_NAME"; // Titanic Chunk
        public override string partDesc => "ROB_VAGRANTTENTACLE_DESC"; // Stone Titan material.
        public override Sprite partIcon => Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texTitanIcon");
    }
}