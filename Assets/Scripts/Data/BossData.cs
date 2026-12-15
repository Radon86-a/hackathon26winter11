using UnityEngine;
using System;

[CreateAssetMenu(fileName = "BossData", menuName = "Scriptable Objects/BossData")]
public class BossData : ScriptableObject
{
    public MonoBoss[] bosses;
}

[Serializable]public struct MonoBoss
{
    public Sprite enemy_image;
    public string enemy_name;
    public ElementType enemy_element;
    public int enemy_hp;
    public int enemy_attack;
    public float enemy_attack_cooltime;
    public float enemy_element_magnification;
    public float enemy_critical_rate;
    public float enemy_critical_magnification;
}