using System;
using System.Collections.Generic;
using UnityEngine;

public enum ModuleType
{
    Attack,
    Heal,
    Defense,
    Support
}
public enum ElementType
{
    Null,
    Fire,
    Water,
    Wind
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
    public List<Vector2> module_positions;
    public int module_model_id; 
    public int module_tia;
    public int attack_power;
    public float cooltime;
    public ElementType element;
    public int defense_power; 
    public int heal_amount;
    public float support_amount;
    public List<Vector2> support_positions; 
    public ElementType vote_element;
    public int element_vote_amount;
    [TextArea]
    public string description;
}