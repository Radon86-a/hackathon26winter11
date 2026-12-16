using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject
{
    public string player_name;
    public int player_max_hp;
    public int player_current_hp;
    public float player_critical_rate;
    public float player_critical_magnification;
    public ElementType player_element;
    public float player_water_element_magnification;
    public float player_fire_element_magnification;
    public float player_wind_element_magnification;
    public float player_module_cooltime_reduction;
    public int player_enclosure_id;
    public List<PlayerModule> player_modules;
}