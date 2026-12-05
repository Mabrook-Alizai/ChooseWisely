using UnityEngine;
using UnityEngine.SceneManagement;

public class WinTrigger : MonoBehaviour
{
    [SerializeField] private CostType costType;
    [SerializeField] private string nextSceneName;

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

        SceneManager.LoadScene(nextSceneName);
    }
}