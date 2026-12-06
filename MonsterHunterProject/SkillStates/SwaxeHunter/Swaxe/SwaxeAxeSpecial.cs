using MonsterHunter.Content.Components;
using MonsterHunter.Content.Survivors;
using MonsterHunter.SkillStates.MonsterHunter.Greatsword;
using RoR2;
using UnityEngine;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{
    public class SwaxeAxeSpecial : LungeMelee
    {
        protected virtual float lungeDelay => SwaxeHunter.m4a_dash_delay.Value;

        public override float baseDuration => SwaxeHunter.m4a_Dash.baseDuration.Value;
        public override float attackStartTime => SwaxeHunter.m4a_Dash.startTime.Value;
        public override float attackEndTime => SwaxeHunter.m4a_Dash.endTime.Value;
        public override float earlyExitTime => SwaxeHunter.m4a_Dash.earlyExitTime.Value;
        public override string hitboxGroupName => "Sword";

        private float delayStopwatch;
        private HurtBox hitTarget;
        private Vector3 hitOffset;

        public float baseRepeatInterval => SwaxeHunter.m4a_dash_interval.Value;

        private float repeatInterval;
        private float repeatStopwatch;

        public override void OnEnter()
        {
            base.OnEnter();
            repeatInterval = baseRepeatInterval / attackSpeedStat;

            lungeMaxVelocity = SwaxeHunter.m4a_dash_velocity.Value;

            attack.forceVector = characterDirection.forward * SwaxeHunter.m4a_dash_force.Value + Vector3.up * SwaxeHunter.m4a_dash_forceY.Value;
            attack.physForceFlags = PhysForceFlags.simplifiedMass | PhysForceFlags.ignoreGroundStick;
            attack.pushAwayForce = 0;

            PlayAnimation("FullBody, Override", "Combo1", "Action.playbackRate", 2);
        }

        public override void FixedUpdate()
        {
            delayStopwatch += Time.deltaTime;
            if (delayStopwatch < lungeDelay)
            {
                fixedAge = 0;
                lungeStopwatch = 0;
                stopwatch = 0;
            }
            base.FixedUpdate();
        }

        public override void FireAttackEnter()
        {
            base.FireAttackEnter();
            PlayRepeatAnimation();
        }

        public override void FireAttackUpdate()
        {
            base.FireAttackUpdate();
            if (!inHitPause)
            {
                repeatStopwatch += Time.deltaTime;
                if (repeatStopwatch > repeatInterval)
                {
                    repeatStopwatch = 0;
                    attack.ResetIgnoredHealthComponents();
                    PlayRepeatAnimation();
                    hitstopAvailable = true;
                }
            }
        }

        private void PlayRepeatAnimation()
        {
            base.PlayAnimation("FullBody, Override", "DashSlashEnd", "Action.playbackRate", this.repeatInterval);//, 0.1f * duration);

            EffectData effectData = new EffectData
            {
                scale = 10,
                origin = GetModelChildLocator().FindChild("Swing1Muzzle").position
            };

            EffectManager.SpawnEffect(Modules.MonsterHunterAssets.whirlwindEffect, effectData, false);
        }

        protected override void OnHitAuthority()
        {
            base.OnHitAuthority();
            hitstopAvailable = false;
        }

        public override void OnExit()
        {
            base.OnExit();

            GetComponent<SwaxeSwapComponent>().Swap(true);
        }
    }
}
