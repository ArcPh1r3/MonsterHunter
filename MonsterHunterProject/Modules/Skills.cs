using EntityStates;
using R2API;
using MonsterHunter.Content;
using MonsterHunter.Content.Components;
using RoR2;
using RoR2.Skills;
using System;
using System.Collections.Generic;
using UnityEngine;
using MonsterHunter.Content.Greatswords;

namespace MonsterHunter.Modules
{
    internal static class Skills
    {
        internal static List<SkillFamily> skillFamilies = new List<SkillFamily>();
        internal static List<SkillDef> skillDefs = new List<SkillDef>();

        #region genericskills
        public static void CreateSkillFamilies(GameObject targetPrefab) => CreateSkillFamilies(targetPrefab, true, SkillSlot.Primary, SkillSlot.Secondary, SkillSlot.Utility, SkillSlot.Special);
        /// <summary>
        /// Create in order the GenericSkills for the skillslots desired, and create skillfamilies for them.
        /// </summary>
        /// <param name="targetPrefab">Body prefab to add GenericSkills</param>
        /// <param name="slots">Order of slots to add to the body prefab.</param>
        public static void CreateSkillFamilies(GameObject targetPrefab, bool destroyExisting, params SkillSlot[] slots)
        {
            if (destroyExisting)
            {
                KillSkillFamilies(targetPrefab);
            }

            SkillLocator skillLocator = targetPrefab.GetComponent<SkillLocator>();

            for (int i = 0; i < slots.Length; i++)
            {
                switch (slots[i])
                {
                    case SkillSlot.Primary:
                        skillLocator.primary = CreateGenericSkillWithSkillFamily(targetPrefab, "Primary");
                        break;
                    case SkillSlot.Secondary:
                        skillLocator.secondary = CreateGenericSkillWithSkillFamily(targetPrefab, "Secondary");
                        break;
                    case SkillSlot.Utility:
                        skillLocator.utility = CreateGenericSkillWithSkillFamily(targetPrefab, "Utility");
                        break;
                    case SkillSlot.Special:
                        skillLocator.special = CreateGenericSkillWithSkillFamily(targetPrefab, "Special");
                        break;
                    case SkillSlot.None:
                        break;
                }
            }
        }

        public static void KillSkillFamilies(GameObject targetPrefab)
        {
            foreach (GenericSkill obj in targetPrefab.GetComponentsInChildren<GenericSkill>())
            {
                UnityEngine.Object.DestroyImmediate(obj);
            }
        }

        public static void CreateSkillFamilies2(GameObject targetPrefab, int families = 15, bool destroyExisting = true)
        {
            SkillLocator skillLocator = targetPrefab.GetComponent<SkillLocator>();

            if ((families & (1 << 0)) != 0)
            {
                skillLocator.primary = CreateGenericSkillWithSkillFamily(targetPrefab, "Primary");
            }
            if ((families & (1 << 1)) != 0)
            {
                skillLocator.secondary = CreateGenericSkillWithSkillFamily(targetPrefab, "Secondary");
            }
            if ((families & (1 << 2)) != 0)
            {
                skillLocator.utility = CreateGenericSkillWithSkillFamily(targetPrefab, "Utility");
            }
            if ((families & (1 << 3)) != 0)
            {
                skillLocator.special = CreateGenericSkillWithSkillFamily(targetPrefab, "Special");
            }
        }

        public static GenericSkill CreateGenericSkillWithSkillFamily(GameObject targetPrefab, string familyName, bool hidden = false) {

            GenericSkill skill = targetPrefab.AddComponent<GenericSkill>();
            skill.skillName = familyName;
            skill.hideInCharacterSelect = hidden;

            SkillFamily newFamily = ScriptableObject.CreateInstance<SkillFamily>();
            (newFamily as ScriptableObject).name = targetPrefab.name + familyName + "Family";
            newFamily.variants = new SkillFamily.Variant[0];

            skill._skillFamily = newFamily;

            skillFamilies.Add(newFamily);
            return skill;
        }
        #endregion

        #region skillfamilies

        //everything calls this
        public static void AddSkillToFamily(SkillFamily skillFamily, SkillDef skillDef, UnlockableDef unlockableDef = null) {

            Array.Resize(ref skillFamily.variants, skillFamily.variants.Length + 1);

            skillFamily.variants[skillFamily.variants.Length - 1] = new SkillFamily.Variant {
                skillDef = skillDef,
                unlockableDef = unlockableDef,
                viewableNode = new ViewablesCatalog.Node(skillDef.skillNameToken, false, null)
            };
        }

