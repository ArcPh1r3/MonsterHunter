using MonsterHunter.Content.Components;
using MonsterHunter.Content.Survivors;
using MonsterHunter.SkillStates.MonsterHunter.Greatsword;
using UnityEngine;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{
    public class SwaxeAxeSwapToSword : Combo
    {
        public override float lungeVelocityInput => 2;
        public override float lungeVelocityForward => 2;
        public override float lungeVelocityY => 2;

        public override float baseDuration => SwaxeHunter.m2s_tosword1.baseDuration.Value;
        public override float attackStartTime => SwaxeHunter.m2s_tosword1.startTime.Value;
        public override float attackEndTime => SwaxeHunter.m2s_tosword1.endTime.Value;
        public override float earlyExitTime => SwaxeHunter.m2s_tosword1.earlyExitTime.Value;

        //for copy paste
        //public override float baseDuration => SwaxeHunter.swaxeSwapToSword1.baseDuration.Value;
        //public override float attackStartTime => SwaxeHunter.swaxeSwapToSword1.startTime.Value;
        //public override float attackEndTime => SwaxeHunter.swaxeSwapToSword1.endTime.Value;
        //public override float earlyExitTime => SwaxeHunter.swaxeSwapToSword1.earlyExitTime.Value;

        private bool hasPlayedAnimation2;
        private float animation2Time => 0.2f;

        public override void OnEnter()
        {
            base.OnEnter();
            GetComponent<SwaxeSwapComponent>()?.Swap(true);
        }

        protected override void PlayEnterAnimation()
        {
            base.PlayCrossfade("FullBody, Override", "Combo1", "Action.playbackRate", this.duration, 0.1f * duration);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (!hasPlayedAnimation2 && fixedAge > duration * animation2Time)
            {
                hasPlayedAnimation2 = true;
                base.PlayCrossfade("FullBody, Override", "Slash1", "Action.playbackRate", this.duration, 0.1f * duration);
            }
        }

        protected override void OnEarlyExitAuthority()
        {
            outer.SetInterruptState(new SwaxeAxeSwapToSwordSwing2(), EntityStates.InterruptPriority.Skill);
        }
    }

    public class SwaxeAxeSwapToSwordSwing2 : Combo
    {
        public override float lungeVelocityInput => 2;
        public override float lungeVelocityForward => 2;
        public override float lungeVelocityY => 2;

        public override float baseDuration =>    SwaxeHunter.m2s_tosword2.baseDuration.Value;
        public override float attackStartTime => SwaxeHunter.m2s_tosword2.startTime.Value;
        public override float attackEndTime =>   SwaxeHunter.m2s_tosword2.endTime.Value;
        public override float earlyExitTime =>   SwaxeHunter.m2s_tosword2.earlyExitTime.Value;

        public override void OnEnter()
        {
            base.OnEnter();
        }

        protected override void PlayEnterAnimation()
        {
            base.PlayCrossfade("FullBody, Override", "Slash2", "Action.playbackRate", this.duration, 0.1f * duration);
        }
    }
}
