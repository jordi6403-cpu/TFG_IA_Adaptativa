using UnityEngine;

public class EnemyDetector : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 5f;

    private bool playerDetected;
    private float playerDistance;

    private PlayerBehaviourTracker playerTracker;

    public bool PlayerDetected => playerDetected;
    public float PlayerDistance => playerDistance;
    public Vector3 PlayerPosition => player.position;

    public float PlayerTotalDistance => playerTracker.TotalDistance;
    public float PlayerMovementTime => playerTracker.MovementTime;
    public int PlayerDirectionChanges => playerTracker.DirectionChanges;
    public int PlayerJumpCount => playerTracker.JumpCount;
    public float PlayerAirborneTime => playerTracker.AirborneTime;

    void Start()
    {
        playerTracker = player.GetComponent<PlayerBehaviourTracker>();
    }

    void Update()
    {
        playerDistance = Vector3.Distance(transform.position, player.position);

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
