using UnityEngine;

public class CostCheckpoint : MonoBehaviour
{
    [SerializeField] private CostType costType;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        if (CostManager.Instance != null)
        {
            CostManager.Instance.ApplyCost(costType);
        }

        gameObject.SetActive(false);
        // no scene load here - this is a mid-stage choice, not a stage exit
        // the player just keeps walking through
    }
}