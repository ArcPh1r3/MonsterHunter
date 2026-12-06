using EntityStates;
using RoR2;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace MonsterHunter.SkillStates.MonsterHunter.Greatsword
{
    public class SlashStartup : BaseMonsterHunterSkillState
    {
        public static float damageCoefficient = 7f;

        protected override bool normalizeModel => true;

        public float baseDuration = 0.4f;
        public int charge;
        public bool isBoosted;

        private float duration;
        private float hitPauseTimer;
        private OverlapAttack attack;
        private bool inHitPause;
        private float stopwatch;
        private Animator animator;
        private BaseState.HitStopCachedState hitStopCachedState;
        private Vector3 storedVelocity;
        private int hitCount;

        public override void OnEnter()
        {
            base.OnEnter();
            this.duration = this.baseDuration;// / this.attackSpeedStat;
            this.animator = this.GetModelAnimator();
            base.PlayCrossfade("FullBody, Override", "Slash", "Action.playbackRate", this.duration, 0.1f);

            HitBoxGroup hitBoxGroup = null;
            Transform modelTransform = base.GetModelTransform();

            string hitboxString = "Sword";

            if (modelTransform)
            {
                hitBoxGroup = Array.Find<HitBoxGroup>(modelTransform.GetComponents<HitBoxGroup>(), (HitBoxGroup element) => element.groupName == hitboxString);
            }

            //Util.PlaySound(Modules.Sounds.Lunge, base.gameObject);
            //Util.PlaySound(Modules.Sounds.Cloth2, base.gameObject);
            if (this.isBoosted) this.charge++;

            float dmg = SlashStartup.damageCoefficient;

            this.attack = new OverlapAttack();
            this.attack.damageType = DamageType.Generic;
            this.attack.damageType.damageSource = DamageSource.Secondary;
            this.attack.attacker = base.gameObject;
            this.attack.inflictor = base.gameObject;
            this.attack.teamIndex = base.GetTeam();
            this.attack.damage = dmg * this.damageStat * (1 + this.charge) * this.attackSpeedStat;
            this.attack.procCoefficient = 1;
            this.attack.hitEffectPrefab = Modules.MonsterHunterAssets.slashImpactEffect;
            this.attack.forceVector = -Vector3.up * 6000f;
            this.attack.pushAwayForce = 500f;
            this.attack.hitBoxGroup = hitBoxGroup;
            this.attack.isCrit = base.RollCrit();
            this.attack.impactSound = Modules.MonsterHunterAssets.swordImpactSoundEvent.index;

            if (this.attack.isCrit) this.attack.hitEffectPrefab = Modules.MonsterHunterAssets.critImpactEffect;

            if (this.charge >= 1)
            {
                this.PlaySound("sfx_mh_charge_release");
                this.attack.hitEffectPrefab = Modules.MonsterHunterAssets.finisherImpactEffect;
                this.attack.damageType = DamageTypeCombo.GenericSecondary | DamageType.Stun1s;

                if (this.isBoosted)
                {
                    this.attack.hitEffectPrefab = Modules.MonsterHunterAssets.tcsImpactEffect;
                    this.attack.damageType = DamageTypeCombo.GenericSecondary | DamageType.Stun1s | DamageType.BonusToLowHealth;
                    this.attack.impactSound = Modules.MonsterHunterAssets.tcsImpactSoundEvent.index;
                }
            }

            // for every 1% of basemaxhealth in bonus health, add 1% to the damage
            float baseHealth = this.characterBody.baseMaxHealth + (this.characterBody.levelMaxHealth * (this.characterBody.level - 1));
            float bonusHealth = this.healthComponent.fullCombinedHealth - baseHealth;
            float bonusHealthMultiplier = 1f;
            if (baseHealth > 0f && bonusHealth > 0f)
            {
                bonusHealthMultiplier += (bonusHealth / baseHealth);
            }

            //Chat.AddMessage("health multiplier " + bonusHealthMultiplier);
            this.attack.damage *= bonusHealthMultiplier;
        }

        public override void OnExit()
        {
            if (base.isAuthority) this.attack.Fire();
            base.OnExit();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.StartAimMode(2f);
            this.monsterHunter.jumpLockoutStopwatch = 0.1f;
            this.characterMotor.moveDirection *= 0f;
            this.characterBody.outOfCombatStopwatch = 0f;
            this.characterMotor.velocity = this.characterDirection.forward * this.monsterHunter.slashMovementModifier;
            this.hitPauseTimer -= Time.fixedDeltaTime;

            if (this.hitPauseTimer <= 0f && this.inHitPause)
            {
                base.ConsumeHitStopCachedState(this.hitStopCachedState, base.characterMotor, this.animator);
                this.inHitPause = false;
                if (this.storedVelocity != Vector3.zero)
                {
                    this.characterMotor.Motor.ForceUnground();
                    base.characterMotor.velocity = this.storedVelocity;
                }
            }

            if (!this.inHitPause)
            {
                this.stopwatch += Time.deltaTime;
            }
            else
            {
                this.stopwatch += 0.05f * Time.deltaTime;
                if (base.characterMotor) base.characterMotor.velocity = Vector3.zero;
                if (this.animator) this.animator.SetFloat("Action.playbackRate", 0.05f);
            }

            this.monsterHunter.SetZoom(0.5f + (this.charge * 0.75f), 1f);

            if (this.stopwatch >= (0.95f * this.duration))
            {
                if (base.isAuthority)
                {
                    if (this.attack.Fire())
                    {
                        if (!this.inHitPause)
                        {
                            if (base.characterMotor.velocity != Vector3.zero) this.storedVelocity = base.characterMotor.velocity;
                            this.hitStopCachedState = base.CreateHitStopCachedState(base.characterMotor, this.animator, "Action.playbackRate");
                            this.hitPauseTimer = 0.04f + (this.charge * 0.07f);
                            if (this.isBoosted) this.hitPauseTimer *= 2.25f;
                            this.inHitPause = true;
                            this.hitCount++;
                            this.hitPauseTimer /= this.hitCount;
                        }

                        if (this.charge > 0f) this.monsterHunter.gritHandler.TryProcAuthority();
                    }
                }
            }

            if (base.isAuthority && this.stopwatch >= this.duration)
            {
                if (this.charge >= 3)
                {
                    this.PlaySound("sfx_mh_impact_ground_strong");

                    EffectManager.SpawnEffect(Modules.MonsterHunterAssets.groundSlamImpact, new EffectData
                    {
                        origin = this.characterBody.footPosition + (this.characterDirection.forward * 3f),
                        scale = 1f
                    }, false);
                }
                this.outer.SetNextState(new SlashEnd());
                return;
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}