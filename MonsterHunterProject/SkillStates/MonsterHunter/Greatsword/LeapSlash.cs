using EntityStates;
using RoR2;
using RoR2.Projectile;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Networking;

namespace MonsterHunter.SkillStates.MonsterHunter.Greatsword
{
    public class LeapSlash : BaseMonsterHunterSkillState
    {
        public static float damageCoefficient = 7f;
        public static float leapDuration = 0.6f;
        public static float dropVelocity = 18f;

        public bool isBoosted;
        public int charge;
        private float duration;
        private bool hasFired;
        private bool hasLanded;
        private float hitPauseTimer;
        private OverlapAttack attack;
        private bool inHitPause;
        private float stopwatch;
        private Animator animator;
        private BaseState.HitStopCachedState hitStopCachedState;
        private Vector3 storedVelocity;
        private float previousAirControl;
        private bool hasHit;
        private int hitCount = 0;

        public override void OnEnter()
        {
            base.OnEnter();
            this.duration = LeapSlash.leapDuration;// / (0.75f + (0.25f * this.attackSpeedStat));
            this.hasFired = false;
            this.hasLanded = false;
            this.animator = base.GetModelAnimator();

            this.previousAirControl = base.characterMotor.airControl;
            base.characterMotor.airControl = EntityStates.Croco.Leap.airControl;

            Vector3 direction = base.GetAimRay().direction;

            if (base.isAuthority)
            {
                base.characterBody.isSprinting = true;

                direction.y = Mathf.Max(direction.y, 1.5f * EntityStates.Croco.Leap.minimumY);
                Vector3 a = direction.normalized * (0.9f * EntityStates.Croco.Leap.aimVelocity) * this.moveSpeedStat;
                Vector3 b = Vector3.up * 1.2f * EntityStates.Croco.Leap.upwardVelocity;
                Vector3 b2 = new Vector3(direction.x, 0f, direction.z).normalized * (1.75f * EntityStates.Croco.Leap.forwardVelocity);

                base.characterMotor.Motor.ForceUnground();
                base.characterMotor.velocity = a + b + b2;

                EffectManager.SpawnEffect(LegacyResourcesAPI.Load<GameObject>("Prefabs/Effects/BoostJumpEffect"), new EffectData
                {
                    origin = base.characterBody.footPosition,
                    rotation = Util.QuaternionSafeLookRotation(base.characterMotor.velocity)
                }, true);
            }

            base.characterDirection.moveVector = direction;

            base.characterBody.bodyFlags |= CharacterBody.BodyFlags.IgnoreFallDamage;

            HitBoxGroup hitBoxGroup = null;
            Transform modelTransform = base.GetModelTransform();

            string hitboxString = "Sword";

            if (modelTransform)
            {
                hitBoxGroup = Array.Find<HitBoxGroup>(modelTransform.GetComponents<HitBoxGroup>(), (HitBoxGroup element) => element.groupName == hitboxString);
            }

            if (this.isBoosted) base.PlayAnimation("FullBody, Override", "ChargeAirBoosted", "Action.playbackRate", this.duration);
            else base.PlayAnimation("FullBody, Override", "ChargeAir", "Action.playbackRate", this.duration);
            //Util.PlaySound(Modules.Sounds.Lunge, base.gameObject);
            //Util.PlaySound(Modules.Sounds.Cloth2, base.gameObject);
            if (this.isBoosted) this.charge++;

            float dmg = LeapSlash.damageCoefficient;

            this.attack = new OverlapAttack();
            this.attack.damageType = DamageTypeCombo.GenericSecondary;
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

            this.PlaySound("sfx_mh_dash");
        }

        public override void OnExit()
        {
            this.stopwatch = 99f;
            this.FireAttack();
            base.OnExit();

            base.characterBody.bodyFlags &= ~CharacterBody.BodyFlags.IgnoreFallDamage;
            base.characterMotor.airControl = this.previousAirControl;
        }

        public void FireAttack()
        {
            if (!this.hasFired)
            {
                this.hasFired = true;
                this.PlaySound("sfx_mh_swing");
                if (this.isBoosted) base.PlayAnimation("FullBody, Override", "AirSlashBoosted", "Action.playbackRate", 0.25f);
                else base.PlayAnimation("FullBody, Override", "AirSlash", "Action.playbackRate", 0.25f);

                if (base.isAuthority)
                {
                    base.AddRecoil(-1f * 3f, -2f * 3f, -0.5f * 3f, 0.5f * 3f);
                    //EffectManager.SimpleMuzzleFlash(this.swordController.swingEffect, base.gameObject, "SwingDown", true);
                    //UnityEngine.Object.Instantiate(this.swordController.swingEffect, FindModelChild("SwingDown"));

                    //base.characterMotor.velocity *= 0.25f;
                    base.characterMotor.velocity += Vector3.up * -LeapSlash.dropVelocity;
                }
            }

            if (base.isAuthority && this.stopwatch >= this.duration + 0.15f)
            {
                Ray aimRay = base.GetAimRay();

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

                    if (!this.hasHit)
                    {
                        this.hasHit = true;
                        //if (base.skillLocator.utility.skillDef.skillNameToken == "PALADIN_UTILITY_DASH_NAME") base.skillLocator.utility.RunRecharge(1f);
                        if (this.charge > 0f) this.monsterHunter.gritHandler.TryProcAuthority();
                    }
                }
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            base.StartAimMode(0.5f, false);
            this.stopwatch += Time.fixedDeltaTime;
            this.monsterHunter.jumpLockoutStopwatch = 0.1f;
            this.characterBody.outOfCombatStopwatch = 0f;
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

            this.monsterHunter.SetZoom(0.25f + (this.charge * -2.5f), 1f);

            if (this.stopwatch >= this.duration)
            {
                this.FireAttack();

                /*if (base.isAuthority && base.inputBank.skill2.down)
                {
                    if (base.skillLocator.secondary.stock > 0)
                    {
                        EntityState nextState = new AirSlamAlt();
                        this.outer.SetNextState(nextState);
                        return;
                    }
                }*/
            }

            if (this.stopwatch >= this.duration && base.isAuthority && base.characterMotor.isGrounded)
            {
                this.GroundImpact();
                this.outer.SetNextState(new SlashEnd());
                return;
            }
        }

        private void FireShockwave()
        {
            /*Vector3 shockwavePosition = base.characterBody.footPosition;
            Vector3 forward = base.characterDirection.forward;

            ProjectileManager.instance.FireProjectile(
                Modules.Projectiles.shockwave,
                shockwavePosition,
                Util.QuaternionSafeLookRotation(forward),
                base.gameObject,
                base.characterBody.damage * StaticValues.beamDamageCoefficient,
                EntityStates.BrotherMonster.WeaponSlam.waveProjectileForce,
                base.RollCrit(),
                DamageColorIndex.Default,
                null,
                -1f,
                DamageTypeCombo.GenericSecondary);*/
        }

        private void GroundImpact()
        {
            if (!this.hasLanded)
            {
                this.hasLanded = true;

                if (this.charge >= 3)
                {
                    this.PlaySound("sfx_mh_impact_ground_strong");

                    EffectManager.SpawnEffect(Modules.MonsterHunterAssets.groundSlamImpact, new EffectData
                    {
                        origin = this.characterBody.footPosition + (this.characterDirection.forward * 3f),
                        scale = 1f
                    }, false);
                }

                this.FireShockwave();
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Pain;
        }
    }
}