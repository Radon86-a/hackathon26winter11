using System;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using UnityEngine;

[Serializable]public class EnclosureManager
{
    public event Action delete_grid;
    public void GenerateEnclosure(List<Vector2> enclosure)
    {
        for(int i = 0; i < enclosure.Count; i++)
        {
            EnclosureGridManager.GenerateEnclosureGrid(enclosure[i]);
        }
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
