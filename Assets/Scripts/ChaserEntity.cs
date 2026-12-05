using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(NavMeshAgent))]
public class ChaserEntity : MonoBehaviour
{
    private Transform player;

    [Header("Speed")]
    [SerializeField] private float baseSpeed = 2f;
    [SerializeField] private float speedPerWin = 0.4f;

    [Header("Timing")]
    [SerializeField] private float graceTime = 5f;
    [SerializeField] private float catchDistance = 1f;

    private NavMeshAgent agent;
    private float graceTimer;
    private bool active = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void OnEnable()
    {
        CostManager.OnCostChanged += UpdateSpeed;
    }

    private void OnDisable()
    {
        CostManager.OnCostChanged -= UpdateSpeed;
    }

    private void Start()
    {
        // find the live player via its PlayerController component instead of
        // a tag - a tag can match more than one object (a leftover spawn
        // marker, a duplicate) and FindGameObjectWithTag just grabs whichever
        // one Unity returns first, which may not be the real moving player
        PlayerController controller = FindObjectOfType<PlayerController>();
        if (controller != null)
        {
            player = controller.transform;
        }
        else
        {
            Debug.LogWarning("[ChaserEntity] No PlayerController found in this scene.");
        }

        graceTimer = graceTime;
        UpdateSpeed();
    }

    private void UpdateSpeed()
    {
        if (CostManager.Instance == null) return;

        int totalWins = CostManager.Instance.speedCostLevel
                       + CostManager.Instance.dizzinessCostLevel
                       + CostManager.Instance.visionCostLevel;

        agent.speed = baseSpeed + totalWins * speedPerWin;
    }

    private void Update()
    {
        if (player == null) return;

        if (!active)
        {
            graceTimer -= Time.deltaTime;
            if (graceTimer <= 0f) active = true;
            return;
        }

        if (!agent.isOnNavMesh) return; // not placed on a baked NavMesh - avoid error spam

        agent.SetDestination(player.position);

        if (Vector3.Distance(transform.position, player.position) <= catchDistance)
        {
            LoseStage();
        }
    }

    private void LoseStage()
    {
        // back to Stage1 always, not the current stage - CostManager
        // persists on its own, so every permanent cost already paid
        // stays exactly as it was
        SceneManager.LoadScene("Stage1");
    }
}
