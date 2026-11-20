using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float flankSpeed = 3.5f;
    [SerializeField] private float evasiveSpeed = 4f;
    [SerializeField] private float rotationSpeed = 8f;
    [SerializeField] private float stoppingDistance = 1.5f;

    [Header("Tactical Movement")]
    [SerializeField] private float flankDistance = 2.5f;
    [SerializeField] private float desiredDistance = 3.5f;
    [SerializeField] private float distanceTolerance = 0.5f;
    [SerializeField] private float retreatDistance = 3.5f;

    private CharacterController controller;
    private EnemyDecisionController decisionController;
    private PlayerBehaviourTracker playerTracker;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        decisionController = GetComponent<EnemyDecisionController>();

        if(player != null)
        {
            playerTracker = player.GetComponent<PlayerBehaviourTracker>();
        }
    }

    void Update()
    {
        if (player == null || decisionController == null)
        {
            return;
        }

        if (decisionController.CurrentEnemyState != "Alert")
        {
            return;
        }

        switch(decisionController.CurrentTacticalDecision)
        {
            case "DirectChase":
                MoveTowardsPlayer(player.position, moveSpeed);
                break;

            case "Flank":
                MoveTowardsPlayer(GetFlankPosition(), flankSpeed);
                break;

            case "KeepDistance":
                MaintainDistance();
                break;

            case "Retreat":
                RetreatFromPlayer();
                break;
        }
    }

    private Vector3 GetFlankPosition()
    {
        Vector3 playerDirection = player.forward;

        if(playerTracker != null && playerTracker.RecentDirection != Vector3.zero)
        {
            playerDirection = playerTracker.RecentDirection;
        }

        playerDirection.y = 0f;
        playerDirection.Normalize();

        if(playerDirection == Vector3.zero)
        {
            playerDirection = player.forward;
        }

        Vector3 lateralDirection = Vector3.Cross(Vector3.up, playerDirection).normalized;

        Vector3 enemyOffset = transform.position - player.position;
        enemyOffset.y = 0f;

        if(Vector3.Dot(enemyOffset, lateralDirection) < 0f)
        {
            lateralDirection = -lateralDirection;
        }

        Vector3 flankPosition = player.position + lateralDirection * flankDistance + playerDirection * 1.5f;

        return flankPosition;
    }

    private void MaintainDistance()
    {
        Vector3 awayDirection = transform.position - player.position;
        awayDirection.y = 0f;

        float distance = awayDirection.magnitude;

        if(distance <= 0.001f)
        {
            return;
        }

        awayDirection.Normalize();

        Vector3 movementDirection;

        if(distance < desiredDistance - distanceTolerance)
        {
            movementDirection = awayDirection;
        }
        else if(distance > desiredDistance + distanceTolerance)
        {
            movementDirection = -awayDirection;
        }
        else
        {
            // Move laterally while maintaining the desired distance
            movementDirection = Vector3.Cross(Vector3.up, awayDirection).normalized;
        }

        MoveInDirection(movementDirection, evasiveSpeed);
    }

    private void RetreatFromPlayer()
    {
        Vector3 awayDirection = transform.position - player.position;
        awayDirection.y = 0f;

        float distance = awayDirection.magnitude;

        if(distance >= retreatDistance || distance <= 0.001f)
        {
            return;
        }

        MoveInDirection(awayDirection.normalized, evasiveSpeed);
    }

    private void MoveTowardsPlayer(Vector3 targetPosition, float speed)
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= stoppingDistance)
        {
            return;
        }

        MoveInDirection(direction.normalized, speed);
    }

    private void MoveInDirection(Vector3 direction, float speed)
    {
        if(direction == Vector3.zero)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        controller.Move(direction * speed * Time.deltaTime);
    }
}
