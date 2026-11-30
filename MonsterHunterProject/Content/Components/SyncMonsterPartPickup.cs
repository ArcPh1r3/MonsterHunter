using UnityEngine.Networking;
using R2API.Networking;
using R2API.Networking.Interfaces;
using UnityEngine;
using RoR2;

namespace MonsterHunter.Content.Components
{
    internal class SyncMonsterPartPickup : INetMessage
    {
        private NetworkInstanceId netId;
        private int index;

        public SyncMonsterPartPickup()
        {
        }

        public SyncMonsterPartPickup(NetworkInstanceId netId, int index)
        {
            this.netId = netId;
            this.index = index;
        }

        public void Deserialize(NetworkReader reader)
        {
            this.netId = reader.ReadNetworkId();
            this.index = reader.ReadInt32();
        }

        public void OnReceived()
        {
            GameObject bodyObject = Util.FindNetworkObject(this.netId);
            if (!bodyObject) return;

            MonsterHunterController mh = bodyObject.GetComponent<MonsterHunterController>();
            if (mh)
            {
                mh.ClientGetMonsterPart(this.index);
            }
        }

        public void Serialize(NetworkWriter writer)
        {
            writer.Write(this.netId);
            writer.Write(this.index);
        }
    }
}