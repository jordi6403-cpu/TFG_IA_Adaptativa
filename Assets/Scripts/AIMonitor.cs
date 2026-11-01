using TMPro;
using UnityEngine;

public class AIMonitor : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI monitorText;
    [SerializeField] private EnemyDetector enemyDetector;
    [SerializeField] private EnemyDecisionController enemyDecisionController;

    void Update()
    {
        PlayerBehaviourData playerData = enemyDetector.GetPlayerBehaviourData();

        monitorText.text = "AI MONITOR\n" +
                           $"Configuration: {enemyDecisionController.CurrentConfiguration}\n" +
                           $"Enemy state: {enemyDecisionController.CurrentEnemyState}\n" +
                           $"Tactical decision: {enemyDecisionController.CurrentTacticalDecision}\n" +
                           $"Player jumps: {playerData.JumpCount}\n" +
                           $"Direction changes: {playerData.DirectionChanges}";
    }
}
