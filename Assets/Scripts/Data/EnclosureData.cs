using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnclosureData", menuName = "Scriptable Objects/EnclosureData")]
public class EnclosureData : ScriptableObject
{
    public Enclosure[] Enclosures;
}

[Serializable]public struct Enclosure
{
    public string enclosure_name;
    public Sprite enclosure_image;
    public int enclosure_hp;
    public int enclosure_attack;
    public float enclosure_critical_rate;
    public float enclosure_critical_magnification;
    public ElementType enclosure_element;
    public float enclosure_fire_element_magnification;
    public float enclosure_water_element_magnification;
    public float enclosure_wind_element_magnification;
    public float enclosure_cooltime_reduction;
    public List<Vector2Int> positions; 
}