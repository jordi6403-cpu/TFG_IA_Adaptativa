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
        Normal,
        AntiJump,
        TrackMovement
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

    [SerializeField] private AIConfiguration aiConfiguration = AIConfiguration.Adaptive;
    [SerializeField] private int jumpThreshold = 3;

    void Awake()
    {
        enemyDetector = GetComponent<EnemyDetector>();
        decisionLogger = GetComponent<EnemyDecisionLogger>();
    }

    void Update()
    {
        if(enemyDetector.PlayerDetected)
        {
            ChangeState(EnemyState.Alert);
            EvaluateTacticalDecision();
        }
        else
        {
            ChangeState(EnemyState.Idle);
        }
    }

    private void EvaluateTacticalDecision()
    {
        EnemyTacticalDecision newDecision;

        if(aiConfiguration == AIConfiguration.Baseline)
        {
            newDecision = EnemyTacticalDecision.Normal;
        }
        else
        {
            PlayerBehaviourData playerData = enemyDetector.GetPlayerBehaviourData();

            if (playerData.JumpCount >= jumpThreshold)
            {
                newDecision = EnemyTacticalDecision.AntiJump;
            }
            else if(playerData.DirectionChanges >= 3)
            {
                newDecision = EnemyTacticalDecision.TrackMovement;
            }
            else
            {
                newDecision = EnemyTacticalDecision.Normal;
            }
        }

        ChangeTacticalDecision(newDecision);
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

        if(decisionLogger != null)
        {
            PlayerBehaviourData playerData = enemyDetector.GetPlayerBehaviourData();

            decisionLogger.RecordDecision(aiConfiguration.ToString(), currentDecision.ToString(), playerData);
        }

        Debug.Log($"Enemy tactical decision: {currentDecision}");
    }
}
