using RoR2;
using System;
using UnityEngine;
using UnityEngine.Networking;

namespace MonsterHunter.Content.Components
{
    public class SwaxeCounterHurtBox : MonoBehaviour, IOnIncomingDamageServerReceiver
    {
        SwaxeCounterReporter ownerCounterComponent;

        public void Init(GameObject body)
        {
            ownerCounterComponent = body.GetComponent<SwaxeCounterReporter>();
        }

        public void OnIncomingDamageServer(DamageInfo damageInfo)
        {
            ownerCounterComponent.ReportDamageServer(damageInfo.damage);
            damageInfo.rejected = true;
            if (damageInfo.attacker.TryGetComponent<SetStateOnHurt>(out var onHurt))
            {
                onHurt.SetStun(1);
            }
        }
    }
}