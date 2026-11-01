using UnityEngine;

public class EnemyDecisionController : MonoBehaviour
{
    private EnemyDetector enemyDetector;

    private enum EnemyState
    {
        Idle,
        Alert
    }

    private EnemyState currentState;

    void Awake()
    {
        enemyDetector = GetComponent<EnemyDetector>();
    }

    void Update()
    {
        if(enemyDetector.PlayerDetected)
        {
            ChangeState(EnemyState.Alert);
        }
        else
        {
            ChangeState(EnemyState.Idle);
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
}
