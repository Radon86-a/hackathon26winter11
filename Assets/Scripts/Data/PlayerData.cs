using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject
{
    public string player_name;
    public int player_hp;
    public float player_critical_rate;
    public float player_critical_magnification;
    public string player_element;
    public float player_water_element_magnification;
    public float player_fire_element_magnification;
    public float player_wind_element_magnification;
    public float player_module_cooltime_reduction;
    public int player_enclosure_id;
    public List<PlayerModule> player_modules;
}

[Serializable]public struct PlayerModule
{
    public int module_id;
    public string module_type;//0:単体攻撃,1:複数攻撃,2:回復,3:防御,4:補助
    public int module_effect;
    public float module_cooltime;
    public float time;
    public string module_element;
    public int water_element_vote;
    public int fire_element_vote;
    public int wind_element_vote;
}