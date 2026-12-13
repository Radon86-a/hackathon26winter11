using System;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using UnityEngine;

[Serializable]public class EnclosureManager
{
    public event Action<Vector2> generate_enclosure_grid;
    public event Action delete_grid;
    public List<enclosure_grid> enclosure_grid_list;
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
            for(int i = 0; i < enclosure_position.Count; i++)
            {
                generate_enclosure_grid?.Invoke(enclosure_position[i]);
            }
        }
        Debug.Log("筐体が正常に生成されました");
    }
    public void DeleteAllEnclosureGrid()
    {
        delete_grid?.Invoke();
    }
    public void ChangeEnclosure(List<Vector2> enclosure_size)
    {
        DeleteAllEnclosureGrid();
        GenerateEnclosure(enclosure_size);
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
                if(module_position[i] == enclosure_grid_list[j].potition && enclosure_grid_list[j].occupy_module == null)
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
    public Vector2 potition;
    public List<string> occupy_module;
}