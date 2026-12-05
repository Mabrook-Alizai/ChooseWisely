using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Input Actions And Character Controller")]
    private PlayerInputActions playerInputActions;
    private Vector2 movement2D;
    private CharacterController controller;

    [Header("Movement Parameters")]
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float sprintSpeed = 5f;

    [Header("Grounding")]
    [SerializeField] private float gravity = -9.8f;
    private float verticalVelocity = 0f;

    [Header("Cost Scaling")]
    [SerializeField] private float speedReductionPerLevel = 0.5f;
    [SerializeField] private float minWalkSpeed = 1.2f;
    [SerializeField] private float minSprintSpeed = 2f;

    private float currentWalkSpeed;
    private float currentSprintSpeed;

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();
    }

    private void OnEnable()
    {
        CostManager.OnCostChanged += ApplySpeedCost;
    }

    private void OnDisable()
    {
        CostManager.OnCostChanged -= ApplySpeedCost;
    }

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        ApplySpeedCost();
    }

    private void Update()
    {
        GroundMovement();
    }

    private void ApplySpeedCost()
    {
        int level = CostManager.Instance != null ? CostManager.Instance.speedCostLevel : 0;
        float reduction = level * speedReductionPerLevel;

        currentWalkSpeed = Mathf.Max(walkSpeed - reduction, minWalkSpeed);
        currentSprintSpeed = Mathf.Max(sprintSpeed - reduction, minSprintSpeed);
    }

    private void GroundMovement()
    {
        movement2D = playerInputActions.Player.Move.ReadValue<Vector2>();
        movement2D = movement2D.normalized;

        Vector3 moveDir = transform.right * movement2D.x + transform.forward * movement2D.y;

        float currentSpeed = IsSprinting() ? currentSprintSpeed : currentWalkSpeed;
        Vector3 finalMovement = moveDir * currentSpeed;

        // keep the character stuck to the floor so CharacterController's
        // isGrounded stays reliable (needed even with no jump)
        if (controller.isGrounded && verticalVelocity <= 0)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        finalMovement.y = verticalVelocity;

        controller.Move(finalMovement * Time.deltaTime);
    }

    public bool IsMoving()
    {
        return movement2D != Vector2.zero;
    }

    public bool IsSprinting()
    {
        return IsMoving() && playerInputActions.Player.Sprint.IsPressed() && movement2D.y >= 0;
    }
}
