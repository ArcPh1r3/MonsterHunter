using MonsterHunter.SkillStates.MonsterHunter.Greatsword;
using System;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{

    public class SwaxeAxeCombo : Combo
    {
        public override float baseDuration => 1.5f;
        public override float damageCoefficient => 5;
        //public override float lungeVelocityY => 0;
        public override float earlyExitTime => 0.6f;
    }
}
