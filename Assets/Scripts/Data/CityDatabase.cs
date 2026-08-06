using System.Collections.Generic;
using UnityEngine;

public static class CityDatabase
{
    public static List<CityData> GetCities()
    {
        return new List<CityData>
        {
            new CityData("Mumbai", "Coastal Humid", "Flood",
                new List<string> { "Trade", "Fishing" }, new Vector2(-20f, 10f)),

            new CityData("Delhi", "Continental Dry", "Heat Wave",
                new List<string> { "Industry", "Grain" }, new Vector2(0f, 30f)),

            new CityData("Chennai", "Tropical Wet", "Cyclone",
                new List<string> { "Fishing", "Textiles" }, new Vector2(5f, -25f)),

            new CityData("Bengaluru", "Tropical Savanna", "Drought",
                new List<string> { "Technology", "Coffee" }, new Vector2(-5f, -10f)),

            new CityData("Jaipur", "Arid Desert", "Heat Wave",
                new List<string> { "Minerals", "Crafts" }, new Vector2(-15f, 20f)),
        };
    }
}