        public static void AddSkillsToFamily(SkillFamily skillFamily, params SkillDef[] skillDefs) {

            foreach (SkillDef skillDef in skillDefs) {
                AddSkillToFamily(skillFamily, skillDef);
            }
        }
        public static void AddPrimarySkills(GameObject targetPrefab, params SkillDef[] skillDefs) {
            AddSkillsToFamily(targetPrefab.GetComponent<SkillLocator>().primary.skillFamily, skillDefs);
        }
        public static void AddSecondarySkills(GameObject targetPrefab, params SkillDef[] skillDefs) {
            AddSkillsToFamily(targetPrefab.GetComponent<SkillLocator>().secondary.skillFamily, skillDefs);
        }
        public static void AddUtilitySkills(GameObject targetPrefab, params SkillDef[] skillDefs) {
            AddSkillsToFamily(targetPrefab.GetComponent<SkillLocator>().utility.skillFamily, skillDefs);
        }
        public static void AddSpecialSkills(GameObject targetPrefab, params SkillDef[] skillDefs) {
            AddSkillsToFamily(targetPrefab.GetComponent<SkillLocator>().special.skillFamily, skillDefs);
        }

        public static void AddPassiveSkills(SkillFamily passiveSkillFamily, params SkillDef[] skillDefs)
        {
            AddSkillsToFamily(passiveSkillFamily, skillDefs);
        }

        /// <summary>
        /// pass in an amount of unlockables equal to or less than skill variants, null for skills that aren't locked
        /// <code>
        /// AddUnlockablesToFamily(skillLocator.primary, null, skill2UnlockableDef, null, skill4UnlockableDef);
        /// </code>
        /// </summary>
        public static void AddUnlockablesToFamily(SkillFamily skillFamily, params UnlockableDef[] unlockableDefs) {

            for (int i = 0; i < unlockableDefs.Length; i++) {
                SkillFamily.Variant variant = skillFamily.variants[i];
                variant.unlockableDef = unlockableDefs[i];
                skillFamily.variants[i] = variant;
            }
        }
        #endregion

        #region skilldefs
        public static SkillDef CreateSkillDef(SkillDefInfo skillDefInfo)
        {
            return CreateSkillDef<SkillDef>(skillDefInfo);
        }

        public static T CreateSkillDef<T>(SkillDefInfo skillDefInfo) where T : SkillDef
        {
            T skillDef = ScriptableObject.CreateInstance<T>();

            populateSKillDef(skillDefInfo, skillDef);

            skillDefs.Add(skillDef);

            return skillDef;
        }

        public static WeaponSkillDef CreateWeaponSkillDef(WeaponDef weapon)
        {
            WeaponSkillDef skillDef = ScriptableObject.CreateInstance<WeaponSkillDef>();
            SkillDefInfo skillDefInfo = new SkillDefInfo(weapon.name, weapon.nameToken, weapon.descriptionToken, weapon.icon);
            //todo populate keywords here
            populateSKillDef(skillDefInfo, skillDef);
            skillDef.weaponDef = weapon;
            return skillDef;
        }

        public static SteppedSkillDef CreateSteppedSkillDef(SkillDefInfo skillDefInfo, int stepCount = 2)
        {
            SteppedSkillDef skillDef = ScriptableObject.CreateInstance<SteppedSkillDef>();

            populateSKillDef(skillDefInfo, skillDef);

            skillDef.stepCount = stepCount;
            skillDef.stepGraceDuration = 0.75f;
            skillDef.stepResetTimer = 0.75f;

            skillDefs.Add(skillDef);

            return skillDef;
        }

        private static void populateSKillDef(SkillDefInfo skillDefInfo, SkillDef skillDef) {
            skillDef.skillName = skillDefInfo.skillName;
            (skillDef as ScriptableObject).name = skillDefInfo.skillName;
            skillDef.skillNameToken = skillDefInfo.skillNameToken;
            skillDef.skillDescriptionToken = skillDefInfo.skillDescriptionToken;
            skillDef.icon = skillDefInfo.icon;

            skillDef.activationState = skillDefInfo.activationState;
            skillDef.activationStateMachineName = skillDefInfo.activationStateMachineName;
            skillDef.baseMaxStock = skillDefInfo.baseMaxStock;
            skillDef.baseRechargeInterval = skillDefInfo.baseRechargeInterval;
            skillDef.beginSkillCooldownOnSkillEnd = skillDefInfo.beginSkillCooldownOnSkillEnd;
            skillDef.canceledFromSprinting = skillDefInfo.canceledFromSprinting;
            skillDef.forceSprintDuringState = skillDefInfo.forceSprintDuringState;
            skillDef.fullRestockOnAssign = skillDefInfo.fullRestockOnAssign;
            skillDef.interruptPriority = skillDefInfo.interruptPriority;
            skillDef.resetCooldownTimerOnUse = skillDefInfo.resetCooldownTimerOnUse;
            skillDef.isCombatSkill = skillDefInfo.isCombatSkill;
            skillDef.mustKeyPress = skillDefInfo.mustKeyPress;
            skillDef.cancelSprintingOnActivation = skillDefInfo.cancelSprintingOnActivation;
            skillDef.rechargeStock = skillDefInfo.rechargeStock;
            skillDef.requiredStock = skillDefInfo.requiredStock;
            skillDef.stockToConsume = skillDefInfo.stockToConsume;

            skillDef.keywordTokens = skillDefInfo.keywordTokens;
        }

