using UnityEngine;
using RoR2;
using RoR2.UI;

namespace MonsterHunter.Content.Components.UI
{
    public class TackleGauge : MonoBehaviour
    {
        private Animator animator;
        private CrosshairController crosshair;
        private MonsterHunterController monsterHunter;

        private void Start()
        {
            this.animator = this.GetComponent<Animator>();
            this.crosshair = this.GetComponentInParent<CrosshairController>();
        }

        private void FixedUpdate()
        {
            if (this.animator && this.crosshair)
            {
                if (this.monsterHunter)
                {
                    this.animator.SetFloat("charge", Mathf.Clamp(this.monsterHunter.storedChargeValue, 0.01f, 0.99f));
                }
                else if (this.crosshair.hudElement && this.crosshair.hudElement.targetBodyObject)
                {
                    this.monsterHunter = this.crosshair.hudElement.targetBodyObject.GetComponent<MonsterHunterController>();
                }
            }
        }
    }
}