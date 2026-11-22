using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ConfigurationSelector : MonoBehaviour
{
    [SerializeField] private EnemyDecisionController enemyDecisionController;

    [Header("Baseline")]
    [SerializeField] private Button baselineButton;
    [SerializeField] private Image baselineBackground;
    [SerializeField] private TextMeshProUGUI baselineLabel;

    [Header("Adaptive")]
    [SerializeField] private Button adaptiveButton;
    [SerializeField] private Image adaptiveBackground;
    [SerializeField] private TextMeshProUGUI adaptiveLabel;

    private Color activeBackground = new Color32(0x6E, 0x9B, 0xF0, 255);
    private Color inactiveBackground = new Color32(0xFF, 0xFF, 0xFF, 20);
    private Color activeText = new Color32(0x0D, 0x13, 0x20, 255);
    private Color inactiveText = new Color32(0xA9, 0xB7, 0xCB, 255);

    void Start()
    {
        baselineButton.onClick.AddListener(() => Select(EnemyDecisionController.AIConfiguration.Baseline));
        adaptiveButton.onClick.AddListener(() => Select(EnemyDecisionController.AIConfiguration.Adaptive));

        RefreshVisuals();
    }

    private void Select(EnemyDecisionController.AIConfiguration configuration)
    {
        EventSystem.current.SetSelectedGameObject(null);

        enemyDecisionController.SetAIConfiguration(configuration);
    }

    private void RefreshVisuals()
    {
        bool baselineActive = enemyDecisionController.CurrentConfiguration == EnemyDecisionController.AIConfiguration.Baseline;

        if(baselineActive)
        {
            baselineBackground.color = activeBackground;
            baselineLabel.color = activeText;

            adaptiveBackground.color = inactiveBackground;
            adaptiveLabel.color = inactiveText;
        }
        else
        {
            baselineBackground.color = inactiveBackground;
            baselineLabel.color = inactiveText;

            adaptiveBackground.color = activeBackground;
            adaptiveLabel.color = activeText;
        }
    }
}
