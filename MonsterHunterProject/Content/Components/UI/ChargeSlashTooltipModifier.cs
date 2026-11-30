using UnityEngine;
using RoR2;
using RoR2.UI;

namespace MonsterHunter.Content.Components.UI
{
    public class ChargeSlashTooltipModifier : MonoBehaviour
    {
        public HUD hud { get; set; }
        private CharacterBody target;
        private TooltipProvider tooltipProvider;

        private void Awake()
        {
            this.tooltipProvider = this.GetComponent<TooltipProvider>();
        }

        private void FixedUpdate()
        {
            if (!this.tooltipProvider) this.tooltipProvider = this.GetComponent<TooltipProvider>();
            if (this.tooltipProvider && this.hud && this.hud.targetBodyObject)
            {
                if (this.target && this.target.healthComponent && !this.target.healthComponent.alive) this.target = null;
                if (!this.target) this.target = this.hud.targetBodyObject.GetComponent<CharacterBody>();
                if (this.target && this.target.healthComponent)
                {
                    if (this.tooltipProvider.titleToken == "ROB_MONSTERHUNTER_BODY_SECONDARY_NAME")
                    {
                        // for every 1% of basemaxhealth in bonus health, add 1% to the damage
                        float baseHealth = this.target.baseMaxHealth + (this.target.levelMaxHealth * (this.target.level - 1));
                        float bonusHealth = this.target.healthComponent.fullCombinedHealth - baseHealth;
                        float bonusHealthMultiplier = 1f;
                        if (baseHealth > 0f && bonusHealth > 0f) bonusHealthMultiplier += (bonusHealth / baseHealth);
                        if (bonusHealthMultiplier < 1f) bonusHealthMultiplier = 1f;

                        //Chat.AddMessage("health multiplier " + bonusHealthMultiplier);
                        this.tooltipProvider.overrideBodyText = "";
                        string p = "\n\n<style=cIsDamage>Current bonus: <style=cIsHealth>+" + Mathf.Round((bonusHealthMultiplier - 1f) * 100f).ToString() + "%</style></style>";
                        this.tooltipProvider.overrideBodyText = Language.GetStringFormatted(this.tooltipProvider.bodyToken) + p;
                    }
                }
            }
        }
    }
}