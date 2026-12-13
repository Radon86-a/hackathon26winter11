using System;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

[CreateAssetMenu(fileName = "ModuleData", menuName = "Scriptable Objects/ModuleData")]
public class ModuleData : ScriptableObject
{
    public AttackModule[] AttackModules;
}

[Serializable]public struct AttackModule
{
    public string module_name;
    public Sprite module_image;
    public int attack;
    public float attack_cooltime;
    public string element;
    public List<Vector2> positions; 
}
[Serializable]public struct HealModule
{
    public string module_name;
    public Sprite module_image;
    public int heal;
    public float heal_cooltime;
    public List<Vector2> positions; 
}
[Serializable]public struct DefenseModule
{
    public string module_name;
    public Sprite module_image;
    public int defence;
    public float defence_cooltime;
    public List<Vector2> positions; 
}
[Serializable]public struct SupportModule
{
    public string module_name;
    public Sprite module_image;
    public string element;
    public int element_amount;
    public List<Vector2> positions; 
    public List<Vector2> support_positions; 
}