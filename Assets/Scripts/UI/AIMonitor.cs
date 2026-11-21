using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AIMonitor : MonoBehaviour
{
    [SerializeField] private EnemyDetector enemyDetector;
    [SerializeField] private EnemyDecisionController enemyDecisionController;

    [Header("Configuration")]
    [SerializeField] private Image configurationPill;
    [SerializeField] private TextMeshProUGUI configurationText;
    [SerializeField] private Image enemyStateDot;
    [SerializeField] private TextMeshProUGUI enemyStateText;
    [SerializeField] private Image decisionBox;
    [SerializeField] private TextMeshProUGUI decisionLabelText;
    [SerializeField] private TextMeshProUGUI decisionText;

    [Header("Player Behaviour")]
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI jumpsText;
    [SerializeField] private TextMeshProUGUI directionChangesText;
    [SerializeField] private TextMeshProUGUI recentDirectionChangesText;
    [SerializeField] private TextMeshProUGUI airborneText;

    [Header("Utility Scores")]
    [SerializeField] private TextMeshProUGUI chaseValueText;
    [SerializeField] private RectTransform chaseFill;
    [SerializeField] private TextMeshProUGUI flankValueText;
    [SerializeField] private RectTransform flankFill;
    [SerializeField] private TextMeshProUGUI keepDistanceValueText;
    [SerializeField] private RectTransform keepDistanceFill;
    [SerializeField] private TextMeshProUGUI retreatValueText;
    [SerializeField] private RectTransform retreatFill;

    private Color chaseColor = new Color32(0xF0, 0x8A, 0x4B, 255);
    private Color flankColor = new Color32(0xF0, 0xB1, 0x4A, 255);
    private Color keepDistanceColor = new Color32(0xA8, 0x92, 0xF0, 255);
    private Color retreatColor = new Color32(0x7B, 0xD9, 0xA4, 255);
    private Color noneColor = new Color32(0x8F, 0xA0, 0xB8, 255);

    private Color adaptiveColor = new Color32(0x6E, 0x9B, 0xF0, 255);
    private Color baselineColor = new Color32(0x6E, 0x9B, 0xF0, 255);
    private Color alertColor = new Color32(0xE0, 0x7A, 0x80, 255);
    private Color idleColor = new Color32(0x5D, 0xB7, 0x80, 255);

    void Update()
    {
        PlayerBehaviourData playerData = enemyDetector.GetPlayerBehaviourData();

        // Configuration
        UpdateConfiguration(enemyDecisionController.CurrentConfiguration);
        UpdateEnemyState(enemyDecisionController.CurrentEnemyState);
        UpdateDecision(enemyDecisionController.CurrentTacticalDecision);

        // Player behaviour
        speedText.text = playerData.RecentSpeed.ToString("F2");
        jumpsText.text = playerData.JumpCount.ToString();
        directionChangesText.text = playerData.DirectionChanges.ToString();
        recentDirectionChangesText.text = playerData.RecentDirectionChanges.ToString();
        airborneText.text = playerData.AirborneTime.ToString("F2") + " s";

        // Utility scores
        SetBar(chaseFill, chaseValueText, enemyDecisionController.DirectChaseScore);
        SetBar(flankFill, flankValueText, enemyDecisionController.FlankScore);
        SetBar(keepDistanceFill, keepDistanceValueText, enemyDecisionController.KeepDistanceScore);
        SetBar(retreatFill, retreatValueText, enemyDecisionController.RetreatScore);
    }

    private void UpdateConfiguration(EnemyDecisionController.AIConfiguration configuration)
    {
        Color color;

        if (configuration == EnemyDecisionController.AIConfiguration.Adaptive)
        {
            color = adaptiveColor;
        }
        else
        {
            color = baselineColor;
        }

        configurationText.text = configuration.ToString();
        configurationText.color = color;

        Color pill = color;
        pill.a = 31f / 255f;
        configurationPill.color = pill;
    }

    private void UpdateEnemyState(string state)
    {
        Color color;

        if(state == "Alert")
        {
            color = alertColor;
        }
        else
        {
            color = idleColor;
        }

        enemyStateText.text = state;
        enemyStateText.color = color;
        enemyStateDot.color = color;
    }

    private void SetBar(RectTransform fill, TextMeshProUGUI valueText, float score)
    {
        float clamped = Mathf.Clamp01(score);
        fill.anchorMax = new Vector2(clamped, 1f);
        valueText.text = score.ToString("F2");
    }

    private void UpdateDecision(string decision)
    {
        string label;
        Color color;
        float boxAlpha = 26f / 255f;

        switch(decision)
        {
            case "DirectChase":
                label = "Direct Chase";
                color = chaseColor;
                break;
            case "Flank":
                label = "Flank";
                color = flankColor;
                break;
            case "KeepDistance":
                label = "Keep Distance";
                color = keepDistanceColor;
                break;
            case "Retreat":
                label = "Retreat";
                color = retreatColor;
                break;
            default:
                label = "None";
                color = noneColor;
                boxAlpha = 0f;
                break;
        }

        decisionText.text = label;
        decisionText.color = color;

        decisionLabelText.color = Color.Lerp(color, noneColor, 0.35f);

        Color box = color;
        box.a = boxAlpha;
        decisionBox.color = box;
    }
}
