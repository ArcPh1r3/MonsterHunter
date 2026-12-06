using UnityEngine;
using RoR2;
using RoR2.Skills;

[CreateAssetMenu(fileName = "wpn", menuName = "ScriptableObjects/WeaponDef", order = 1)]
public class WeaponDef : ScriptableObject
{
    [Header("General")]
    public string nameToken = "";
    public string descriptionToken = "";
    public Sprite icon = null;

    [Header("Properties")]
    public SkillDef skillDef = null;
    public float power = 1f;
    public float attackSpeed = 1f;
    public float chargeSpeed = 1f;
    public string[] enchantments = new string[0];

    [Header("Visuals")]
    public GameObject modelPrefab = null;
    public GameObject swingEffectOverride = null;
    public GameObject impactEffectOverride = null;
    public AnimatorOverrideController animatorOverride = null;
    public MonsterHunterSoundOverride[] soundStringOverrides = new MonsterHunterSoundOverride[0];

    [HideInInspector]
    public ushort index; // assigned at runtime

    public static WeaponDef CreateWeaponDefFromInfo(WeaponDefInfo weaponDefInfo)
    {
        WeaponDef weaponDef = (WeaponDef)ScriptableObject.CreateInstance(typeof(WeaponDef));

        weaponDef.nameToken = weaponDefInfo.nameToken;
        weaponDef.descriptionToken = weaponDefInfo.descriptionToken;
        weaponDef.icon = weaponDefInfo.icon;

        weaponDef.skillDef = weaponDefInfo.skillDef;
        weaponDef.power = weaponDefInfo.power;
        weaponDef.attackSpeed = weaponDefInfo.attackSpeed;
        weaponDef.chargeSpeed = weaponDefInfo.chargeSpeed;

        weaponDef.modelPrefab = weaponDefInfo.modelPrefab;

        return weaponDef;
    }
}

[System.Serializable]
public struct WeaponDefInfo
{
    public string nameToken;
    public string descriptionToken;
    public Sprite icon;

    public SkillDef skillDef;
    public float power;
    public float attackSpeed;
    public float chargeSpeed;

    public GameObject modelPrefab;
}

[System.Serializable]
public struct MonsterHunterSoundOverride
{
    public string originalSoundString;
    public string newSoundString;
}