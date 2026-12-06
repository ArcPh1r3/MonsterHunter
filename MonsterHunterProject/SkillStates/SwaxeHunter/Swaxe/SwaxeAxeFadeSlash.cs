using MonsterHunter.Content.Survivors;
using MonsterHunter.SkillStates.MonsterHunter.Greatsword;
using RoR2;
using System.Collections.Generic;
using UnityEngine;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{
    public class SwaxeAxeFadeSlash : Combo
    {
        public override float baseDuration => SwaxeHunter.m3a_fade.baseDuration.Value;
        public override float attackStartTime => SwaxeHunter.m3a_fade.startTime.Value;
        public override float attackEndTime => SwaxeHunter.m3a_fade.endTime.Value;
        public override float earlyExitTime => SwaxeHunter.m3a_fade.earlyExitTime.Value;

        public override float lungeVelocityForward => -SwaxeHunter.m3a_fade_velocityZ.Value;
        public override float lungeVelocityY => 2;

        public override void OnEnter()
        {
            base.OnEnter();

            attack.modifyOutgoingOverlapInfoCallback = hohboy;
            attack.physForceFlags = PhysForceFlags.simplifiedMass | PhysForceFlags.ignoreGroundStick;
            attack.pushAwayForce = 1;
            attack.damageType = DamageType.Stun1s;
            attack.damageType.damageSource = DamageSource.Utility;
        }

        private void hohboy(List<OverlapAttack.OverlapInfo> hitList)
        {
            for (int i = 0; i < hitList.Count; i++)
            {
                CharacterBody body = hitList[i].hurtBox.healthComponent.body;
                Vector3 forwardPositionDifference = characterDirection.forward * SwaxeHunter.m3_fade_gather_forward.Value;
                Vector3 centerPosition = base.characterBody.footPosition + forwardPositionDifference;
                Vector3 destination = Vector3.Lerp(body.footPosition + forwardPositionDifference, centerPosition, SwaxeHunter.m3_fade_gather_percent.Value);
                Vector3 force = Trajectory.CalculateInitialHVelocityFromTime(body.footPosition, destination, SwaxeHunter.m3_fade_gather_time.Value, 0f, float.PositiveInfinity);
                force.y = SwaxeHunter.m3_fade_gather_y.Value;
                OverlapAttack.OverlapInfo value = hitList[i];
                value.pushDirection = force * (PhysForceInfo.simplifiedMassEffectiveMass[0] * SwaxeHunter.m3_fade_gather_final.Value);
                hitList[i] = value;
            }
        }

        protected override void PlayEnterAnimation()
        {
            base.PlayCrossfade("FullBody, Override", "Combo2", "Action.playbackRate", this.duration, 0.1f * duration);
        }
    }
}
