using UnityEngine;

public class ChaserAudio : MonoBehaviour
{
    [SerializeField] private AudioSource jumpscareSource; // 2D, one-shot, plays once
    [SerializeField] private float jumpscareRadius = 6f;

    private Transform player;
    private bool jumpscarePlayed = false;

    private void Start()
    {
        PlayerController controller = FindObjectOfType<PlayerController>();
        if (controller != null) player = controller.transform;
    }

    private void Update()
    {
        if (player == null || jumpscarePlayed) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= jumpscareRadius)
        {
            jumpscarePlayed = true;
            if (jumpscareSource != null) jumpscareSource.Play();
        }
    }
}
