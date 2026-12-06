using MonsterHunter.Content.Enchantments;
using R2API.Networking;
using R2API.Networking.Interfaces;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace MonsterHunter.Content.Components
{
    public class GritHandler : MonoBehaviour
    {
        public float grit { get; private set; }

        public float overlayDuration = 3.5f;

        private CharacterBody characterBody;
        private HealthComponent healthComponent;
        private MonsterHunterController monsterHunter;

        private float decayDelay = 3f;
        private float decayStopwatch = 0f;
        private float decayRate = 0.25f;
        private float cachedHealth;
        private float cooldown;
        public float regenAmount;
        public float regenTimer;
        private float regenTickStopwatch;
        private bool onCooldown = false;
        private bool isMax = false;

        private void Awake()
        {
            this.characterBody = this.GetComponent<CharacterBody>();
            this.healthComponent = this.GetComponent<HealthComponent>();
            this.monsterHunter = this.GetComponent<MonsterHunterController>();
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

            if (Util.HasEffectiveAuthority(this.gameObject) && this.monsterHunter && this.monsterHunter.HasEnchantment(EnchantmentCatalog.Fortify))
            {
                if (this.healthComponent && this.healthComponent.alive && this.healthComponent.healthFraction <= 0.3f)
                {
                    this.TryProc();
                }
            }

            if (this.healthComponent)
            {
                if (!this.healthComponent.alive) this.grit = 0f;
                else
                {
                    if (this.cachedHealth > this.healthComponent.combinedHealthFraction && this.cooldown <= 0f)
                    {
                        float mult = 1f; // hmm
                        this.grit += mult * (this.cachedHealth - this.healthComponent.combinedHealthFraction);
                        this.decayStopwatch = this.decayDelay;
                    }
                    this.cachedHealth = this.healthComponent.combinedHealthFraction;

                    if (this.grit >= 0.5f)
                    {
                        if (!this.isMax) this.MaxGritEffect();

                        this.grit = 0.5f;
                        this.isMax = true;
                    }
                    else this.isMax = false;
                    if (this.healthComponent.healthFraction >= 1f) this.grit = 0f;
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
            if (NetworkServer.active) this.healthComponent.Heal(healAmount * this.healthComponent.fullCombinedHealth, default(ProcChainMask), false);
        }

        private void TryDecay()
        {
            this.grit = Mathf.Clamp01(this.grit - this.decayRate * Time.fixedDeltaTime);
        }

        public void TryProcAuthority()
        {
            NetworkIdentity identity = this.GetComponent<NetworkIdentity>();
            if (!identity) return;
            new SyncGritProc(identity.netId).Send(NetworkDestination.Clients);
        }

        public void TryProc()
        {
            if (this.cooldown > 0f) return;
            if (this.grit <= 0.05f) return;
            
            if (this.monsterHunter.HasEnchantment(EnchantmentCatalog.Ravenous))
            {
                Util.PlaySound("sfx_heartsteel", this.gameObject);
                Util.PlaySound("sfx_mh_passive_heal", this.gameObject);
                this.cooldown = 8f;
                this.regenTimer = 0f;
                this.regenAmount = 0f;

                if (NetworkServer.active) this.healthComponent.Heal(this.grit * this.healthComponent.fullCombinedHealth, default(ProcChainMask), false);

                this.AddGritOverlay(this.grit);
                this.grit = 0f;

                //Chat.AddMessage("Grit procced, healing for " + this.healthComponent.fullCombinedHealth * this.regenAmount + " over 10 seconds");

                return;
            }

            Util.PlaySound("sfx_heartsteel", this.gameObject);
            Util.PlaySound("sfx_mh_passive_heal", this.gameObject);
            this.cooldown = 8f;
            this.regenTimer = 3f;
            this.regenAmount = this.grit;
            this.AddGritOverlay(this.grit);
            this.grit = 0f;

            //Chat.AddMessage("Grit procced, healing for " + this.healthComponent.fullCombinedHealth * this.regenAmount + " over 10 seconds");

        }

        private void AddGritOverlay(float cachedGrit)
        {
            if (this.characterBody.modelLocator && this.characterBody.modelLocator.modelTransform)
            {
                float intensity = Util.Remap(cachedGrit, 0f, 0.5f, 0.25f, 3f);
                TemporaryOverlayInstance temporaryOverlay = TemporaryOverlayManager.AddOverlay(this.characterBody.modelLocator.modelTransform.gameObject);
                temporaryOverlay.duration = 1f;
                temporaryOverlay.destroyComponentOnEnd = true;
                temporaryOverlay.originalMaterial = Modules.MonsterHunterAssets.gritOverlay1;
                temporaryOverlay.inspectorCharacterModel = this.characterBody.modelLocator.modelTransform.GetComponent<CharacterModel>();
                temporaryOverlay.alphaCurve = AnimationCurve.EaseInOut(0f, intensity, 1f, 0f);
                temporaryOverlay.animateShaderAlpha = true;

                intensity = Util.Remap(cachedGrit, 0f, 0.5f, 0.25f, 1f);
                TemporaryOverlayInstance temporaryOverlay2 = TemporaryOverlayManager.AddOverlay(this.characterBody.modelLocator.modelTransform.gameObject);
                temporaryOverlay2.duration = this.overlayDuration;
                temporaryOverlay2.destroyComponentOnEnd = true;
                temporaryOverlay2.originalMaterial = Modules.MonsterHunterAssets.gritOverlay2;
                temporaryOverlay2.inspectorCharacterModel = this.characterBody.modelLocator.modelTransform.GetComponent<CharacterModel>();
                temporaryOverlay2.alphaCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
                temporaryOverlay2.animateShaderAlpha = true;
            }
        }

        private void MaxGritEffect()
        {
            Util.PlaySound("sfx_mh_charge", this.gameObject);
            if (this.characterBody.modelLocator && this.characterBody.modelLocator.modelTransform)
            {
                float intensity = 2f;
                TemporaryOverlayInstance temporaryOverlay = TemporaryOverlayManager.AddOverlay(this.characterBody.modelLocator.modelTransform.gameObject);
                temporaryOverlay.duration = 0.5f;
                temporaryOverlay.destroyComponentOnEnd = true;
                temporaryOverlay.originalMaterial = Modules.MonsterHunterAssets.gritOverlay1;
                temporaryOverlay.inspectorCharacterModel = this.characterBody.modelLocator.modelTransform.GetComponent<CharacterModel>();
                temporaryOverlay.alphaCurve = AnimationCurve.EaseInOut(0f, intensity, 1f, 0f);
                temporaryOverlay.animateShaderAlpha = true;

                temporaryOverlay = TemporaryOverlayManager.AddOverlay(this.characterBody.modelLocator.modelTransform.gameObject);
                temporaryOverlay.duration = 0.25f;
                temporaryOverlay.destroyComponentOnEnd = true;
                temporaryOverlay.originalMaterial = Addressables.LoadAssetAsync<Material>("RoR2/DLC2/Chef/matYesChefOverlay.mat").WaitForCompletion();
                temporaryOverlay.inspectorCharacterModel = this.characterBody.modelLocator.modelTransform.GetComponent<CharacterModel>();
                temporaryOverlay.alphaCurve = AnimationCurve.EaseInOut(0f, 5f, 1f, 0f);
                temporaryOverlay.animateShaderAlpha = true;
            }
        }
    }
}