        internal static SkillDef CreatePrimarySkillDef(SerializableEntityStateType state, string stateMachine, string skillNameToken, string skillDescriptionToken, Sprite skillIcon, bool agile) {

            SkillDefInfo info = new SkillDefInfo(skillNameToken, skillNameToken, skillDescriptionToken, skillIcon, state, stateMachine, agile);

            return CreateSkillDef(info);
        }

        internal static SteppedSkillDef CreatePrimarySteppedSkillDef(SerializableEntityStateType state, string stateMachine, string skillNameToken, string skillDescriptionToken, Sprite skillIcon, bool agile)
        {
            SkillDefInfo info = new SkillDefInfo(skillNameToken, skillNameToken, skillDescriptionToken, skillIcon, state, stateMachine, agile);

            return CreateSteppedSkillDef(info);
        }
        #endregion skilldefs
    }
}

/// <summary>
/// class for easily creating skilldefs with default values, and with a field for UnlockableDef
/// </summary>
internal class SkillDefInfo
{

    public string skillName;
    public string skillNameToken;
    public string skillDescriptionToken;
    public string[] keywordTokens = new string[0];
    public Sprite icon;

    public SerializableEntityStateType activationState;
    public InterruptPriority interruptPriority;
    public string activationStateMachineName;

    public float baseRechargeInterval;

    public int baseMaxStock = 1;
    public int rechargeStock = 1;
    public int requiredStock = 1;
    public int stockToConsume = 1;

    public bool isCombatSkill = true;
    public bool canceledFromSprinting;
    public bool forceSprintDuringState;
    public bool cancelSprintingOnActivation = true;

    public bool beginSkillCooldownOnSkillEnd;
    public bool fullRestockOnAssign = true;
    public bool resetCooldownTimerOnUse;
    public bool mustKeyPress;

    #region building
    public SkillDefInfo() { }

    public SkillDefInfo(string skillName,
                          string skillNameToken,
                          string skillDescriptionToken,
                          Sprite skillIcon,

                          SerializableEntityStateType activationState,
                          string activationStateMachineName,
                          InterruptPriority interruptPriority,
                          bool isCombatSkill,

                          float baseRechargeInterval)
    {
        this.skillName = skillName;
        this.skillNameToken = skillNameToken;
        this.skillDescriptionToken = skillDescriptionToken;
        this.icon = skillIcon;
        this.activationState = activationState;
        this.activationStateMachineName = activationStateMachineName;
        this.interruptPriority = interruptPriority;
        this.isCombatSkill = isCombatSkill;
        this.baseRechargeInterval = baseRechargeInterval;
    }
    /// <summary>
    /// Creates a skilldef for a typical primary.
    /// <para>combat skill, cooldown: 0, required stock: 0, InterruptPriority: Any</para>
    /// </summary>
    public SkillDefInfo(string skillName,
                          string skillNameToken,
                          string skillDescriptionToken,
                          Sprite skillIcon,

                          SerializableEntityStateType activationState,
                          string activationStateMachineName = "Weapon",
                          bool agile = false)
    {

        this.skillName = skillName;
        this.skillNameToken = skillNameToken;
        this.skillDescriptionToken = skillDescriptionToken;
        this.icon = skillIcon;

        this.activationState = activationState;
        this.activationStateMachineName = activationStateMachineName;

        this.interruptPriority = InterruptPriority.Any;
        this.isCombatSkill = true;
        this.baseRechargeInterval = 0;

        this.requiredStock = 0;
        this.stockToConsume = 0;

        this.cancelSprintingOnActivation = !agile;

        if (agile) this.keywordTokens = new string[] { "KEYWORD_AGILE" };
    }
    /// <summary>
    /// creates a barebones skilldef such as for a passive
    /// </summary>
    public SkillDefInfo(string skillName,
                          string skillNameToken,
                          string skillDescriptionToken,
                          Sprite skillIcon)
    {
        this.skillName = skillName;
        this.skillNameToken = skillNameToken;
        this.skillDescriptionToken = skillDescriptionToken;
        this.icon = skillIcon;
    }
    /// <summary>
    /// creates a barebones skilldef such as for a passive
    /// </summary>
    public SkillDefInfo(string skillName,
                          string skillNameToken,
                          string skillDescriptionToken,
                          Sprite skillIcon,
                          params string[] keywordTokens)
    {
        this.skillName = skillName;
        this.skillNameToken = skillNameToken;
        this.skillDescriptionToken = skillDescriptionToken;
        this.icon = skillIcon;
        this.keywordTokens = keywordTokens;
    }
    #endregion construction complete
}