using UnityEngine;
using System.Collections.Generic;

public class PlayerBehaviourTracker : MonoBehaviour
{
    [System.Serializable]
    public class PositionSample
    {
        public float timestamp;
        public Vector3 position;
    }

    [SerializeField] private float sampleInterval = 0.5f;

    private float totalDistance;
    private float movementTime;
    private int directionChanges;
    private int jumpCount;
    private float airborneTime;
    private bool wasGrounded;

    private Vector3 lastPosition;
    private Vector3 lastSamplePosition;
    private CharacterController controller;

    [Header("Direction Tracking")]
    [SerializeField] private float directionSampleInterval = 0.15f;
    [SerializeField] private float minDirectionChangeAngle = 60f;
    [SerializeField] private float minDirectionSampleDistance = 0.05f;
    [SerializeField] private float maxCandidateAngle = 30f;

    private Vector3 referenceDirection;
    private Vector3 candidateDirection;
    private int candidateSamples;

    private const int requiredDirectionSamples = 2;

    private float directionTimer;
    private float positionTimer;

    private List<PositionSample> positionSamples = new List<PositionSample>();

    [Header("Recent Movement")]
    [SerializeField] private float recentMovementSampleInterval = 0.25f;
    [SerializeField] private float recentMovementDuration = 1f;
    [SerializeField] private float movementThreshold = 0.1f;

    private float recentMovementTimer;
    private List<PositionSample> recentPositionSamples = new List<PositionSample>();

    private float recentSpeed;
    private Vector3 recentDirection;

    [Header("Recent Direction Changes")]
    [SerializeField] private float recentDirectionDuration = 3f;

    private int recentDirectionChanges;
    private List<float> recentDirectionChangeTimes = new List<float>();

    public float TotalDistance => totalDistance;
    public float MovementTime => movementTime;
    public int DirectionChanges => directionChanges;
    public int RecentDirectionChanges => recentDirectionChanges;
    public int JumpCount => jumpCount;
    public float AirborneTime => airborneTime;
    public IReadOnlyList<PositionSample> PositionSamples => positionSamples;

    public float RecentSpeed => recentSpeed;
    public Vector3 RecentDirection => recentDirection;
    public bool IsMoving => recentSpeed >= movementThreshold;

    void Awake()
    {
        lastPosition = transform.position;
        lastSamplePosition = transform.position; 

        controller = GetComponent<CharacterController>();
        wasGrounded = controller.isGrounded;
    }

    void Update()
    {
        float deltaTime = Time.deltaTime;

        // Calculate horizontal displacement
        Vector3 displacement = transform.position - lastPosition;
        displacement.y = 0f;

        float distance = displacement.magnitude;

        if (distance > 0.001f)
        {
            totalDistance += distance;
            movementTime += deltaTime;
        }

        lastPosition = transform.position;

        // Check movement direction
        directionTimer += deltaTime;

        if(directionTimer >= directionSampleInterval)
        {
            Vector3 movement = transform.position - lastSamplePosition;
            movement.y = 0f;

            if(movement.magnitude >= minDirectionSampleDistance)
            {
                CheckMovementDirection(movement.normalized);
            }
            else
            {
                candidateSamples = 0;
            }

            lastSamplePosition = transform.position;
            directionTimer = 0f;
        }

        // Update recent direction changes
        UpdateRecentDirectionChanges();

        // Record player position
        positionTimer += deltaTime;

        if(positionTimer >= sampleInterval)
        {
            PositionSample sample = new PositionSample();
            sample.timestamp = Time.time;
            sample.position = transform.position;

            positionSamples.Add(sample);
            positionTimer = 0f;
        }

        // Update recent movement information
        recentMovementTimer += deltaTime;

        if(recentMovementTimer >= recentMovementSampleInterval)
        {
            UpdateRecentMovement();
            recentMovementTimer = 0f;
        }
        
        // Track player jumps
        bool isGrounded = controller.isGrounded;

        if(wasGrounded && !isGrounded)
        {
            jumpCount++;
        }

        if(!isGrounded)
        {
            airborneTime += deltaTime;
        }

        wasGrounded = isGrounded;
    }

    private void UpdateRecentMovement()
    {
        PositionSample sample = new PositionSample();
        sample.timestamp = Time.time;
        sample.position = transform.position;

        recentPositionSamples.Add(sample);

        // Remove old position samples
        while(recentPositionSamples.Count > 0 && Time.time - recentPositionSamples[0].timestamp > recentMovementDuration)
        {
            recentPositionSamples.RemoveAt(0);
        }

        if(recentPositionSamples.Count < 2)
        {
            recentSpeed = 0f;
            recentDirection = Vector3.zero;
            return;
        }

        PositionSample first = recentPositionSamples[0];
        PositionSample latest = recentPositionSamples[recentPositionSamples.Count - 1];

        float elapsedTime = latest.timestamp - first.timestamp;

        if(elapsedTime <= 0f)
        {
            return;
        }

        Vector3 displacement = latest.position - first.position;
        displacement.y = 0f;

        float pathLength = 0f;

        for (int i = 1; i < recentPositionSamples.Count; i++)
        {
            Vector3 step = recentPositionSamples[i].position - recentPositionSamples[i - 1].position;
            step.y = 0f;
            pathLength += step.magnitude;
        }

        recentSpeed = pathLength / elapsedTime;
        recentDirection = displacement.normalized;
    }

    private void UpdateRecentDirectionChanges()
    {
        while(recentDirectionChangeTimes.Count > 0 && Time.time - recentDirectionChangeTimes[0] > recentDirectionDuration)
        {
            recentDirectionChangeTimes.RemoveAt(0);
        }

        recentDirectionChanges = recentDirectionChangeTimes.Count;
    }

    private void CheckMovementDirection(Vector3 currentDirection)
    {
        // Set the first direction
        if(referenceDirection == Vector3.zero)
        {
            referenceDirection = currentDirection;
            return;
        }

        float angle = Vector3.Angle(referenceDirection, currentDirection);

        // Ignore small direction changes
        if(angle < minDirectionChangeAngle)
        {
            candidateSamples = 0;
            return;
        }

        // Check if the new direction is consistent
        if(candidateSamples == 0 || Vector3.Angle(candidateDirection, currentDirection) > maxCandidateAngle)
        {
            candidateDirection = currentDirection;
            candidateSamples = 1;
            return;
        }

        candidateDirection = (candidateDirection + currentDirection).normalized;
        candidateSamples++;

        // Confirm the change after two consistent samples
        if(candidateSamples >= requiredDirectionSamples)
        {
            directionChanges++;
            recentDirectionChangeTimes.Add(Time.time);

            referenceDirection = candidateDirection;
            candidateSamples = 0;
        }
    }

    public PlayerBehaviourData GetBehaviourData()
    {
        return new PlayerBehaviourData(totalDistance, movementTime, directionChanges, recentDirectionChanges, jumpCount, airborneTime, positionSamples.Count, recentSpeed, recentDirection, IsMoving);
    }

    private void OnDisable()
    {
        Debug.Log("PLAYER BEHAVIOUR REPORT");
        Debug.Log($"Total distance: {totalDistance:F2} units");
        Debug.Log($"Movement time: {movementTime:F2} seconds");
        Debug.Log($"Direction changes: {directionChanges}");
        Debug.Log($"Position samples: {positionSamples.Count}");
        Debug.Log($"Jump count: {jumpCount}");
        Debug.Log($"Airborne time: {airborneTime:F2} seconds");
        Debug.Log($"Recent speed: {recentSpeed:F2}");
        Debug.Log($"Recent direction: {recentDirection}");
    }
}