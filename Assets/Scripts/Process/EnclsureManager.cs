using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]public class EnclosureManager
{
    public event Action<Vector2Int> generate_enclosure_grid;
    public event Action delete_grid;
    public List<enclosure_grid> enclosure_grid_list;
    public EnclosureData enclosureData;
    public PlayerData playerData;
    public PlayerManager playerManager;
    public void Initialize()
    {
        enclosure_grid_list = new List<enclosure_grid>();
    }
    public void GenerateEnclosure(List<Vector2Int> enclosure_position)
    {
        if(enclosure_position.Count == 0)
        {
            Debug.Log("筐体に大きさがありません");
            return;
        }
        
        if (generate_enclosure_grid == null || generate_enclosure_grid.GetInvocationList().Length == 0)
        {
            Debug.Log("筐体生成コードが登録されていないため生成できません");
            return;
        }
        else
        {
            enclosure_grid_list = new List<enclosure_grid>();
            for(int i = 0; i < enclosure_position.Count; i++)
            {
                enclosure_grid new_enclosure_grid = new enclosure_grid();
                new_enclosure_grid.position = enclosure_position[i];
                new_enclosure_grid.occupy_module_id = new List<Vector2Int>();
                enclosure_grid_list.Add(new_enclosure_grid);
                generate_enclosure_grid?.Invoke(enclosure_position[i]);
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
        ResetEnclosureStatus();
        GenerateEnclosure(enclosureData.Enclosures[enclosure_id].positions);
    }
    public void ResetEnclosureStatus()
    {
        playerData.player_max_hp = enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_hp;
        playerData.player_critical_rate = enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_critical_rate;
        playerData.player_critical_magnification = enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_critical_magnification;
        playerData.player_element = enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_element;
        playerData.player_water_element_magnification = enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_water_element_magnification;
        playerData.player_fire_element_magnification = enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_fire_element_magnification;
        playerData.player_wind_element_magnification = enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_wind_element_magnification;
        playerData.player_module_cooltime_reduction = enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_cooltime_reduction;
    }
    public void DroppedModule(Module module, Vector2Int dropped_position)
    {
        List<Vector2Int> module_position = new List<Vector2Int>(module.module_size);
        for(int i = 0; i < module_position.Count; i++)
        {
            module_position[i] += dropped_position;
        }
        bool can_place = true;
        for(int i = 0; i < module_position.Count; i++)
        {
            bool is_this_cell_ok = false;
            for(int j = 0; j < enclosure_grid_list.Count; j++)
            {
                if (module_position[i] == enclosure_grid_list[j].position)
                {
                    // 空いているか、あるいは「移動中の自分自身」が占めているマスならOK
                    bool is_empty = enclosure_grid_list[j].occupy_module_id.Count == 0;
                    Vector2Int module_ids = new Vector2Int(module.this_module_original_id, module.module.module_id);
                    bool is_self = module.is_putting &&
                    enclosure_grid_list[j].occupy_module_id.Count == 1 &&
                    enclosure_grid_list[j].occupy_module_id.Contains(module_ids);
                    if (is_empty || is_self)
                    {
                        is_this_cell_ok = true;
                    }else
                    {
                        Debug.Log("すでにほかのモジュールが存在しています");
                    }
                }
            } 
            if (!is_this_cell_ok)
            {
                can_place = false;
            }
        }
        if(can_place)
        {
            if(module.is_putting)
            {
                RemoveModule(module, module.puting_position, module.module_size);
            }
            AddModule(module, dropped_position, module.module_size);
        }
        module.ModulePlased(can_place, dropped_position);
    }
    public void RotatedModule(Module module, Vector2Int dropped_position)
    {
        List<Vector2Int> module_position = new List<Vector2Int>(module.module_size);
        for(int i = 0; i < module_position.Count; i++)
        {
            module_position[i] += dropped_position;
        }
        bool can_place = true;
        for(int i = 0; i < module_position.Count; i++)
        {
            bool is_this_cell_ok = false;
            for(int j = 0; j < enclosure_grid_list.Count; j++)
            {
                if (module_position[i] == enclosure_grid_list[j].position)
                {
                    // 空いているか、あるいは「移動中の自分自身」が占めているマスならOK
                    bool is_empty = enclosure_grid_list[j].occupy_module_id.Count == 0;
                    Vector2Int module_ids = new Vector2Int(module.this_module_original_id, module.module.module_id);
                    bool is_self = module.is_putting &&
                    enclosure_grid_list[j].occupy_module_id.Count == 1 &&
                    enclosure_grid_list[j].occupy_module_id.Contains(module_ids);
                    if (is_empty || is_self)
                    {
                        is_this_cell_ok = true;
                    }else
                    {
                        Debug.Log("すでにほかのモジュールが存在しています");
                    }
                }
            } 
            if (!is_this_cell_ok)
            {
                can_place = false;
            }
        }
        if(can_place)
        {
            if(module.is_putting)
            {
                RemoveModule(module, module.puting_position, module.module_past_size);
            }
            AddModule(module, dropped_position, module.module_size);
        }
        module.ModulePlased(can_place, dropped_position);
    }
    public void AddModule(Module module, Vector2Int puting_position, List<Vector2Int> size)
    {
        for(int i = 0; i < size.Count; i++)
        {
            Vector2Int add_position = puting_position + size[i];
            for(int j = 0; j < enclosure_grid_list.Count; j++)
            {
                if(enclosure_grid_list[j].position == add_position)
                {
                    Vector2Int module_ids = new Vector2Int(module.this_module_original_id, module.module.module_id);
                    enclosure_grid_list[j].occupy_module_id.Add(module_ids);
                }
            }
        }
    }
    public void RemoveModule(Module module, Vector2Int puting_position, List<Vector2Int> size)
    {
        for(int i = 0; i < size.Count; i++)
        {
            Vector2Int delete_position = puting_position + size[i];
            for(int j = 0; j < enclosure_grid_list.Count; j++)
            {
                if(enclosure_grid_list[j].position == delete_position)
                {
                    Vector2Int module_ids = new Vector2Int(module.this_module_original_id, module.module.module_id);
                    if(enclosure_grid_list[j].occupy_module_id.Contains(module_ids))
                    {
                        enclosure_grid_list[j].occupy_module_id.Remove(module_ids);
                    }else
                    {
                        Debug.Log("元の位置の情報がありません");
                    }
                }
            }
        }
    }
}

[Serializable]public struct enclosure_grid
{
    public Vector2Int position;
    public List<Vector2Int> occupy_module_id;
}