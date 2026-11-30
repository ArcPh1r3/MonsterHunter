using MonsterHunter.Content.Components;
using MonsterHunter.SkillStates.MonsterHunter.Greatsword;
using System;
using System.Collections.Generic;
using System.Text;

namespace MonsterHunter.SkillStates.SwaxeHunter.Swaxe
{
    public class SwaxeAxeSwapToSword : Combo
    {
        public override void OnEnter()
        {
            base.OnEnter();
            GetComponent<SwaxeSwapComponent>()?.Swap(true);
        }
    }
    public class SwaxeSwordSwapToAxe : Combo
    {
        public override void OnEnter()
        {
            base.OnEnter();
            GetComponent<SwaxeSwapComponent>()?.Swap(false);
        }
    }

    public class SwaxeAxeCombo : Combo
    {
        public override void OnEnter()
        {
            baseDuration = 1.5f;
            base.OnEnter();
            attack.damage = 5 * damageStat; 
        }
    }

    public class SwaxeSwordCombo : Combo
    {
        public override void OnEnter()
        {
            baseDuration = 0.9f;
            base.OnEnter();
            attack.damage = 3 * damageStat;
        }
    }
}
