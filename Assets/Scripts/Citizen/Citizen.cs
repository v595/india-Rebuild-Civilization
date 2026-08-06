using UnityEngine;

public class Citizen : MonoBehaviour
{
    public CitizenData Data { get; private set; }
    public Vector3 HomePosition => homePosition;

    private Vector3 homePosition;
    private Vector3 wanderTarget;
    private float moveSpeed = 2f;
    private float wanderRadius = 8f;
    private float hungerTickTimer = 0f;

    public void Setup(CitizenData data, Vector3 home)
    {
        Data = data;
        homePosition = home;
        gameObject.name = "Citizen_" + data.citizenName;
        PickNewWanderTarget();
    }

    void Update()
    {
        Wander();
        UpdateNeeds();
    }

    void Wander()
    {
        transform.position = Vector3.MoveTowards(transform.position, wanderTarget, moveSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, wanderTarget) < 0.5f)
        {
            PickNewWanderTarget();
        }
    }

    void PickNewWanderTarget()
    {
        Vector2 offset = Random.insideUnitCircle * wanderRadius;
        wanderTarget = homePosition + new Vector3(offset.x, 0f, offset.y);
    }

    void UpdateNeeds()
    {
        hungerTickTimer += Time.deltaTime;
        if (hungerTickTimer < 1f) return;
        hungerTickTimer = 0f;

        bool fed = EconomyManager.Instance != null && EconomyManager.Instance.Get(ResourceType.Food) > 0f;
        if (fed)
        {
            EconomyManager.Instance.Add(ResourceType.Food, -0.2f);
            Data.hunger = Mathf.Clamp(Data.hunger - 2f, 0f, 100f);
        }
        else
        {
            Data.hunger = Mathf.Clamp(Data.hunger + 4f, 0f, 100f);
        }

        if (Data.hunger > 70f)
        {
            Data.health = Mathf.Clamp(Data.health - 1f, 0f, 100f);
            Data.happiness = Mathf.Clamp(Data.happiness - 1f, 0f, 100f);
        }
    }
}
