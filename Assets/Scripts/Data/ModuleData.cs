using System;
using System.Collections.Generic;
using UnityEngine;

public enum ModuleType
{
    Attack,
    Heal,
    Defense,
    ModuleSupport,
    PlayerSupport
}
public enum ElementType
{
    Null,
    Fire,
    Water,
    Wind
}
public enum PlayerSupportObject
{
    HP,
    CriticalRate,
    CriticalMagnification,
    CooltimeReduction,
    FireElementMagnification,
    WaterElementMagnification,
    WindElementMagnification
}
public enum ModuleSupportObject
{
    EffectAmount,
    Cooltime,
    AddElement
}

[CreateAssetMenu(fileName = "ModuleData", menuName = "Scriptable Objects/ModuleData")]
public class ModuleData : ScriptableObject
{
    public MonoModule[] Modules;
}

[Serializable]public struct MonoModule
{
    public ModuleType moduleType; 
    public string module_name;
    public Sprite module_image;
    public List<Vector2Int> module_positions;
    public int module_model_id; 
    public int module_tia;
    public int attack_power;
    public float cooltime;
    public ElementType element;
    public int defense_power; 
    public int heal_amount;
    public float support_amount;
    public List<Vector2Int> support_positions; 
    public ElementType vote_element;
    public PlayerSupportObject player_support_object;
    public ModuleSupportObject module_support_object;
    public int element_vote_amount;
    [TextArea]
    public string description;
}