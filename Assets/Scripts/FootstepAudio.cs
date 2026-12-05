using UnityEngine;

public class FootstepAudio : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private AudioSource footstepSource; // loop on, play on awake off
    [SerializeField] private float sprintPitch = 1.3f;
    [SerializeField] private float walkPitch = 1f;

    private void Update()
    {
        bool shouldPlay = playerController.IsMoving();

        if (shouldPlay && !footstepSource.isPlaying)
        {
            footstepSource.Play();
        }
        else if (!shouldPlay && footstepSource.isPlaying)
        {
            footstepSource.Stop();
        }

        footstepSource.pitch = playerController.IsSprinting() ? sprintPitch : walkPitch;
    }
}
