using System;
using UnityEngine.Networking;

namespace MonsterHunter.Content.Components
{
    public class SwaxeCounterReporter : NetworkBehaviour
    {
        [SyncVar]
        private float storedDamage;

        public void ReportDamageServer(float damage)
        {
            storedDamage += damage;
        }

        public float ConsumeDamageAuthority()
        {
            var dam = storedDamage;
            if (NetworkServer.active)
            {
                ConsumeDamageInternal();
            }
            else
            {
                CmdConsumeDamage();
            }
            return dam;
        }

        [Command]
        private void CmdConsumeDamage()
        {
            ConsumeDamageInternal();
        }

        private void ConsumeDamageInternal()
        {
            storedDamage = 0;
        }
    }
}