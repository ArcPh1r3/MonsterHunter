using EntityStates;
using MonsterHunter.Content.Enchantments;
using RoR2;
using RoR2.Projectile;
using RoR2.Skills;
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;

namespace MonsterHunter.SkillStates.MonsterHunter.Greatsword
{
    public class Combo : BaseMonsterHunterSkillState, SteppedSkillDef.IStepSetter
    {
        public virtual float baseDuration => 1.2f;
        public virtual float attackStartTime => 0.34f;
        public virtual float attackEndTime => 0.5f;
        public virtual float earlyExitTime => 0.75f;
        public virtual float damageCoefficient => 3.4f;
        public virtual float attackRecoil => 3f;
        public virtual float hitHopVelocity => 6f;
        public virtual float hitpauseDuration => 0.25f;
        public virtual float lungeVelocityInput => 16f;
        public virtual float lungeVelocityForward => 6f;
        public virtual float lungeVelocityY => 8f;
        public virtual bool ignoreAttackSpeed => false;
        public virtual string hitBoxGroupName => "Sword";

        public int swingIndex;

        protected bool inCombo;
        protected float earlyExitDuration;
        protected float duration;
        protected bool hasFired;
        protected float hitPauseTimer;
        protected OverlapAttack attack;
        protected bool inHitPause;
        protected bool hasHopped;
        protected float stopwatch;
        protected bool cancelling;
        protected Animator animator;
        protected BaseState.HitStopCachedState hitStopCachedState;
        protected Vector3 storedVelocity;
        protected GameObject swingEffectInstance;
        protected bool storedJump;
        protected bool sprintBuffer;
        protected bool hasCalledEarlyExit;

        public override void OnEnter()
        {
            base.OnEnter();
            if (!this.HasEnchantment(EnchantmentCatalog.Agile)) this.characterBody.isSprinting = false;
            this.duration = ignoreAttackSpeed ? this.baseDuration : this.baseDuration / this.attackSpeedStat;
            this.earlyExitDuration = this.duration * this.earlyExitTime;
            this.hasFired = false;
            this.cancelling = false;
            this.animator = base.GetModelAnimator();
            base.StartAimMode(0.5f + this.duration, false);
            base.characterBody.outOfCombatStopwatch = 0f;

            this.characterBody.OnJump += this.CharacterBody_OnJump;

            HitBoxGroup hitBoxGroup = null;
            Transform modelTransform = base.GetModelTransform();

            if (modelTransform)
            {
                hitBoxGroup = Array.Find<HitBoxGroup>(modelTransform.GetComponents<HitBoxGroup>(), (HitBoxGroup element) => element.groupName == hitBoxGroupName);
            }

            //if (this.swingIndex > 1) {
            //    ((SteppedSkillDef.InstanceData)activatorSkillSlot.skillInstanceData).step = 0;
            //    this.swingIndex = 0;
            //   this.inCombo = true;
            //}

            //Util.PlaySound(Modules.Sounds.Cloth1, base.gameObject);
            this.PlayEnterAnimation();

            float dmg = this.damageCoefficient;

            this.attack = new OverlapAttack();
            this.attack.damageType = DamageTypeCombo.GenericPrimary;
            this.attack.attacker = base.gameObject;
            this.attack.inflictor = base.gameObject;
            this.attack.teamIndex = base.GetTeam();
            this.attack.damage = dmg * this.damageStat;
            this.attack.procCoefficient = 1;
            this.attack.hitEffectPrefab = Modules.MonsterHunterAssets.slashImpactEffect;// this.swordController.hitEffect;
            this.attack.forceVector = Vector3.zero;
            this.attack.pushAwayForce = 750f;
            this.attack.hitBoxGroup = hitBoxGroup;
            this.attack.isCrit = base.RollCrit();
            this.attack.impactSound = Modules.MonsterHunterAssets.swordImpactSoundEvent.index;

            if (this.HasEnchantment(EnchantmentCatalog.FireAspect)) attack.damageType |= DamageType.IgniteOnHit;

            if (this.attack.isCrit) this.attack.hitEffectPrefab = Modules.MonsterHunterAssets.critImpactEffect;

            this.PlaySound("sfx_mh_swordfoley");
        }

        protected virtual void PlayEnterAnimation()
        {
            //Slash1 is first swing, Slash2 is second swing
            string animString = "Combo" + (1 + swingIndex);//"Slash" + (1 + swingIndex).ToString();
            //SlashCombo1 is Slash1 but coming off Slash2
            base.PlayCrossfade("FullBody, Override", animString, "Action.playbackRate", this.duration, 0.1f * duration);
        }

        private void CharacterBody_OnJump()
        {
            if (this.inHitPause)
            {
                this.storedVelocity = this.characterMotor.velocity;
                this.storedJump = true;
            }
        }

        public override void OnExit()
        {
            base.OnExit();

            //if (!this.hasFired) this.FireAttack();

            if (this.inHitPause)
            {
                base.ConsumeHitStopCachedState(this.hitStopCachedState, base.characterMotor, this.animator);
                this.inHitPause = false;
            }

            //base.PlayAnimation("FullBody, Override", "BufferEmpty");
            //base.PlayAnimation("Gesture, Override", "BufferEmpty");
        }

