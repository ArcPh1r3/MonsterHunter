using MonsterHunter.Content.Components;
using MonsterHunter.Content.Survivors;
using MonsterHunter.SkillStates.MonsterHunter.Greatsword;
using UnityEngine;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{
    //uppercut
    public class SwaxeSwordSwapToAxe : Combo
    {

        public override float lungeVelocityInput => 0;
        public override float lungeVelocityForward => 0;
        public override float lungeVelocityY => SwaxeHunter.m2s_uppercut_lungeVelocityY.Value;

        private bool hasPlayedAnimation2;
        private float animation2Time => 0.2f;

        public override void OnEnter()
        {
            base.OnEnter();
            GetComponent<SwaxeSwapComponent>()?.Swap(false);
            attack.forceVector = Vector3.up * SwaxeHunter.m2s_uppercut_force.Value;
            attack.physForceFlags = RoR2.PhysForceFlags.simplifiedMass | RoR2.PhysForceFlags.ignoreGroundStick;
        }

        protected override void PlayEnterAnimation()
        {
            base.PlayCrossfade("FullBody, Override", "Combo1", "Action.playbackRate", this.duration, 0.1f * duration);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if(!hasPlayedAnimation2 && fixedAge > duration * animation2Time)
            {
                hasPlayedAnimation2 = true;
                base.PlayCrossfade("FullBody, Override", "Uppercut", "Action.playbackRate", this.duration, 0.1f * duration);
            }
        }
    }
}
