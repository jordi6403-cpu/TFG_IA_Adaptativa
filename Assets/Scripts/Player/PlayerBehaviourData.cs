using UnityEngine;

public struct PlayerBehaviourData
{
    public float TotalDistance { get; }
    public float MovementTime { get; }
    public int DirectionChanges { get; }
    public int RecentDirectionChanges { get; }
    public int JumpCount { get; }
    public float AirborneTime { get; }
    public int PositionSamples { get; }

    public float RecentSpeed { get; }
    public Vector3 RecentDirection { get; }
    public bool IsMoving { get; }

    public PlayerBehaviourData(float totalDistance, float movementTime, int directionChanges, int recentDirectionChanges, int jumpCount, float airborneTime, int positionSamples, float recentSpeed, Vector3 recentDirection, bool isMoving)
    {
        TotalDistance = totalDistance;
        MovementTime = movementTime;
        DirectionChanges = directionChanges;
        RecentDirectionChanges = recentDirectionChanges;
        JumpCount = jumpCount;
        AirborneTime = airborneTime;
        PositionSamples = positionSamples;
        RecentSpeed = recentSpeed;
        RecentDirection = recentDirection;
        IsMoving = isMoving;
    }
}
