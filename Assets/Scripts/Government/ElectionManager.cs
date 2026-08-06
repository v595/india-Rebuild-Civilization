using System.Collections.Generic;
using UnityEngine;

public class ElectionManager : MonoBehaviour
{
    public static ElectionManager Instance { get; private set; }

    public float electionIntervalSeconds = 180f;
    public float ApprovalRating { get; private set; } = 100f;
    public string LastWinner { get; private set; } = "You (Mayor)";
    public string Role { get; private set; } = "Mayor";

    private float electionTimer;
    private List<PolicyData> policies;
    private bool showPanel;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        policies = PolicyDatabase.GetAll();
    }

    void Update()
    {
        UpdateApproval();
        ApplyActivePolicyEffects();

        electionTimer += Time.deltaTime;
        if (electionTimer >= electionIntervalSeconds)
        {
            electionTimer = 0f;
            RunElection();
        }

        if (Input.GetKeyDown(KeyCode.G)) showPanel = !showPanel;
    }

    void UpdateApproval()
    {
        if (CitizenSpawner.Instance == null || CitizenSpawner.Instance.AllCitizens.Count == 0) return;

        float total = 0f;
        int count = 0;
        foreach (Citizen c in CitizenSpawner.Instance.AllCitizens)
        {
            if (c == null) continue;
            total += c.Data.happiness;
            count++;
        }
        if (count > 0) ApprovalRating = total / count;
    }

    void ApplyActivePolicyEffects()
    {
        foreach (PolicyData p in policies)
        {
            if (!p.isActive) continue;

            if (p.policyName == "Healthcare" && CitizenSpawner.Instance != null)
            {
                foreach (Citizen c in CitizenSpawner.Instance.AllCitizens)
                {
                    if (c == null) continue;
                    c.Data.health = Mathf.Clamp(c.Data.health + 0.5f * Time.deltaTime, 0f, 100f);
                }
            }
            else if (p.policyName == "Education" && CitizenSpawner.Instance != null)
            {
                foreach (Citizen c in CitizenSpawner.Instance.AllCitizens)
                {
                    if (c == null) continue;
                    c.Data.happiness = Mathf.Clamp(c.Data.happiness + 0.3f * Time.deltaTime, 0f, 100f);
                }
            }
        }
    }

    public bool IsPolicyActive(string name)
    {
        return policies.Exists(p => p.policyName == name && p.isActive);
    }

    void TryTogglePolicy(PolicyData p)
    {
        if (p.isActive)
        {
            p.isActive = false;
            return;
        }

        var cost = new Dictionary<ResourceType, float> { { ResourceType.Money, p.cost } };
        if (EconomyManager.Instance.CanAfford(cost))
        {
            EconomyManager.Instance.Spend(cost);
            p.isActive = true;
        }
    }

    void RunElection()
    {
        LastWinner = ApprovalRating >= 50f ? "You (Mayor)" : "Opposition Candidate";
        AudioManager.Instance?.PlayElectionChime();
    }

    void OnGUI()
    {
        float x = 10f, y = 70f;
        GUI.Box(new Rect(x, y, 220f, 30f), $"Approval: {ApprovalRating:F0}%  (G: Government)");

        if (!showPanel) return;

        float w = 320f, h = 260f;
        GUI.Box(new Rect(x, y + 35f, w, h), "");
        GUI.Label(new Rect(x + 10f, y + 40f, w - 20f, 20f), $"Role: {Role}");
        GUI.Label(new Rect(x + 10f, y + 60f, w - 20f, 20f), $"Next election in: {electionIntervalSeconds - electionTimer:F0}s");
        GUI.Label(new Rect(x + 10f, y + 80f, w - 20f, 20f), $"Last result: {LastWinner}");

        float py = y + 110f;
        foreach (PolicyData p in policies)
        {
            string label = $"{p.policyName} ({(p.isActive ? "ON" : "OFF")}) - {p.cost}g - {p.effectDescription}";
            if (GUI.Button(new Rect(x + 10f, py, w - 20f, 30f), label))
            {
                TryTogglePolicy(p);
            }
            py += 35f;
        }
    }
}
