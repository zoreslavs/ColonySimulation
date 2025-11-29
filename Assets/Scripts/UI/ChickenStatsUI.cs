using UnityEngine.UI;
using UnityEngine;

public class ChickenStatsUI : MonoBehaviour
{
    [SerializeField] private Text _chickenCountText;
    [SerializeField] private Text _avgSpeedText;
    [SerializeField] private Text _avgDetectionText;

    private void Update()
    {
        var chickens = FindObjectsOfType<Chicken>();
        int count = chickens.Length;

        if (count == 0)
        {
            _chickenCountText.text = "0";
            _avgSpeedText.text = "0";
            _avgDetectionText.text = "0";
            return;
        }

        float speedSum = 0f;
        float detectionSum = 0f;

        for (int i = 0; i < count; i++)
        {
            var c = chickens[i];
            speedSum += c.MoveSpeed;
            detectionSum += c.DetectionRange;
        }

        _chickenCountText.text = count.ToString();
        _avgSpeedText.text = (speedSum / count).ToString("0.00");
        _avgDetectionText.text = (detectionSum / count).ToString("0.00");
    }
}