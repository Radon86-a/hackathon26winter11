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
        if(is_battling)
        {
            for(int i = 0; i < playerModules.Count; i++)
            {
                PlayerModule module = playerModules[i];
                module.time -= Time.deltaTime;
                playerModules[i] = module;
                if(module.time <= 0)
                {
                    switch(module.module_type)
                    {
                        case ModuleType.Attack:
                        switch(module.module_element)
                        {
                            case ElementType.Fire:
                            attack.AttackToEnemy
                        (module.module_effect_amount,
                        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_attack,
                        1, //仮に１にするが本番の実装ではmodule.element_vote,
                        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_element,
                        module.module_element,
                        playerData.player_critical_rate,
                        playerData.player_critical_magnification,
                        playerData.player_fire_element_magnification,
                        attacking_enemy_number);
                            break;
                            case ElementType.Water:
                            attack.AttackToEnemy
                        (module.module_effect_amount,
                        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_attack,
                        1, //仮に１にするが本番の実装ではmodule.element_vote,
                        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_element,
                        module.module_element,
                        playerData.player_critical_rate,
                        playerData.player_critical_magnification,
                        playerData.player_water_element_magnification,
                        attacking_enemy_number);
                            break;
                            case ElementType.Wind:
                            attack.AttackToEnemy
                        (module.module_effect_amount,
                        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_attack,
                        1, //仮に１にするが本番の実装ではmodule.element_vote,
                        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_element,
                        module.module_element,
                        playerData.player_critical_rate,
                        playerData.player_critical_magnification,
                        playerData.player_wind_element_magnification,
                        attacking_enemy_number);
                            break;
                            case ElementType.Null:
                            attack.AttackToEnemy
                        (module.module_effect_amount,
                        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_attack,
                        1, //仮に１にするが本番の実装ではmodule.element_vote,
                        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_element,
                        module.module_element,
                        playerData.player_critical_rate,
                        playerData.player_critical_magnification,
                        1f,
                        attacking_enemy_number);
                            break;
                            default:
                            break;
                        }
                        break;

                        case ModuleType.Heal:
                        playerData.player_current_hp += module.module_effect_amount;
                        if(playerData.player_current_hp > playerData.player_max_hp)
                        {
                            playerData.player_current_hp = playerData.player_max_hp;
                        }
                        break;

                        case ModuleType.Defense:
                        //ここにバリアの処理を書く
                        break;

                        case ModuleType.Support:
                        break;

                        default:
                        Debug.Log("未知のmodule_typeです");
                        break;
                    }
                    module.time = module.module_cooltime;
                    playerModules[i] = module;
                }
            }
        }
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
    public void CalculationData()
    {
        playerModules = new List<PlayerModule>(playerData.player_modules);
        //モジュール同士の相互作用を計算するコードをここに書く
    }
    public void AddModule(int module_original_id, int module_id, ModuleType module_type)
    {
        PlayerModule new_player_module = new PlayerModule();
        new_player_module.module_original_id = module_original_id;
        new_player_module.module_id = module_id;
        new_player_module.module_type = module_type;
        switch(new_player_module.module_type)
        {
            case ModuleType.Attack:
            new_player_module.module_effect_amount = moduleData.Modules[module_id].attack_power;
            new_player_module.module_cooltime = moduleData.Modules[module_id].cooltime;
            new_player_module.module_element = moduleData.Modules[module_id].element;
            break;

            case ModuleType.Heal:
            new_player_module.module_effect_amount = moduleData.Modules[module_id].heal_amount;
            new_player_module.module_cooltime = moduleData.Modules[module_id].cooltime;
            break;

            case ModuleType.Defense:
            new_player_module.module_effect_amount = moduleData.Modules[module_id].defense_power;
            new_player_module.module_cooltime = moduleData.Modules[module_id].cooltime;
            break;

            case ModuleType.Support:
            new_player_module.module_support_amount = moduleData.Modules[module_id].support_amount;
            break;

            default:
            Debug.Log("未知のmodule_typeです");
            break;
        }
        playerData.player_modules.Add(new_player_module);
        CalculationData();
    }

    public void DeleteModule(int delete_module_original_id)
    {
        for(int i = 0; i < playerData.player_modules.Count; i++)
        {
            if(playerData.player_modules[i].module_original_id == delete_module_original_id)
            {
                playerData.player_modules.RemoveAt(i);
                playerModules = new List<PlayerModule>(playerData.player_modules);
                CalculationData();
            }
        }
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
