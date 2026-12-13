using System;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using UnityEngine;

public class EnclsureManager
{
    public event Action delete_grid;
    public void GenerateEnclosure(List<Vector2> Enclosure)
    {
        for(int i = 0; i < Enclosure.Count; i++)
        {
            EnclosureGridManager.GenerateEnclosureGrid(Enclosure[i]);
        }
    }
    public void DeleteAllEnclosureGrid()
    {
        delete_grid?.Invoke();
    }
}
