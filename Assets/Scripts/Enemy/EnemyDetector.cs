using UnityEngine;

public class EnemyDetector : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float closeDistanceThreshold = 2.5f;
    [SerializeField] private float maxClosePressureTime = 3f;

    private bool playerDetected;
    private float playerDistance;
    private float previousDistance;

    private float approachSpeed;
    private float closePressureTime;

    private PlayerBehaviourTracker playerTracker;

    public bool PlayerDetected => playerDetected;
    public float PlayerDistance => playerDistance;
    public Vector3 PlayerPosition => player.position;

    public float ApproachSpeed => approachSpeed;
    public float ClosePressureTime => closePressureTime;

    public float DetectionRange => detectionRange;
    public float CloseDistanceThreshold => closeDistanceThreshold;

    void Start()
    {
        playerTracker = player.GetComponent<PlayerBehaviourTracker>();

        playerDistance = Vector3.Distance(transform.position, player.position);
        previousDistance = playerDistance;
    }

    void Update()
    {
        playerDistance = Vector3.Distance(transform.position, player.position);

        // Calculate how quickly the player is approaching
        float deltaTime = Time.deltaTime;

        if(deltaTime > 0f)
        {
            approachSpeed = Mathf.Max(0f, (previousDistance - playerDistance) / deltaTime);
        }

        previousDistance = playerDistance;

        // Track how long the player remains close to the enemy
        if(playerDistance <= closeDistanceThreshold)
        {
            closePressureTime = Mathf.Min(closePressureTime + deltaTime, maxClosePressureTime);
        }
        else
        {
            closePressureTime = Mathf.Max(0f, closePressureTime - deltaTime);
        }

        // Detect player
        bool isPlayerInRange;

        if (playerDistance <= detectionRange)
        {
            isPlayerInRange = true;
        }
        else
        {
            isPlayerInRange = false;
        }

        if(isPlayerInRange && !playerDetected)
        {
            playerDetected = true;
            Debug.Log("Player detected");
        }
        else if(!isPlayerInRange && playerDetected)
        {
            playerDetected = false;
            Debug.Log("Player lost");
        }
    }

    public PlayerBehaviourData GetPlayerBehaviourData()
    {
        return playerTracker.GetBehaviourData();
    }
}
