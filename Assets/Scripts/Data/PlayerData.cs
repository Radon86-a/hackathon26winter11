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
    public int module_original_id;
    public string module_type;//0:攻撃,1:回復,2:防御,3:補助
    public bool is_mono_attack;
    public int module_effect_amount;
    public float module_support_amount;
    public float module_cooltime;
    public float time;
    public string module_element;
    public int water_element_vote;//入った票の数をここに入れる
    public int fire_element_vote;
    public int wind_element_vote;
    public int element_vote;//属性投票システムの結果を入れる
}