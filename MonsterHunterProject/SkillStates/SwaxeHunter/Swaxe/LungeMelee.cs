using EntityStates;
using RoR2;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{
    public class LungeMelee : BasicLunge
    {
        public virtual float baseDuration => 1.2f;
        public virtual float attackStartTime => 0.34f;
        public virtual float attackEndTime => 0.5f;
        public virtual float earlyExitTime => 0.75f;

        public virtual float damageCoefficient => 3.4f;
        public virtual float attackRecoil => 3f;
        public virtual float hitHopVelocity => 6f;
        public virtual float hitpauseDuration => 0.25f;
        public virtual string hitboxGroupName => "Sword";

        protected bool hitstopAvailable = true;
        protected float earlyExitDuration;
        protected float hitPauseTimer;
        protected bool inHitPause;
        protected OverlapAttack attack;
        protected float stopwatch;
        protected Animator animator;
        protected bool hasFired;
        protected List<HurtBox> hitResults = new List<HurtBox>();

        public override void OnEnter()
        {
            base.OnEnter();

            this.duration = this.baseDuration / this.attackSpeedStat;
            this.earlyExitDuration = this.duration * this.earlyExitTime;

            this.animator = base.GetModelAnimator();

            Transform modelTransform = base.GetModelTransform();
            
            HitBoxGroup hitBoxGroup = null;
            if (modelTransform)
            {
                hitBoxGroup = Array.Find<HitBoxGroup>(modelTransform.GetComponents<HitBoxGroup>(), (HitBoxGroup element) => element.groupName == hitboxGroupName);
            }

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

            if (this.attack.isCrit) this.attack.hitEffectPrefab = Modules.MonsterHunterAssets.critImpactEffect;

            Util.PlaySound("sfx_mh_swordfoley", gameObject);
        }

        protected virtual void OnHitAuthority()
        {
            if (!this.inHitPause && hitstopAvailable)
            {
                //if (base.characterMotor.velocity != Vector3.zero) this.storedVelocity = base.characterMotor.velocity;
                this.hitPauseTimer = hitpauseDuration / this.attackSpeedStat;
                this.inHitPause = true;

                //if (this.swingEffectInstance)
                //{
                //    ScaleParticleSystemDuration fuck = this.swingEffectInstance.GetComponent<ScaleParticleSystemDuration>();
                //    if (fuck) fuck.newDuration = 20f;
                //}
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
                FireAttackEnter();
            }

            if (base.isAuthority)
            {

                this.hitResults.Clear();
                if (this.attack.Fire(hitResults))
                {
                    this.OnHitAuthority();
                }
            }
        }

        public virtual void FireAttackEnter()
        {
            Util.PlaySound("sfx_mh_swing", gameObject);
        }

        public override void Move()
        {
            if (!inHitPause)
            {
                base.Move();
            }
            else
            {
                if (base.characterMotor) base.characterMotor.velocity = Vector3.zero;
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.animator) this.animator.SetBool("inCombat", true);
            this.hitPauseTimer -= Time.deltaTime;


            if (this.hitPauseTimer <= 0f && this.inHitPause)
            {
                this.inHitPause = false;
                //if (this.swingEffectInstance)
                //{
                //    ScaleParticleSystemDuration fuck = this.swingEffectInstance.GetComponent<ScaleParticleSystemDuration>();
                //    if (fuck) fuck.newDuration = fuck.initialDuration;
                //}
            }

            if (!this.inHitPause)
            {
                this.stopwatch += Time.deltaTime;
            }
            else
            {
                fixedAge -= Time.deltaTime;
                lungeStopwatch -= Time.deltaTime;
                this.stopwatch += 0.05f * Time.deltaTime;
                //if (this.animator) this.animator.SetFloat("Action.playbackRate", 0.05f);
            }

            float startTime = this.attackStartTime;
            if (this.stopwatch >= this.duration * startTime && this.stopwatch <= this.duration * this.attackEndTime)
            {
                this.FireAttackUpdate();
            }

            if (base.isAuthority)
            {
                if (this.stopwatch >= this.duration)
                {
                    SetNextStateAuthority();
                    return;
                }
            }
        }

        protected virtual void SetNextStateAuthority()
        {
            this.outer.SetNextStateToMain();
        }
    }
}
