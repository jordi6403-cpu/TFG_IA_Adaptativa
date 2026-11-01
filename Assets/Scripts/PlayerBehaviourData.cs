public struct PlayerBehaviourData
{
    public float TotalDistance { get; }
    public float MovementTime { get; }
    public int DirectionChanges { get; }
    public int JumpCount { get; }
    public float AirborneTime { get; }
    public int PositionSamples { get; }

    public PlayerBehaviourData(float totalDistance, float movementTime, int directionChanges, int jumpCount, float airborneTime, int positionSamples)
    {
        TotalDistance = totalDistance;
        MovementTime = movementTime;
        DirectionChanges = directionChanges;
        JumpCount = jumpCount;
        AirborneTime = airborneTime;
        PositionSamples = positionSamples;
    }
}
