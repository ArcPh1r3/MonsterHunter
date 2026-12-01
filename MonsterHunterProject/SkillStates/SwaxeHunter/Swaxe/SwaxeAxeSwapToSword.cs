using MonsterHunter.Content.Components;
using MonsterHunter.SkillStates.MonsterHunter.Greatsword;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{
    public class SwaxeAxeSwapToSword : Combo
    {
        public override void OnEnter()
        {
            base.OnEnter();
            GetComponent<SwaxeSwapComponent>()?.Swap(true);
        }
    }
}
