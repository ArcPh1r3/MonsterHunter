using EntityStates;
using MonsterHunter.Content.Components;
using MonsterHunter.Content.Survivors;
using MonsterHunter.SkillStates.MonsterHunter.Greatsword;
using RoR2;
using RoR2BepInExPack.GameAssetPathsBetter;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{
    public class SwaxeSwordSpecial : LungeMelee
    {
        protected virtual float lungeDelay => SwaxeHunter.m4s_dash_delay.Value;

        public override float baseDuration => SwaxeHunter.m4s_Dash.baseDuration.Value;
        public override float attackStartTime => SwaxeHunter.m4s_Dash.startTime.Value;
        public override float attackEndTime => SwaxeHunter.m4s_Dash.endTime.Value;
        public override float earlyExitTime => SwaxeHunter.m4s_Dash.earlyExitTime.Value;
        public override string hitboxGroupName => "Lunge";

        private float delayStopwatch;
        private HurtBox hitTarget;

        public override void OnEnter()
        {
            lungeMaxVelocity = SwaxeHunter.m4s_dash_velocity.Value;

            base.OnEnter(); 

            PlayAnimation("FullBody, Override", "Combo1", "Action.playbackRate", 1);
        }

        public override void FixedUpdate()
        {
            delayStopwatch += Time.deltaTime;
            if(delayStopwatch < lungeDelay)
            {
                fixedAge = 0;
                lungeStopwatch = 0;
                stopwatch = 0;
            }
            base.FixedUpdate();

            if(!inHitPause && hitTarget)
            {
                var state = new SwaxeSwordSpecialDischargeLatched();
                state.targetHurtBox = hitTarget;
                outer.SetNextState(state);
            }
        }

        protected override void SetNextStateAuthority()
        {
            outer.SetNextState(new SwaxeSwordSpecialDischarge());
        }

        protected override void OnHitAuthority()
        {
            base.OnHitAuthority();
            hitTarget = hitResults[0];
        }

        public override void FireAttackEnter()
        {
            base.FireAttackEnter();
            PlayAnimation("FullBody, Override", "Stinger", "Action.playbackRate", duration);
        }

        public override void OnExit()
        {
            PlayAnimation("FullBody, Override", "BufferEmpty");

            base.OnExit();
        }
    }

    public class SwaxeSwordSpecialDischargeLatched : SwaxeSwordSpecialDischarge
    {
        internal HurtBox targetHurtBox;
    }

    public class SwaxeSwordSpecialDischarge : Combo
    {
        public override float damageCoefficient => SwaxeHunter.m4s_discharge_damage.Value;
        public override float baseDuration => SwaxeHunter.m4s_discharge.baseDuration.Value;
        public override float attackStartTime => SwaxeHunter.m4s_discharge.startTime.Value;
        public override float attackEndTime => SwaxeHunter.m4s_discharge.endTime.Value;
        public override float earlyExitTime => SwaxeHunter.m4s_discharge.earlyExitTime.Value;
        public override string hitBoxGroupName => "Discharge";
        public override bool ignoreAttackSpeed => true;

        public float baseRepeatInterval => SwaxeHunter.m4s_discharge_interval.Value;
        public override float lungeVelocityInput => 0;
        public override float lungeVelocityForward => 0;
        public override float lungeVelocityY => 0;

        private float repeatInterval;
        private float repeatStopwatch;

        public override void OnEnter()
        {
            base.OnEnter();
            repeatInterval = baseRepeatInterval / attackSpeedStat;
        }

        public override void FireAttackUpdate()
        {
            base.FireAttackUpdate();

            repeatStopwatch += Time.deltaTime;
            if(repeatStopwatch > repeatInterval)
            {
                repeatStopwatch = 0;
                attack.ResetIgnoredHealthComponents();

                base.PlayCrossfade("FullBody, Override", "SwaxeDischarge", "Action.playbackRate", this.duration, 0.1f * duration);

                EffectData effectData = new EffectData
                {
                    scale = 1,
                    origin = GetModelChildLocator().FindChild("Swing1Muzzle").position
                };

                EffectManager.SpawnEffect(Modules.MonsterHunterAssets.whirlwindEffect, effectData, false);
            }
        }

        protected override void SetNextStateAuthority()
        {
            outer.SetNextState(new SwaxeSwordSpecialDischargeExit());
        }

        protected override void PlayEnterAnimation()
        {
            base.PlayCrossfade("FullBody, Override", "SwaxeDischarge", "Action.playbackRate", this.duration, 0.1f * duration);
        }
    }
    
    public class SwaxeSwordSpecialDischargeExit : BaseState
    {
        public float duration => SwaxeHunter.m4s_end_time.Value;

        public float lungeVelocityZ => SwaxeHunter.m4s_end_vel_z.Value;
        public float lungeVelocityY => SwaxeHunter.m4s_end_vel_y.Value;

        public override void OnEnter()
        {
            base.OnEnter();
            characterMotor.Motor.ForceUnground();
            characterMotor.velocity = characterDirection.forward * -lungeVelocityZ + Vector3.up * lungeVelocityY;

            base.PlayCrossfade("FullBody, Override", "Combo2", "Action.playbackRate", this.duration, 0.1f * duration);

            if (isAuthority)
            {
                new BlastAttack
                {
                    attacker = gameObject,
                    inflictor = gameObject,
                    teamIndex = teamComponent.teamIndex,
                    attackerFiltering = AttackerFiltering.NeverHitSelf,
                    baseDamage = 10 * damageStat,
                    radius = 20,
                    position = GetModelChildLocator().FindChild("Swing1Muzzle").position
                }.Fire();
            }
            EffectData effectData = new EffectData
            {
                scale = 20,
                origin = GetModelChildLocator().FindChild("Swing1Muzzle").position
            };

            EffectManager.SpawnEffect(Addressables.LoadAssetAsync<GameObject>(RoR2_Base_GreaterWisp.OmniExplosionVFXGreaterWisp_prefab).WaitForCompletion(), effectData, false);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if(fixedAge > duration)
            {
                GetComponent<SwaxeSwapComponent>().Swap(false);
                outer.SetNextStateToMain();
            }
        }
    }
}
