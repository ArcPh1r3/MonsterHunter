using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace MonsterHunter.Content.Components
{
    public class GritHandler : MonoBehaviour
    {
        public float grit { get; private set; }

        private CharacterBody characterBody;
        private HealthComponent healthComponent;

        private float decayDelay = 3f;
        private float decayStopwatch = 0f;
        private float decayRate = 0.25f;
        private float cachedHealth;
        private float cooldown;
        private float regenAmount;
        private float regenTimer;
        private float regenTickStopwatch;
        private bool onCooldown = false;

        private void Awake()
        {
            this.characterBody = this.GetComponent<CharacterBody>();
            this.healthComponent = this.GetComponent<HealthComponent>();
        }

        private void FixedUpdate()
        {
            this.decayStopwatch -= Time.fixedDeltaTime;
            this.cooldown -= Time.fixedDeltaTime;
            this.regenTimer -= Time.fixedDeltaTime;
            this.regenTickStopwatch -= Time.fixedDeltaTime;

            if (this.onCooldown && this.cooldown <= 0f)
            {
                Util.PlaySound("sfx_mh_passive_ready", this.gameObject);
                // add temporaryoverlay
                if (this.characterBody.modelLocator && this.characterBody.modelLocator.modelTransform)
                {
                    TemporaryOverlayInstance temporaryOverlay = TemporaryOverlayManager.AddOverlay(this.characterBody.modelLocator.modelTransform.gameObject);
                    temporaryOverlay.duration = 0.25f;
                    temporaryOverlay.destroyComponentOnEnd = true;
                    temporaryOverlay.originalMaterial = Addressables.LoadAssetAsync<Material>("RoR2/DLC2/Chef/matYesChefOverlay.mat").WaitForCompletion();
                    temporaryOverlay.inspectorCharacterModel = this.characterBody.modelLocator.modelTransform.GetComponent<CharacterModel>();
                    temporaryOverlay.alphaCurve = AnimationCurve.EaseInOut(0f, 5f, 1f, 0f);
                    temporaryOverlay.animateShaderAlpha = true;
                }
            }

            if (this.healthComponent)
            {
                if (!this.healthComponent.alive) this.grit = 0f;
                else
                {
                    if (this.cachedHealth > this.healthComponent.combinedHealthFraction && this.cooldown <= 0f)
                    {
                        this.grit += 0.5f * (this.cachedHealth - this.healthComponent.combinedHealthFraction);
                        this.decayStopwatch = this.decayDelay;
                    }
                    this.cachedHealth = this.healthComponent.combinedHealthFraction;
                }
            }

            if (this.characterBody && !this.characterBody.outOfDanger) this.decayStopwatch = this.decayDelay;

            if (this.decayStopwatch <= 0f)
            {
                this.TryDecay();
            }

            if (this.regenTimer > 0f)
            {
                if (this.regenTickStopwatch <= 0f)
                {
                    this.regenTickStopwatch = 0.125f;
                    this.TryHeal();
                }
            }

            this.onCooldown = this.cooldown > 0f;
        }

        private void TryHeal()
        {
            float healAmount = this.regenAmount;
            healAmount /= 3f;
            healAmount /= 8f;
            this.healthComponent.Heal(healAmount * this.healthComponent.fullCombinedHealth, default(ProcChainMask), false);
        }

        private void TryDecay()
        {
            this.grit = Mathf.Clamp01(this.grit - this.decayRate * Time.fixedDeltaTime);
        }

        public void TryProc()
        {
            if (this.cooldown > 0f) return;
            if (this.grit <= 0f) return;
            
            Util.PlaySound("sfx_heartsteel", this.gameObject);
            Util.PlaySound("sfx_mh_passive_heal", this.gameObject);
            this.cooldown = 8f;
            this.regenTimer = 3f;
            this.regenAmount = this.grit;
            this.grit = 0f;

            //Chat.AddMessage("Grit procced, healing for " + this.healthComponent.fullCombinedHealth * this.regenAmount + " over 10 seconds");

            // add temporaryoverlay
            if (this.characterBody.modelLocator && this.characterBody.modelLocator.modelTransform)
            {
                TemporaryOverlayInstance temporaryOverlay = TemporaryOverlayManager.AddOverlay(this.characterBody.modelLocator.modelTransform.gameObject);
                temporaryOverlay.duration = 3f;
                temporaryOverlay.destroyComponentOnEnd = true;
                temporaryOverlay.originalMaterial = Addressables.LoadAssetAsync<Material>("RoR2/DLC2/Chef/matYesChefOverlay.mat").WaitForCompletion();
                temporaryOverlay.inspectorCharacterModel = this.characterBody.modelLocator.modelTransform.GetComponent<CharacterModel>();
                temporaryOverlay.alphaCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
                temporaryOverlay.animateShaderAlpha = true;
            }
        }
    }
}