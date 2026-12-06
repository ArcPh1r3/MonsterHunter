using MonsterHunter.Content.Components;
using System;
using UnityEngine;

[CreateAssetMenu(fileName = "enc", menuName = "ScriptableObjects/EnchantmentDef", order = 1)]
public class EnchantmentDef : ScriptableObject
{
    [Header("General")]
    public string nameToken = "";
    public string descriptionToken = "";
    public Sprite icon = null;

    [HideInInspector]
    public ushort index; // assigned at runtime

    public Action<MonsterHunterController> OnApplied;
    public Action<MonsterHunterController> OnUnApplied;
}