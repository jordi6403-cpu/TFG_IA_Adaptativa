using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public class EnemyDecisionLogger : MonoBehaviour
{
    private class DecisionRecord
    {
        public float timestamp;
        public string configuration;
        public string decision;
        public float playerDistance;

        public float directChaseScore;
        public float flankScore;
        public float keepDistanceScore;
        public float retreatScore;

        public float playerRecentSpeed;
        public int playerJumpCount;
        public int playerDirectionChanges;
        public int playerRecentDirectionChanges;
        public float playerAirborneTime;
    }

    private List<DecisionRecord> decisionRecords = new List<DecisionRecord>();
    private bool dataExported;

    public void RecordDecision(string configuration, string decision, float playerDistance, PlayerBehaviourData playerData, float directChaseScore, float flankScore, float keepDistanceScore, float retreatScore)
    {
        DecisionRecord record = new DecisionRecord();

        record.timestamp = Time.time;
        record.configuration = configuration;
        record.decision = decision;
        record.playerDistance = playerDistance;

        record.directChaseScore = directChaseScore;
        record.flankScore = flankScore;
        record.keepDistanceScore = keepDistanceScore;
        record.retreatScore = retreatScore;

        record.playerRecentSpeed = playerData.RecentSpeed;
        record.playerJumpCount = playerData.JumpCount;
        record.playerDirectionChanges = playerData.DirectionChanges;
        record.playerRecentDirectionChanges = playerData.RecentDirectionChanges;
        record.playerAirborneTime = playerData.AirborneTime;

        decisionRecords.Add(record);

        Debug.Log($"Decision recorded: {configuration} - {decision}");
    }

    private void OnDisable()
    {
        ExportData();
    }

    private void ExportData()
    {
        if(dataExported || decisionRecords.Count == 0)
        {
            return;
        }

        string folderPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Data", "Enemy"));
        Directory.CreateDirectory(folderPath);

        string sessionId = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        string filePath = Path.Combine(folderPath, $"EnemyDecisions_{sessionId}.csv");

        CultureInfo culture = CultureInfo.InvariantCulture;

        // Export session decisions
        StringBuilder csv = new StringBuilder();
        csv.AppendLine("Timestamp,Configuration,Decision,PlayerDistance,DirectChaseScore,FlankScore,KeepDistanceScore,RetreatScore,PlayerRecentSpeed,PlayerJumpCount,PlayerDirectionChanges,PlayerRecentDirectionChanges,PlayerAirborneTime");

        foreach (DecisionRecord record in decisionRecords)
        {
            csv.AppendLine($"{record.timestamp.ToString("F2", culture)}," +
                           $"{record.configuration}," +
                           $"{record.decision}," +
                           $"{record.playerDistance.ToString("F2", culture)}," +
                           $"{record.directChaseScore.ToString("F2", culture)}," +
                           $"{record.flankScore.ToString("F2", culture)}," +
                           $"{record.keepDistanceScore.ToString("F2", culture)}," +
                           $"{record.retreatScore.ToString("F2", culture)}," +
                           $"{record.playerRecentSpeed.ToString("F2", culture)}," +
                           $"{record.playerJumpCount}," +
                           $"{record.playerDirectionChanges}," +
                           $"{record.playerRecentDirectionChanges}," +
                           $"{record.playerAirborneTime.ToString("F2", culture)}");
        }

        try
        {
            File.WriteAllText(filePath, csv.ToString());
            dataExported = true;

            Debug.Log($"Enemy decisions exported: {filePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Error exporting enemy decisions: {e.Message}");
        }
    }
}
