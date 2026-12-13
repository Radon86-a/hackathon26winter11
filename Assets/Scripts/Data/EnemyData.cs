using System;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    public Enemy[] enemies;
}

[Serializable]public struct Enemy
{
    public Sprite enemy_image;
    public string enemy_name;
    public string enemy_element;
    public int enemy_hp;
    public int enemy_attack;
    public float enemy_attack_cooltime;
    public float enemy_element_magnification;
    public float critical_rate;
    public float critical_magnification;
}