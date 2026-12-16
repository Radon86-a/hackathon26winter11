using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public ModuleData moduleData;
    public EnclosureData enclosureData;
    public PlayerData playerData;
    public HPBerManager hPBerManager;
    public List<PlayerModule> playerModules;
    public bool is_battling;
    public Attack attack;
    public int attacking_enemy_number;
    public GameObject hp_ber;
    public HPBer hp_ber_class;
    public event Action player_killed;
    void Update()
    {
        if(playerData.player_current_hp <= 0)
        {
            PlayerKilled();
        }
    }
    public void Initialize(Attack get_attack)
    {
        Vector2 generate_position = new Vector2();
        RectTransform rectTransform = GetComponent<RectTransform>();
        generate_position.x = rectTransform.position.x;
        generate_position.y = rectTransform.position.y- 80f;
        hp_ber = hPBerManager.GenerateHPBer(generate_position);
        hp_ber_class = hp_ber.GetComponent<HPBer>();
        ChangeEnclosure(0);
        playerData.player_current_hp = playerData.player_max_hp;
        hp_ber_class.UpdateHPBer(playerData.player_current_hp, playerData.player_max_hp);
        is_battling = false;
        attack = get_attack;
        playerData.player_modules = new List<PlayerModule>();
        playerModules = new List<PlayerModule>(playerData.player_modules);
        attack.attacked_to_player += PlayerDamaged;
    }
    public void StartBattle()
    {
        is_battling = true;
        for(int i = 0; i < playerModules.Count; i++)
        {
            PlayerModule module = playerModules[i];
            module.time = module.module_cooltime;
            playerModules[i] = module;
        }
    }
    public void EndBattle()
    {
        is_battling = false;
    }
    public void PlayerDamaged(AttackPackage attackPackage)
    {
        //プレイヤーがダメージを受けたときの処理を書く
        int damage = attackPackage.damage;
        switch(playerData.player_element)
        {
            case ElementType.Fire:
                if(attackPackage.element == ElementType.Water)
                {
                    float damage_f = damage * attackPackage.element_magnification;
                    damage = (int)damage_f;
                }
                else if(attackPackage.element == ElementType.Wind)
                {
                    float damage_f = damage / 2;
                    damage = (int)damage_f;
                }
                else{}
            break;
            case ElementType.Water:
            if(attackPackage.element == ElementType.Wind)
                {
                    float damage_f = damage * attackPackage.element_magnification;
                    damage = (int)damage_f;
                }
                else if(attackPackage.element == ElementType.Fire)
                {
                    float damage_f = damage / 2;
                    damage = (int)damage_f;
                }
                else{}
            break;
            case ElementType.Wind:
            if(attackPackage.element == ElementType.Fire)
                {
                    float damage_f = damage * attackPackage.element_magnification;
                    damage = (int)damage_f;
                }
                else if(attackPackage.element == ElementType.Water)
                {
                    float damage_f = damage / 2;
                    damage = (int)damage_f;
                }
                else{}
            break;
            case ElementType.Null:
            break;
            default:
            Debug.Log("プレイヤーは未知の属性です");
            break;
        }
        playerData.player_current_hp -= damage;
        hp_ber_class.UpdateHPBer(playerData.player_current_hp, playerData.player_max_hp);
    }
    public void PlayerKilled()
    {
        //プレイヤーがやられたときの処理を書く
        attack.attacked_to_player -= PlayerDamaged;
        player_killed?.Invoke();
    }
    public void ChangeEnclosure(int enclosure_id)
    {
        playerData.player_enclosure_id = enclosure_id;
        playerData.player_max_hp = enclosureData.Enclosures[enclosure_id].enclosure_hp;
        if(playerData.player_current_hp > playerData.player_max_hp)
        {
            playerData.player_current_hp = playerData.player_max_hp;
        }
        playerData.player_critical_rate = enclosureData.Enclosures[enclosure_id].enclosure_critical_rate;
        playerData.player_critical_magnification = enclosureData.Enclosures[enclosure_id].enclosure_critical_magnification;
        playerData.player_element = enclosureData.Enclosures[enclosure_id].enclosure_element;
        playerData.player_water_element_magnification = enclosureData.Enclosures[enclosure_id].enclosure_water_element_magnification;
        playerData.player_fire_element_magnification = enclosureData.Enclosures[enclosure_id].enclosure_fire_element_magnification;
        playerData.player_wind_element_magnification = enclosureData.Enclosures[enclosure_id].enclosure_wind_element_magnification;
        playerData.player_module_cooltime_reduction = enclosureData.Enclosures[enclosure_id].enclosure_cooltime_reduction;
        hp_ber_class.UpdateHPBer(playerData.player_current_hp, playerData.player_max_hp);
    }
}
