using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

[RequireComponent(typeof(PlayerBehaviourTracker))]
public class PlayerDataExporter : MonoBehaviour
{
    private PlayerBehaviourTracker tracker;
    private bool dataExported;

    void Awake()
    {
        tracker = GetComponent<PlayerBehaviourTracker>();
    }

    private void OnDisable()
    {
        ExportData();
    }

    private void ExportData()
    {
        if(dataExported || tracker == null)
        {
            return;
        }

        string folderPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Data", "Player"));
        Directory.CreateDirectory(folderPath);

        string sessionId = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");

        string summaryPath = Path.Combine(folderPath, $"SessionSummary_{sessionId}.csv");
        string positionsPath = Path.Combine(folderPath, $"PositionSamples_{sessionId}.csv");

        CultureInfo culture = CultureInfo.InvariantCulture;

        // Export session summary
        StringBuilder summary = new StringBuilder();
        summary.AppendLine("Metric,Value");

        summary.AppendLine($"TotalDistance,{tracker.TotalDistance.ToString("F2", culture)}");
        summary.AppendLine($"MovementTime,{tracker.MovementTime.ToString("F2", culture)}");
        summary.AppendLine($"DirectionChanges,{tracker.DirectionChanges}");
        summary.AppendLine($"JumpCount,{tracker.JumpCount}");
        summary.AppendLine($"AirborneTime,{tracker.AirborneTime.ToString("F2", culture)}");
        summary.AppendLine($"PositionSamples,{tracker.PositionSamples.Count}");

        // Export position samples
        StringBuilder positions = new StringBuilder();
        positions.AppendLine("Timestamp,X,Y,Z");

        foreach(PlayerBehaviourTracker.PositionSample sample in tracker.PositionSamples)
        {
            positions.AppendLine($"{sample.timestamp.ToString("F2", culture)}," + 
                                 $"{sample.position.x.ToString("F2", culture)}," + 
                                 $"{sample.position.y.ToString("F2", culture)}," + 
                                 $"{sample.position.z.ToString("F2", culture)}");
        }

        try
        {
            File.WriteAllText(summaryPath, summary.ToString());
            File.WriteAllText(positionsPath, positions.ToString());

            dataExported = true;

            Debug.Log("Player data exported");
            Debug.Log($"Session summary: {summaryPath}");
            Debug.Log($"Position samples: {positionsPath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Error exporting player data: {e.Message}");
        }
    }

}
