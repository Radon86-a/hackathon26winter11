using System;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using UnityEngine;

[Serializable]public class EnclosureManager
{
    public event Action<Vector2> generate_encloosure_grid;
    public event Action delete_grid;
    public void GenerateEnclosure(List<Vector2> enclosure_position)
    {
        if(enclosure_position.Count == 0)
        {
            Debug.Log("筐体に大きさがありません");
            return;
        }
        
        if(generate_encloosure_grid?.GetInvocationList().Length == 0)
        {
            Debug.Log("筐体生成コードが登録されていないため生成できません");
            return;
        }
        else
        {
            for(int i = 0; i < enclosure_position.Count; i++)
            {
                generate_encloosure_grid?.Invoke(enclosure_position[i]);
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
    public void DroppedModule(int module_id, Vector2 position)
    {}
}
