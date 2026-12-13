using System;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]public class EnclosureManager
{
    public event Action<Vector2> generate_enclosure_grid;
    public event Action delete_grid;
    public List<enclosure_grid> enclosure_grid_list;
    public EnclosureData enclosureData;
    public PlayerData playerData;
    public void GenerateEnclosure(List<Vector2> enclosure_position)
    {
        if(enclosure_position.Count == 0)
        {
            Debug.Log("筐体に大きさがありません");
            return;
        }
        
        if(generate_enclosure_grid?.GetInvocationList().Length == 0)
        {
            Debug.Log("筐体生成コードが登録されていないため生成できません");
            return;
        }
        else
        {
            enclosure_grid_list = new List<enclosure_grid>();
            for(int i = 0; i < enclosure_position.Count; i++)
            {
                generate_enclosure_grid?.Invoke(enclosure_position[i]);
                enclosure_grid new_enclosure_grid = new enclosure_grid();
                new_enclosure_grid.position = enclosure_position[i];
                enclosure_grid_list.Add(new_enclosure_grid);
            }
        }
        Debug.Log("筐体が正常に生成されました");
    }
    public void DeleteAllEnclosureGrid()
    {
        delete_grid?.Invoke();
    }
    public void ChangeEnclosure(int enclosure_id)
    {
        DeleteAllEnclosureGrid();
        playerData.player_hp = enclosureData.Enclosures[enclosure_id].enclosure_hp;
        playerData.player_critical_rate = enclosureData.Enclosures[enclosure_id].enclosure_critical_rate;
        playerData.player_critical_magnification = enclosureData.Enclosures[enclosure_id].enclosure_critical_magnification;
        playerData.player_element = enclosureData.Enclosures[enclosure_id].enclosure_element;
        playerData.player_water_element_magnification = enclosureData.Enclosures[enclosure_id].enclosure_water_element_magnification;
        playerData.player_fire_element_magnification = enclosureData.Enclosures[enclosure_id].enclosure_fire_element_magnification;
        playerData.player_wind_element_magnification = enclosureData.Enclosures[enclosure_id].enclosure_wind_element_magnification;
        playerData.player_module_cooltime_reduction = enclosureData.Enclosures[enclosure_id].enclosure_cooltime_reduction;
        GenerateEnclosure(enclosureData.Enclosures[enclosure_id].positions);
    }
    public void DroppedModule(Module module, Vector2 dropped_position)
    {
        List<Vector2> module_position = module.module_size;
        // モジュールが回転しているときにmodule_positionを回転した後の形になるようにする
        bool can_place = true;
        for(int i = 0; i < module_position.Count; i++)
        {
            for(int j = 0; j < enclosure_grid_list.Count; j++)
            {
                bool is_ok = false;
                if(module_position[i] == enclosure_grid_list[j].position && enclosure_grid_list[j].occupy_module == null)
                {
                    is_ok = true;
                }
                if(!is_ok)
                {
                    can_place = false;
                }
            } 
        }
        module.ModulePlased(can_place, dropped_position);
    }
}

[Serializable]public struct enclosure_grid
{
    public Vector2 position;
    public List<string> occupy_module;
}