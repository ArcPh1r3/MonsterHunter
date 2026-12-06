using MonsterHunter.Content.Greatswords;
using R2API;
using RoR2;
using RoR2.Skills;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace MonsterHunter.Content.Weapons
{
    public abstract class BaseWeapon<T> : BaseWeapon where T : BaseWeapon<T>
    {
        public static T instance { get; private set; }

        public BaseWeapon()
        {
            if (instance != null) throw new InvalidOperationException("Singleton class \"" + typeof(T).Name + "\" inheriting BaseWeapon was instantiated twice");
            instance = this as T;
        }
    }

    public abstract class BaseWeapon
    {
        public WeaponDef weaponDef { get; private set; }
        public abstract string nameToken { get; }
        public abstract string name { get; }
        public abstract string desc { get; }
        public abstract string iconName { get; }
        public abstract SkillDef skillDef { get; }
        public abstract float power { get; }
        public abstract float attackSpeed { get; }
        public abstract float chargeSpeed { get; }
        public abstract GameObject modelPrefab { get; }
        public abstract AnimatorOverrideController animatorOverride { get; }
        public abstract string[] enchantments { get; }

        public virtual string nameTokenFull
        {
            get
            {
                return "ROB_MONSTERHUNTER_WEAPON_" + nameToken + "_NAME";
            }
        }

        public virtual string descToken
        {
            get
            {
                return "ROB_MONSTERHUNTER_WEAPON_" + nameToken + "_DESC";
            }
        }

        public virtual void Init()
        {
            CreateLang();
            CreateWeapon();
        }

        protected void CreateLang()
        {
            LanguageAPI.Add("ROB_MONSTERHUNTER_WEAPON_" + nameToken + "_NAME", name);
            LanguageAPI.Add("ROB_MONSTERHUNTER_WEAPON_" + nameToken + "_DESC", desc);
        }

        protected void CreateWeapon()
        {
            Sprite icon = null;
            if (iconName != "") icon = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>(iconName);

            weaponDef = WeaponDef.CreateWeaponDefFromInfo(new WeaponDefInfo
            {
                nameToken = "ROB_MONSTERHUNTER_WEAPON_" + nameToken + "_NAME",
                descriptionToken = "ROB_MONSTERHUNTER_WEAPON_" + nameToken + "_DESC",
                icon = icon,
                skillDef = skillDef,
                power = power,
                attackSpeed = attackSpeed,
                chargeSpeed = chargeSpeed,
                modelPrefab = modelPrefab
            });
            weaponDef.enchantments = enchantments;
            weaponDef.name = name;

            if (modelPrefab) Modules.MonsterHunterAssets.ConvertAllRenderersToHopooShader(modelPrefab);

            WeaponCatalog.AddWeapon(weaponDef);
        }
    }
}