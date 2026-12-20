using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    public OneEnemy[] enemies;
}

[Serializable]public struct OneEnemy
{
    public Sprite enemy_image;
    public string enemy_name;
    public List<int> enemy_boss;
    public ElementType enemy_element;
    public int enemy_hp;
    public int enemy_attack;
    public float enemy_attack_cooltime;
    public float enemy_element_magnification;
    public float enemy_critical_rate;
    public float enemy_critical_magnification;
}