using UnityEngine.Networking;
using R2API.Networking;
using R2API.Networking.Interfaces;
using UnityEngine;
using RoR2;

namespace MonsterHunter.Content.Components
{
    internal class SyncGritProc : INetMessage
    {
        private NetworkInstanceId netId;

        public SyncGritProc()
        {
        }

        public SyncGritProc(NetworkInstanceId netId)
        {
            this.netId = netId;
        }

        public void Deserialize(NetworkReader reader)
        {
            this.netId = reader.ReadNetworkId();
        }

        public void OnReceived()
        {
            GameObject bodyObject = Util.FindNetworkObject(this.netId);
            if (!bodyObject) return;

            GritHandler g = bodyObject.GetComponent<GritHandler>();
            if (g) g.TryProc();
        }

        public void Serialize(NetworkWriter writer)
        {
            writer.Write(this.netId);
        }
    }
}