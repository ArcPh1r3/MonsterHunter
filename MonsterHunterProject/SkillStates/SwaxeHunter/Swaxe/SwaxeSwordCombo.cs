using MonsterHunter.SkillStates.MonsterHunter.Greatsword;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{
    public class SwaxeSwordCombo : Combo
    {
        public override float baseDuration => 1.2f;
        public override float earlyExitTime => 0.6f;
        public override float damageCoefficient => 3;
        public override float lungeVelocityInput => 8f;
        public override float lungeVelocityForward => 4;
        public override float lungeVelocityY => 5;
        public override float hitpauseDuration => 0.15f;
    }
}
