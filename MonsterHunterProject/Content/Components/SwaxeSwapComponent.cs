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

        void Awake()
        {
            skillLocator = GetComponent<SkillLocator>();
        }

        public void Swap(bool toSword)
        {
            if(isSwordSet == toSword)
            {
                Log.Error("why are we trying to swap to the same weapon" + Environment.StackTrace);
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

            TempAxeModel.SetActive(!isSwordSet);
            TempSwordModel.SetActive(isSwordSet);
        }
    }
}