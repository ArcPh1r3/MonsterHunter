using MonsterHunter.Content.Components;
using MonsterHunter.Content.Greatswords;
using R2API;
using System;
using UnityEngine;

namespace MonsterHunter.Content.Enchantments
{
    public abstract class BaseEnchantment<T> : BaseEnchantment where T : BaseEnchantment<T>
    {
        public static T instance { get; private set; }

        public BaseEnchantment()
        {
            if (instance != null) throw new InvalidOperationException("Singleton class \"" + typeof(T).Name + "\" inheriting BaseEnchantment was instantiated twice");
            instance = this as T;
        }
    }

    public abstract class BaseEnchantment
    {
        public EnchantmentDef enchantmentDef { get; private set; }
        public abstract string nameToken { get; }
        public abstract string name { get; }
        public abstract string desc { get; }
        public abstract string iconName { get; }

        public virtual string nameTokenFull
        {
            get
            {
                return "ROB_MONSTERHUNTER_ENCHANTMENT_" + nameToken + "_NAME";
            }
        }

        public virtual string descToken
        {
            get
            {
                return "ROB_MONSTERHUNTER_ENCHANTMENT_" + nameToken + "_DESC";
            }
        }

        public virtual void Init()
        {
            CreateLang();
            CreateEnchantment();
        }

        protected void CreateLang()
        {
            LanguageAPI.Add("ROB_MONSTERHUNTER_ENCHANTMENT_" + nameToken + "_NAME", name);
            LanguageAPI.Add("ROB_MONSTERHUNTER_ENCHANTMENT_" + nameToken + "_DESC", desc);
        }

        protected void CreateEnchantment()
        {
            Sprite icon = null;
            if (iconName != "") icon = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>(iconName);

            enchantmentDef = (EnchantmentDef)ScriptableObject.CreateInstance<EnchantmentDef>();
            enchantmentDef.name = name;
            enchantmentDef.nameToken = nameTokenFull;
            enchantmentDef.descriptionToken = descToken;
            enchantmentDef.OnApplied = OnApplied;
            enchantmentDef.OnUnApplied = OnApplied;

            EnchantmentCatalog.AddEnchantment(enchantmentDef);
        }

        public virtual void OnApplied(MonsterHunterController hunter)
        {

        }
        public virtual void OnUnApplied(MonsterHunterController hunter)
        {

        }
    }
}