        protected virtual void OnHitAuthority()
        {
            if (!this.hasHopped)
            {
                if (base.characterMotor && !base.characterMotor.isGrounded)
                {
                    //base.SmallHop(base.characterMotor, Combo.hitHopVelocity);
                }

                //if (base.skillLocator.utility.skillDef.skillNameToken == "PALADIN_UTILITY_DASH_NAME") base.skillLocator.utility.RunRecharge(1f);

                this.hasHopped = true;
            }

            if (!this.inHitPause)
            {
                if (base.characterMotor.velocity != Vector3.zero) this.storedVelocity = base.characterMotor.velocity;
                this.hitStopCachedState = base.CreateHitStopCachedState(base.characterMotor, this.animator, "Action.playbackRate");
                this.hitPauseTimer = hitpauseDuration / this.attackSpeedStat;
                this.inHitPause = true;

                if (this.swingEffectInstance)
                {
                    ScaleParticleSystemDuration fuck = this.swingEffectInstance.GetComponent<ScaleParticleSystemDuration>();
                    if (fuck) fuck.newDuration = 20f;
                }
            }
        }

        public virtual void FireAttackUpdate()
        {
            // wah
            if (base.isAuthority)
            {
                Vector3 direction = this.GetAimRay().direction;
                direction.y = Mathf.Max(direction.y, direction.y * 0.5f);
                this.FindModelChild("MeleePivot").rotation = Util.QuaternionSafeLookRotation(direction);
            }

            if (!this.hasFired)
            {
                this.hasFired = true;
                this.FireAttackEnter();
            }

            if (base.isAuthority)
            {
                if (this.attack.Fire())
                {
                    this.OnHitAuthority();
                }
            }
        }

        public virtual void FireAttackEnter()
        {
            this.PlaySound("sfx_mh_swing");
            if (this.characterMotor)
            {
                this.characterMotor.Motor.ForceUnground();
                this.characterMotor.velocity = (this.inputBank.moveVector * this.lungeVelocityInput) + (this.characterDirection.forward * this.lungeVelocityForward);
                this.characterMotor.velocity.y = this.lungeVelocityY;
            }

            if (base.isAuthority)
            {
                base.AddRecoil(-1f * this.attackRecoil, -2f * this.attackRecoil, -0.5f * this.attackRecoil, 0.5f * this.attackRecoil);
            }

            GameObject fx = Modules.MonsterHunterAssets.swingEffect;
            if (this.attack.isCrit) fx = Modules.MonsterHunterAssets.critSwingEffect;
            string muzzleString = null;
            if (this.swingIndex == 0) muzzleString = "Swing1Muzzle";
            else muzzleString = "Swing2Muzzle";

            Transform muzzleTransform = this.FindModelChild(muzzleString);
            if (muzzleTransform)
            {
                this.swingEffectInstance = UnityEngine.Object.Instantiate<GameObject>(fx, muzzleTransform);
                ScaleParticleSystemDuration fuck = this.swingEffectInstance.GetComponent<ScaleParticleSystemDuration>();
                if (fuck) fuck.newDuration = fuck.initialDuration;
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.animator) this.animator.SetBool("inCombat", true);
            this.hitPauseTimer -= Time.deltaTime;
            if (this.inputBank.rawSprintInput.justPressed) this.sprintBuffer = true;

            if (!this.HasEnchantment(EnchantmentCatalog.Agile))
            {
                if (this.stopwatch <= (this.attackStartTime * this.duration)) this.characterBody.isSprinting = false;
                else
                {
                    if (this.sprintBuffer) this.characterBody.isSprinting = true;
                    this.sprintBuffer = false;
                }
            }

            if (!this.hasFired) this.characterMotor.moveDirection *= 0.2f;

            if (this.characterMotor.velocity.y < 0f && !this.hasFired) this.characterMotor.velocity.y *= 0.95f;

            if (this.hitPauseTimer <= 0f && this.inHitPause)
            {
                base.ConsumeHitStopCachedState(this.hitStopCachedState, base.characterMotor, this.animator);
                this.inHitPause = false;
                if (this.storedVelocity != Vector3.zero)
                {
                    this.characterMotor.Motor.ForceUnground();
                    base.characterMotor.velocity = this.storedVelocity;
                }
                if (this.swingEffectInstance)
                {
                    ScaleParticleSystemDuration fuck = this.swingEffectInstance.GetComponent<ScaleParticleSystemDuration>();
                    if (fuck) fuck.newDuration = fuck.initialDuration;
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

            float startTime = this.attackStartTime;
            if (this.stopwatch >= this.duration * startTime && this.stopwatch <= this.duration * this.attackEndTime)
            {
                this.FireAttackUpdate();
            }

            if (base.isAuthority)
            {
                if (base.fixedAge >= this.earlyExitDuration && !this.hasCalledEarlyExit)
                {
                    this.hasCalledEarlyExit = true;
                    this.OnEarlyExitAuthority();
                } 

                if (this.stopwatch >= this.duration)
                {
                    this.SetNextStateAuthority();
                    return;
                }
            }
        }

        protected virtual void OnEarlyExitAuthority()
        {

        }

        protected virtual void SetNextStateAuthority()
        {
            this.outer.SetNextStateToMain();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            if (this.cancelling)
                return InterruptPriority.Any;

            if (this.stopwatch >= this.earlyExitDuration)
                return InterruptPriority.Any;

            if (this.hasHopped)
                return InterruptPriority.Skill;

            return InterruptPriority.PrioritySkill;
        }

        public void SetStep(int i)
        {
            this.swingIndex = i;

            if (this.swingIndex > 1)
            {
                ((SteppedSkillDef.InstanceData)this.activatorSkillSlot.skillInstanceData).step = 0;
                this.swingIndex = 0;
                this.inCombo = true;
            }
        }

        public override void OnSerialize(NetworkWriter writer)
        {
            base.OnSerialize(writer);
            writer.Write((byte)this.swingIndex);
        }

        public override void OnDeserialize(NetworkReader reader)
        {
            base.OnDeserialize(reader);
            this.swingIndex = (int)reader.ReadByte();
        }
    }
}