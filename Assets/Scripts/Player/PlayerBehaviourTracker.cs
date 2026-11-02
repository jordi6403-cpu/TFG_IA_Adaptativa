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

    public float TotalDistance => totalDistance;
    public float MovementTime => movementTime;
    public int DirectionChanges => directionChanges;
    public int JumpCount => jumpCount;
    public float AirborneTime => airborneTime;
    public IReadOnlyList<PositionSample> PositionSamples => positionSamples;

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
            referenceDirection = candidateDirection;
            candidateSamples = 0;
        }
    }

    public PlayerBehaviourData GetBehaviourData()
    {
        return new PlayerBehaviourData(totalDistance, movementTime, directionChanges, jumpCount, airborneTime, positionSamples.Count);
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
    }
}
