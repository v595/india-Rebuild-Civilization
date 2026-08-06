using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CityData
{
    public string cityName;
    public string climate;
    public string disasterType;
    public List<string> resources;
    public Vector2 mapPosition;

    public CityData(string name, string climate, string disasterType, List<string> resources, Vector2 mapPosition)
    {
        this.cityName = name;
        this.climate = climate;
        this.disasterType = disasterType;
        this.resources = resources;
        this.mapPosition = mapPosition;
    }
}
