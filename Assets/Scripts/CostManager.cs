using System;
using UnityEngine;

public enum CostType // holds different ability states
{
    Speed,
    Dizziness,
    Vision
}

public class CostManager : MonoBehaviour
{
    public static CostManager Instance { get; private set; }

    [Header("Cost Levels (how many times each has been taken)")]
    public int speedCostLevel = 0;
    public int dizzinessCostLevel = 0;
    public int visionCostLevel = 0;

    public static event Action OnCostChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ApplyCost(CostType type)
    {
        switch (type)
        {
            case CostType.Speed:
                speedCostLevel++;
                break;
            case CostType.Dizziness:
                dizzinessCostLevel++;
                break;
            case CostType.Vision:
                visionCostLevel++;
                break;
        }

        OnCostChanged?.Invoke();
    }
}