using System.Collections.Generic;

public class TechData
{
    public string techName;
    public int tier;
    public float cost;
    public string effectDescription;
    public bool isUnlocked;

    public TechData(string name, int tier, float cost, string effectDescription)
    {
        this.techName = name;
        this.tier = tier;
        this.cost = cost;
        this.effectDescription = effectDescription;
    }
}

public static class TechDatabase
{
    public static List<TechData> GetAll()
    {
        return new List<TechData>
        {
            new TechData("Better Farming", 1, 100f, "+20% Farm output"),
            new TechData("Water Purification", 1, 100f, "+20% Water Facility output"),

            new TechData("Solar Energy", 2, 200f, "+20% Power Generator output"),
            new TechData("Better Hospitals", 2, 200f, "+0.5 citizen health/sec"),

            new TechData("AI Systems", 3, 350f, "+10% all building efficiency"),
            new TechData("Smart Cities", 3, 350f, "-20% disaster damage"),
        };
    }
}
