using UnityEngine;

public class EnemyDecisionController : MonoBehaviour
{
    private EnemyDetector enemyDetector;

    private enum EnemyState
    {
        Idle,
        Alert
    }

    private enum EnemyTacticalDecision
    {
        None,
        Normal,
        AntiJump
    }

    private EnemyState currentState;
    private EnemyTacticalDecision currentDecision;

    [SerializeField] private int jumpThreshold = 3;

    void Awake()
    {
        enemyDetector = GetComponent<EnemyDetector>();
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

        if (enemyDetector.PlayerJumpCount >= jumpThreshold)
        {
            newDecision = EnemyTacticalDecision.AntiJump;
        }
        else
        {
            newDecision = EnemyTacticalDecision.Normal;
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

        Debug.Log($"Enemy tactical decision: {currentDecision}");
    }
}
