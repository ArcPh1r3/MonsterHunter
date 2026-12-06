using EntityStates;
using MonsterHunter.Content.Components;
using MonsterHunter.Content.Survivors;
using MonsterHunter.SkillStates.MonsterHunter.Greatsword;
using Rewired.UI;
using RoR2;
using RoR2BepInExPack.GameAssetPathsBetter;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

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
        private Vector3 hitOffset;

        public override void OnEnter()
        {
            lungeMaxVelocity = SwaxeHunter.m4s_dash_velocity.Value;

            base.OnEnter(); 

            PlayAnimation("FullBody, Override", "Combo1", "Action.playbackRate", 1);

            attack.modifyOutgoingOverlapInfoCallback = overlapCallback;
        }

        private void overlapCallback(List<OverlapAttack.OverlapInfo> hitList)
        {
            float closestDistance = float.PositiveInfinity;
            OverlapAttack.OverlapInfo closestHit = default;
            for (int i = 0; i < hitList.Count; i++)
            {
                if (hitList[i].hurtBox.healthComponent.body.rigidbody.mass < 250)
                {
                    continue;
                }
                var sqrDistance = (hitList[i].hitPosition - characterBody.corePosition).sqrMagnitude;
                if (sqrDistance < closestDistance)
                {
                    closestDistance = sqrDistance;
                    closestHit = hitList[i];
                }
            }

            //didn't find anything
            if(closestDistance == float.PositiveInfinity)
            {
                return;
            }

            hitTarget = closestHit.hurtBox;
            hitOffset = closestHit.hitPosition - closestHit.hurtBox.transform.position - characterDirection.forward * SwaxeHunter.m4s_discharge_latchoffset.Value;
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
                state.offset = hitOffset;
                outer.SetNextState(state);
            }
        }

        protected override void SetNextStateAuthority()
        {
            outer.SetNextState(new SwaxeSwordSpecialDischarge());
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
        public HurtBox targetHurtBox;
        public Vector3 offset;

        private GameObject _anchor;


        private Vector3 _initialPosition;
        private Vector3 _lastPosition;

        private Quaternion _lastRotation;

        private Transform _modelTransform;

        public override void OnEnter()
        {
            base.OnEnter();

            characterBody.fakeActorCounter++;

            _anchor = new GameObject("aliemAnchor");
            _anchor.transform.SetParent(targetHurtBox.transform);
            _anchor.transform.position = targetHurtBox.transform.position + offset;
            _anchor.transform.rotation = Util.QuaternionSafeLookRotation(-offset);

            _modelTransform = GetModelTransform();
            _initialPosition = _modelTransform ? _modelTransform.position : transform.position;
            _lastPosition = _initialPosition;

            _lastRotation = transform.rotation;

            this.modelLocator.enabled = false;
        }
        public override void Update()
        {
            base.Update();

            if (targetHurtBox != null)
            {
                UpdateRidingPosition();
            }
        }
        private void UpdateRidingPosition(bool fixedUpdate = false)
        {
            Vector3 lerpPosition = Vector3.Lerp(_initialPosition, _anchor.transform.position, base.fixedAge * 3);

            lerpPosition = Vector3.Lerp(_lastPosition, lerpPosition, 0.5f);

            characterMotor.Motor.SetPosition(lerpPosition);

            if (_modelTransform)
            {
                _modelTransform.position = lerpPosition;
                Quaternion rotation = Quaternion.Lerp(_lastRotation, _anchor.transform.rotation, 0.1f);
                _modelTransform.rotation = rotation;
                characterDirection.forward = -offset;
                _lastRotation = rotation;
            }

            _lastPosition = lerpPosition;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (targetHurtBox.healthComponent.alive)
            {
                if (base.isAuthority && base.characterMotor)
                {
                    characterMotor.moveDirection = Vector3.zero;
                    characterMotor.velocity = Vector3.zero;
                    characterMotor.rootMotion = Vector3.zero;

                    if (targetHurtBox != null )
                    {
                        UpdateRidingPosition(true);
                    }
                    else
                    {
                        StopRiding();
                        return;
                    }
                }
            }
            else
            {
                StopRiding();
                return;
            }
        }

        private void StopRiding()
        {
            if (modelLocator.enabled)
            {
                return;
            }
            characterBody.fakeActorCounter--;
            modelLocator.enabled = true;
            UnityEngine.Object.Destroy(_anchor);
        }

        public override void OnExit()
        {
            StopRiding();
            base.OnExit();
        }

        public override void OnSerialize(NetworkWriter writer)
        {
            base.OnSerialize(writer);
            writer.Write((Vector3)offset);
            writer.Write(HurtBoxReference.FromHurtBox(targetHurtBox));
        }
        public override void OnDeserialize(NetworkReader reader)
        {
            base.OnDeserialize(reader);
            offset = reader.ReadVector3();
            targetHurtBox = reader.ReadHurtBoxReference().ResolveHurtBox();
        }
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
        public override float lungeVelocityInput => 0;
        public override float lungeVelocityForward => 0;
        public override float lungeVelocityY => 0;

        public float baseRepeatInterval => SwaxeHunter.m4s_discharge_interval.Value;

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
                    procCoefficient = 1,
                    damageType = DamageTypeCombo.GenericSpecial,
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
