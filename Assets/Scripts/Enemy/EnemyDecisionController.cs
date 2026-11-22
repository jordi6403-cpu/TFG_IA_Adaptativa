using UnityEngine;

public class EnemyDecisionController : MonoBehaviour
{
    private EnemyDetector enemyDetector;
    private EnemyDecisionLogger decisionLogger;

    private enum EnemyState
    {
        Idle,
        Alert
    }

    private enum EnemyTacticalDecision
    {
        None,
        DirectChase,
        Flank,
        KeepDistance,
        Retreat
    }

    public enum AIConfiguration
    {
        Baseline,
        Adaptive
    }

    private EnemyState currentState;
    private EnemyTacticalDecision currentDecision;

    public string CurrentEnemyState => currentState.ToString();
    public string CurrentTacticalDecision => currentDecision.ToString();
    public AIConfiguration CurrentConfiguration => aiConfiguration;

    [Header("Utility AI Settings")]
    [SerializeField] private float minimumMovementSpeed = 0.2f;
    [SerializeField] private float activeMovementSpeed = 2f;
    [SerializeField] private float approachSpeedThreshold = 1.5f;
    [SerializeField] private float pressureDurationThreshold = 2f;
    [SerializeField] private float minEnemyDistance = 1.5f;
    [SerializeField] private float baselineRetreatMinDistance = 0.75f;

    [SerializeField] private float decisionUpdateInterval = 0.25f;
    [SerializeField] private float minDecisionTime = 0.75f;

    private float decisionTimer;
    private float decisionStartTime;

    private float directChaseScore;
    private float flankScore;
    private float keepDistanceScore;
    private float retreatScore;

    public float DirectChaseScore => directChaseScore;
    public float FlankScore => flankScore;
    public float KeepDistanceScore => keepDistanceScore;
    public float RetreatScore => retreatScore;

    [SerializeField] private AIConfiguration aiConfiguration = AIConfiguration.Adaptive;
    private static bool hasSelectedConfiguration;
    private static AIConfiguration selectedConfiguration;

    void Awake()
    {
        if(hasSelectedConfiguration)
        {
            aiConfiguration = selectedConfiguration;
        }

        enemyDetector = GetComponent<EnemyDetector>();
        decisionLogger = GetComponent<EnemyDecisionLogger>();
    }

    void Update()
    {
        if(enemyDetector.PlayerDetected)
        {
            ChangeState(EnemyState.Alert);

            decisionTimer += Time.deltaTime;

            if(decisionTimer >= decisionUpdateInterval)
            {
                EvaluateTacticalDecision();
                decisionTimer = 0f;
            }
        }
        else
        {
            ChangeState(EnemyState.Idle);
            decisionTimer = 0f;
            ChangeTacticalDecision(EnemyTacticalDecision.None);
        }
    }

