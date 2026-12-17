using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ResultUI : MonoBehaviour
{
    [Header("결과 텍스트")]
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI paceText;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI caloriesText;

    [Header("경험치/레벨 텍스트")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI expGainText;
    [SerializeField] private TextMeshProUGUI totalExpText;

    [Header("버튼")]
    [SerializeField] private Button homeButton;

    private void Start()
    {
        homeButton.onClick.AddListener(OnHomeButton);
        LoadResult();
    }

    private void LoadResult()
    {
        // 런닝 기록 불러오기
        RunningRecord record = SaveManager.Instance.GetLastRecord();
        if (record == null)
        {
            Debug.LogWarning("저장된 기록이 없습니다!");
            return;
        }

        // 런닝 결과 표시
        distanceText.text = $"거리: {record.totalDistance:F2} km";
        timeText.text = $"시간: {FormatTime(record.totalTime)}";
        paceText.text = $"페이스: {FormatPace(record.avgPace)}/km";
        speedText.text = $"속도: {record.avgSpeed:F1} km/h";
        caloriesText.text = $"칼로리: {(int)record.calories} kcal";

        // 경험치 추가
        PlayerManager.Instance.AddExpFromRun(record.totalDistance, record.totalTime);

        // 레벨/경험치 표시
        PlayerData data = PlayerManager.Instance.Data;
        levelText.text = $"Lv. {data.level}";
        expGainText.text = $"+{CalcExp(record.totalDistance, record.totalTime)} exp";
        totalExpText.text = $"{data.currentExp} / {data.ExpToNextLevel()} exp";
    }

    // 경험치 계산 (표시용)
    private int CalcExp(float distanceKm, float timeSeconds)
    {
        int expFromDistance = (int)(distanceKm * 100);
        int expFromTime = (int)(timeSeconds / 60f * 10);
        return expFromDistance + expFromTime;
    }

    private void OnHomeButton()
    {
        SceneLoader.Instance.LoadMainMenu();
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