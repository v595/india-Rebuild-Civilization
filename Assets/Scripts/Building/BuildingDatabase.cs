using System.Collections.Generic;
using UnityEngine;

public static class BuildingDatabase
{
    public static List<BuildingData> GetAll()
    {
        return new List<BuildingData>
        {
            new BuildingData(BuildingType.House, "House",
                new Dictionary<ResourceType, float> { { ResourceType.Money, 100f }, { ResourceType.Materials, 20f } },
                5f, Color.white,
                consumedType: ResourceType.Food, consumedAmount: 1f),

            new BuildingData(BuildingType.Farm, "Farm",
                new Dictionary<ResourceType, float> { { ResourceType.Money, 80f }, { ResourceType.Materials, 15f } },
                4f, Color.green,
                producedType: ResourceType.Food, producedAmount: 5f),

            new BuildingData(BuildingType.WaterFacility, "Water Facility",
                new Dictionary<ResourceType, float> { { ResourceType.Money, 100f }, { ResourceType.Materials, 25f } },
                5f, Color.blue,
                producedType: ResourceType.Water, producedAmount: 5f),

            new BuildingData(BuildingType.PowerGenerator, "Power Generator",
                new Dictionary<ResourceType, float> { { ResourceType.Money, 150f }, { ResourceType.Materials, 40f } },
                6f, Color.yellow,
                producedType: ResourceType.Electricity, producedAmount: 5f,
                consumedType: ResourceType.Materials, consumedAmount: 0.5f),

            new BuildingData(BuildingType.Hospital, "Hospital",
                new Dictionary<ResourceType, float> { { ResourceType.Money, 200f }, { ResourceType.Materials, 50f } },
                8f, Color.red,
                consumedType: ResourceType.Electricity, consumedAmount: 1f),

            new BuildingData(BuildingType.School, "School",
                new Dictionary<ResourceType, float> { { ResourceType.Money, 150f }, { ResourceType.Materials, 30f } },
                7f, new Color(0.6f, 0f, 0.8f),
                consumedType: ResourceType.Electricity, consumedAmount: 1f),

            new BuildingData(BuildingType.Market, "Market",
                new Dictionary<ResourceType, float> { { ResourceType.Money, 120f }, { ResourceType.Materials, 20f } },
                5f, new Color(1f, 0.6f, 0f),
                producedType: ResourceType.Money, producedAmount: 4f,
                consumedType: ResourceType.Materials, consumedAmount: 0.3f),

            new BuildingData(BuildingType.Factory, "Factory",
                new Dictionary<ResourceType, float> { { ResourceType.Money, 220f }, { ResourceType.Materials, 40f } },
                8f, new Color(0.5f, 0.5f, 0.5f),
                producedType: ResourceType.Materials, producedAmount: 4f,
                consumedType: ResourceType.Electricity, consumedAmount: 2f,
                requiredTech: "Solar Energy"),

            new BuildingData(BuildingType.University, "University",
                new Dictionary<ResourceType, float> { { ResourceType.Money, 300f }, { ResourceType.Materials, 60f } },
                10f, new Color(0.3f, 0f, 0.5f),
                consumedType: ResourceType.Electricity, consumedAmount: 2f,
                requiredTech: "AI Systems"),
        };
    }

    public static BuildingData Get(BuildingType type)
    {
        return GetAll().Find(b => b.type == type);
    }
}