    private void EvaluateTacticalDecision()
    {
        PlayerBehaviourData playerData = enemyDetector.GetPlayerBehaviourData();

        float distance = enemyDetector.PlayerDistance;
        float detectionRange = enemyDetector.DetectionRange;
        float closeDistance = enemyDetector.CloseDistanceThreshold;

        // Environmental considerations shared by both configurations
        float distanceFactor = Mathf.Clamp01((distance - closeDistance) / (detectionRange - closeDistance));

        float proximityFactor = 1f - distanceFactor;

        float veryCloseFactor = 1f - Mathf.InverseLerp(minEnemyDistance, closeDistance, distance);

        float environmentDirectChase = distanceFactor;
        float environmentKeepDistance = proximityFactor * (1f - veryCloseFactor * 0.7f);

        float pressureFactor = 0f;
        float approachFactor = 0f;

        if (aiConfiguration == AIConfiguration.Baseline)
        {
            // Baseline: decisions based only on environmental information
            float baselineRetreatFactor = 1f - Mathf.InverseLerp(baselineRetreatMinDistance, minEnemyDistance, distance);

            directChaseScore = Mathf.InverseLerp(closeDistance, detectionRange, distance);

            float distancePosition = Mathf.InverseLerp(minEnemyDistance, closeDistance, distance);
            keepDistanceScore = 1f - Mathf.Abs(distancePosition - 0.5f) * 2f; 

            flankScore = 0f;
            retreatScore = baselineRetreatFactor;
        }
        else
        {
            // Adaptive: additionally considers observed player behaviour
            float movementFactor = Mathf.InverseLerp(minimumMovementSpeed, activeMovementSpeed, playerData.RecentSpeed);

            float predictableMovementFactor = 1f - Mathf.InverseLerp(3f, 8f, playerData.RecentDirectionChanges);

            Vector3 directionToEnemy = transform.position - enemyDetector.PlayerPosition;
            directionToEnemy.y = 0f;
            directionToEnemy.Normalize();

            float playerApproachFactor = Mathf.Clamp01(Vector3.Dot(playerData.RecentDirection.normalized, directionToEnemy));

            approachFactor = Mathf.InverseLerp(0f, approachSpeedThreshold, playerData.RecentSpeed) * playerApproachFactor;

            pressureFactor = Mathf.InverseLerp(0f, pressureDurationThreshold, enemyDetector.ClosePressureTime);

            float pressure = pressureFactor * veryCloseFactor;

            // Player remains still or moves very little
            directChaseScore = Mathf.Max(environmentDirectChase * 0.25f, 1f - movementFactor);

            // Player moves continuously and predictably
            flankScore = movementFactor * predictableMovementFactor * (1f - approachFactor) * (1f - pressure * 0.7f);

            // Player approaches the enemy quickly
            keepDistanceScore = Mathf.Max(environmentKeepDistance * 0.25f, approachFactor);

            // Player maintains close pressure on the enemy
            retreatScore = pressure * Mathf.Lerp(0.6f, 1f, movementFactor);
        }

        Debug.Log(
            $"AI Scores | DirectChase: {directChaseScore:F2} | " +
            $"Flank: {flankScore:F2} | " +
            $"KeepDistance: {keepDistanceScore:F2} | " +
            $"Retreat: {retreatScore:F2} | " +
            $"Player Speed: {playerData.RecentSpeed:F2} | " +
            $"Direction Changes: {playerData.RecentDirectionChanges} | " +
            $"Distance: {distance:F2} | " +
            $"Pressure: {pressureFactor:F2} | " +
            $"VeryClose: {veryCloseFactor:F2} | " +
            $"Approach: {approachFactor:F2}"
        );

        // Select the action with the highest utility score
        EnemyTacticalDecision bestDecision = EnemyTacticalDecision.DirectChase;
        float highestScore = directChaseScore;

        if(flankScore > highestScore)
        {
            highestScore = flankScore;
            bestDecision = EnemyTacticalDecision.Flank;
        }

        if(keepDistanceScore > highestScore)
        {
            highestScore = keepDistanceScore;
            bestDecision = EnemyTacticalDecision.KeepDistance;
        }

        if(retreatScore > highestScore)
        {
            highestScore = retreatScore;
            bestDecision = EnemyTacticalDecision.Retreat;
        }

        // Prevent unnecessary changes between similar utility scores
        if(currentDecision != EnemyTacticalDecision.None && bestDecision != currentDecision && Time.time - decisionStartTime < minDecisionTime)
        {
            bestDecision = currentDecision;
        }

        ChangeTacticalDecision(bestDecision);

        if (decisionLogger != null)
        {
            decisionLogger.RecordDecision(aiConfiguration.ToString(), currentDecision.ToString(), distance, playerData, directChaseScore, flankScore, keepDistanceScore, retreatScore);
        }
    }

    private void ChangeState(EnemyState newState)
    {
        if(currentState == newState)
        {
            return;
        }

        currentState = newState;
        Debug.Log($"Enemy state: {currentState}");
    }

    private void ChangeTacticalDecision(EnemyTacticalDecision newDecision)
    {
        if(currentDecision == newDecision)
        {
            return;
        }

        currentDecision = newDecision;
        decisionStartTime = Time.time;

        Debug.Log($"Enemy tactical decision: {currentDecision}");
    }

    public void SetAIConfiguration(AIConfiguration newConfiguration)
    {
        if(aiConfiguration == newConfiguration)
        {
            return;
        }

        selectedConfiguration = newConfiguration;
        hasSelectedConfiguration = true;

        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
