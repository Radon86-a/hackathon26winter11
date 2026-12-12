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
    public int hp;
    public float critical_rete;
    public float critical_magnification;
    public string element;
    public float fire_element_magnification;
    public float water_element_magnification;
    public float wind_element_magnification;
    public float enclosure_cooltime_reduction;
    public List<Vector2> positions; 
}