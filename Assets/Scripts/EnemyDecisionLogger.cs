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
        public int playerJumpCount;
    }

    private List<DecisionRecord> decisionRecords = new List<DecisionRecord>();
    private bool dataExported;

    public void RecordDecision(string configuration, string decision, int playerJumpCount)
    {
        DecisionRecord record = new DecisionRecord();

        record.timestamp = Time.time;
        record.configuration = configuration;
        record.decision = decision;
        record.playerJumpCount = playerJumpCount;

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

        dataExported = true;

        string folderPath = Path.Combine(Application.dataPath, "Data", "Enemy");
        Directory.CreateDirectory(folderPath);

        string sessionId = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string filePath = Path.Combine(folderPath, $"EnemyDecisions_{sessionId}.csv");

        CultureInfo culture = CultureInfo.InvariantCulture;

        // Export session decisions
        StringBuilder csv = new StringBuilder();
        csv.AppendLine("Timestamp,Configuration,Decision,PlayerJumpCount");

        foreach (DecisionRecord record in decisionRecords)
        {
            csv.AppendLine($"{record.timestamp.ToString("F2", culture)}," +
                           $"{record.configuration}," +
                           $"{record.decision}," +
                           $"{record.playerJumpCount}");
        }

        try
        {
            File.WriteAllText(filePath, csv.ToString());

            Debug.Log($"Enemy decisions exported: {filePath}");
        }
        catch (Exception e)
        {
            Debug.Log($"Error exporting enemy decisions: {e.Message}");
        }
    }
}
