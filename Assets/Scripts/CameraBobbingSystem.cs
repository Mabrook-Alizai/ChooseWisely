using UnityEngine;

public class CameraBobbingSystem : MonoBehaviour
{
    [SerializeField] PlayerController playerController;

    [Header("BobbingParameters")]
    [Range(1f, 10f)]
    [SerializeField] private float noiseSpeed = 4f;
    [Range(1f, 100f)]
    [SerializeField] private float smooth = 10f;
    [SerializeField] private float cameraReturnSmooth = 5f;
    private float timer;

    [Header("ProfilesForBobbing")]
    [SerializeField] private BobbingProfile walkProfile;
    [SerializeField] private BobbingProfile sprintProfile;

    [Header("Dizziness Sway (small and bounded, not cumulative)")]
    [SerializeField] private float swayDegreesPerLevel = 2f;
    [SerializeField] private float swaySpeed = 1.2f;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.localPosition;
    }

    private void Update()
    {
        // computed fresh every frame from Time.time directly - this can
        // never accumulate or run away, it just oscillates back and forth
        int dizziness = CostManager.Instance != null ? CostManager.Instance.dizzinessCostLevel : 0;
        float swayZ = dizziness > 0 ? Mathf.Sin(Time.time * swaySpeed) * dizziness * swayDegreesPerLevel : 0f;

        if (playerController.IsSprinting()) ApplyBob(sprintProfile, swayZ);
        else if (playerController.IsMoving()) ApplyBob(walkProfile, swayZ);
        else ApplyIdle(swayZ);
    }

    private void ApplyBob(BobbingProfile profile, float swayZ)
    {
        timer += Time.deltaTime;
        Vector3 offset = CameraBobbingUtility.CalculatedBobbingResult(timer, profile, noiseSpeed);

        Vector3 tiltAngle = new Vector3(0f, 0f, offset.z + swayZ);
        offset.z = 0f;

        Vector3 newPos = startPos + offset;
        transform.localPosition = Vector3.Lerp(transform.localPosition, newPos, smooth * Time.deltaTime);

        Quaternion newAngle = Quaternion.Euler(tiltAngle);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, newAngle, smooth * Time.deltaTime);
    }

    private void ApplyIdle(float swayZ)
    {
        if (transform.localPosition != startPos)
        {
            transform.localPosition = Vector3.Slerp(transform.localPosition, startPos, cameraReturnSmooth * Time.deltaTime);
        }

        Quaternion newAngle = Quaternion.Euler(0f, 0f, swayZ);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, newAngle, cameraReturnSmooth * Time.deltaTime);
    }
}
