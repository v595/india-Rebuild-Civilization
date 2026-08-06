using UnityEngine;

public class CityMarker : MonoBehaviour
{
    public CityData Data { get; private set; }

    public void Setup(CityData data)
    {
        Data = data;
        gameObject.name = "City_" + data.cityName;
    }
}
