using System.Collections.Generic;
using UnityEngine;

public class BuildingData
{
    public BuildingType type;
    public string displayName;
    public Dictionary<ResourceType, float> cost;
    public float buildTimeSeconds;
    public Color color;

    public ResourceType? producedType;
    public float producedAmount;
    public ResourceType? consumedType;
    public float consumedAmount;
    public string requiredTech;

    public BuildingData(BuildingType type, string displayName, Dictionary<ResourceType, float> cost,
        float buildTimeSeconds, Color color,
        ResourceType? producedType = null, float producedAmount = 0f,
        ResourceType? consumedType = null, float consumedAmount = 0f,
        string requiredTech = null)
    {
        this.requiredTech = requiredTech;
        this.type = type;
        this.displayName = displayName;
        this.cost = cost;
        this.buildTimeSeconds = buildTimeSeconds;
        this.color = color;
        this.producedType = producedType;
        this.producedAmount = producedAmount;
        this.consumedType = consumedType;
        this.consumedAmount = consumedAmount;
    }
}
