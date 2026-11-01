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
    private Vector3 lastInputDirection;
    private Vector3 pendingDirection;
    private float directionChangeTimer;

    [SerializeField] private float directionStabilityTime = 0.15f;
    [SerializeField] private float minDirectionChangeAngle = 60f;

    private float sampleTimer;

    private CharacterController controller;
    private List<PositionSample> positionSamples = new List<PositionSample>();

    public float TotalDistance => totalDistance;
    public float MovementTime => movementTime;
    public int DirectionChanges => directionChanges;
    public int JumpCount => jumpCount;
    public float AirborneTime => airborneTime;
    public IReadOnlyList<PositionSample> PositionSamples => positionSamples;

    void Start()
    {
        lastPosition = transform.position;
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

        // Detect direction changes
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 currentInputDirection = new Vector3(horizontal, 0f, vertical).normalized;

        if (currentInputDirection != Vector3.zero)
        {
            if (pendingDirection == Vector3.zero || Vector3.Dot(pendingDirection, currentInputDirection) < 0.999f)
            {
                pendingDirection = currentInputDirection;
                directionChangeTimer = 0f;
            }
            else
            {
                directionChangeTimer += deltaTime;

                if(directionChangeTimer >= directionStabilityTime)
                {
                    if (lastInputDirection != Vector3.zero && Vector3.Dot(lastInputDirection, pendingDirection) < Mathf.Cos(minDirectionChangeAngle * Mathf.Deg2Rad))
                    {
                        directionChanges++;
                    }

                    lastInputDirection = pendingDirection;
                    directionChangeTimer = 0f;
                }
            }
        }
        else
        {
            pendingDirection = Vector3.zero;
            directionChangeTimer = 0f;
        }

        // Record player position
        sampleTimer += deltaTime;

        if(sampleTimer >= sampleInterval)
        {
            PositionSample sample = new PositionSample();

            sample.timestamp = Time.time;
            sample.position = transform.position;

            positionSamples.Add(sample);

            sampleTimer = 0f;
        }

        // Track player jumps
        bool isGrounded = controller.isGrounded;

        if(wasGrounded && !isGrounded)
        {
            jumpCount++;
        }

        if(!isGrounded)
        {
            airborneTime += Time.deltaTime;
        }

        wasGrounded = isGrounded;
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
