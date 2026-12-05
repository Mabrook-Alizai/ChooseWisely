using UnityEngine;
using TMPro;
using System.Collections;

public class GameStartCountdown : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private float stepDuration = 1f;

    private void Start()
    {
        playerController.enabled = false;
        StartCoroutine(RunCountdown());
    }

    private IEnumerator RunCountdown()
    {
        string[] steps = { "3", "2", "1", "GO!" };

        foreach (string step in steps)
        {
            countdownText.text = step;
            yield return new WaitForSeconds(stepDuration);
        }

        countdownText.gameObject.SetActive(false);
        playerController.enabled = true;
    }
}
