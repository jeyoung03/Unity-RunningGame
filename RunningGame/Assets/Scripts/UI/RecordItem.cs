using UnityEngine;
using TMPro;

public class RecordItem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dateText;
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI paceText;
    [SerializeField] private TextMeshProUGUI caloriesText;

    public void SetRecord(RunningRecord record)
    {
        dateText.text = record.date;
        distanceText.text = $"{record.totalDistance:F2} km";
        timeText.text = FormatTime(record.totalTime);
        paceText.text = $"{FormatPace(record.avgPace)}/km";
        caloriesText.text = $"{(int)record.calories} kcal";
    }

    private string FormatTime(float seconds)
    {
        int h = (int)(seconds / 3600);
        int m = (int)(seconds % 3600 / 60);
        int s = (int)(seconds % 60);
        return $"{h:00}:{m:00}:{s:00}";
    }

    private string FormatPace(float pace)
    {
        if (pace <= 0 || pace > 30) return "--'--\"";
        int m = (int)pace;
        int s = (int)((pace - m) * 60);
        return $"{m}'{s:00}\"";
    }
}