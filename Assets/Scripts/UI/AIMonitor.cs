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
                           $"Tactical decision: {enemyDecisionController.CurrentTacticalDecision}\n\n" +

                           "PLAYER BEHAVIOUR\n" +
                           $"Recent speed: {playerData.RecentSpeed:F2}\n" +
                           $"Player jumps: {playerData.JumpCount}\n" +
                           $"Direction changes: {playerData.DirectionChanges}\n" +
                           $"Recent direction changes: {playerData.RecentDirectionChanges}\n" +
                           $"Airborne time: {playerData.AirborneTime:F2}\n\n" +

                           "UTILITY SCORES\n" +
                           $"Direct Chase: {enemyDecisionController.DirectChaseScore:F2}\n" +
                           $"Flank: {enemyDecisionController.FlankScore:F2}\n" +
                           $"Keep Distance: {enemyDecisionController.KeepDistanceScore:F2}\n" +
                           $"Retreat: {enemyDecisionController.RetreatScore:F2}";
    }
}
