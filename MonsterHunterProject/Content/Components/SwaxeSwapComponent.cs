using RoR2;
using System;
using UnityEngine;

namespace MonsterHunter.Content.Components
{
    public class SwaxeSwapComponent: MonoBehaviour
    {
        [System.Serializable]
        public class GenericSkillSet
        {
            public GenericSkill primary;
            public GenericSkill secondary;
            public GenericSkill utility;
            public GenericSkill special;

            public void SetSkillLocator(SkillLocator skillLocator)
            {
                skillLocator.primary = primary;
                skillLocator.secondary= secondary;
                skillLocator.utility= utility;
                skillLocator.special = special;
            }
        }

        public GenericSkillSet AxeSet;
        public GenericSkillSet SwordSet;

        public GameObject TempAxeModel;
        public GameObject TempSwordModel;

        public bool isSwordSet;

        private SkillLocator skillLocator;

        private GameObject _currentSwaxe;
        private Animator _currentSwaxeAnimator;

        void Awake()
        {
            skillLocator = GetComponent<SkillLocator>();
            GetComponent<MonsterHunterController>().OnWeaponEquipped += SwaxeSwapComponent_OnWeaponEquipped;
        }

        private void SwaxeSwapComponent_OnWeaponEquipped(GameObject obj)
        {
            SetCurrentSwaxe(obj);
        }

        public void SetCurrentSwaxe(GameObject obj)
        {
            _currentSwaxe = obj;
            _currentSwaxeAnimator = _currentSwaxe.GetComponentInChildren<Animator>();
        }

        public void Swap(bool toSword)
        {
            if(isSwordSet == toSword)
            {
                Log.Error($"why are we trying to swap to the same weapon ({(toSword ? "sword" : "axe")})\n{Environment.StackTrace}");
                return;
            }
            isSwordSet = toSword;

            if (isSwordSet)
            {
                SwordSet.SetSkillLocator(skillLocator);
            }
            else
            {
                AxeSet.SetSkillLocator(skillLocator);
            }

            HG.AnimatorUtils.PlayAnimationOnAnimator(_currentSwaxeAnimator, "Base Layer", isSwordSet ? "ToSword" : "ToAxe");
        }
    }
}