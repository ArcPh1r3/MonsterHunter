using MonsterHunter.SkillStates.MonsterHunter.Greatsword;
using System;
using System.Collections.Generic;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{

    public class SwaxeAxeCombo : Combo
    {
        public override float baseDuration => 1.5f;
        public override float damageCoefficient => 5;
        //public override float lungeVelocityY => 0;
        public override float earlyExitTime => 0.6f;
        public override void OnEnter()
        {
            base.OnEnter();
        }
    }

    public class SwaxeSwordCombo : Combo
    {
        public override float baseDuration => 1.2f;
        public override float earlyExitTime => 0.6f;
        public override float damageCoefficient => 3;
        public override float lungeVelocityInput => 12f;
        public override float lungeVelocityForward => 4;
        public override float lungeVelocityY => 6;
        public override float hitpauseDuration => 0.15f;

        public override void OnEnter()
        {
            base.OnEnter();
        }
    }
}
