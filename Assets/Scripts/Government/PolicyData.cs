using System.Collections.Generic;

public class PolicyData
{
    public string policyName;
    public float cost;
    public string effectDescription;
    public bool isActive;

    public PolicyData(string name, float cost, string effectDescription)
    {
        this.policyName = name;
        this.cost = cost;
        this.effectDescription = effectDescription;
    }
}

public static class PolicyDatabase
{
    public static List<PolicyData> GetAll()
    {
        return new List<PolicyData>
        {
            new PolicyData("Healthcare", 150f, "+0.5 citizen health/sec"),
            new PolicyData("Education", 120f, "+0.3 citizen happiness/sec"),
            new PolicyData("Infrastructure", 200f, "+10% building efficiency"),
            new PolicyData("Environment", 100f, "-25% disaster resource loss"),
        };
    }
}
