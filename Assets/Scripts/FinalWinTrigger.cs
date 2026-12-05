using UnityEngine;
using TMPro;

public class FinalWinTrigger : MonoBehaviour
{
    [SerializeField] private CostType costType;
    [SerializeField] private TextMeshProUGUI winText; // "You Win!" UI, hidden by default
    [SerializeField] private PlayerController playerController;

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

        if (winText != null) winText.gameObject.SetActive(true);
        if (playerController != null) playerController.enabled = false;
    }
}
