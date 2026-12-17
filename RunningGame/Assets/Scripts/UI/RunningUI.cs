using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RunningUI : MonoBehaviour
{
    [Header("텍스트")]
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI paceText;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI caloriesText;

    [Header("버튼")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button stopButton;

    private void Start()
    {
        // 버튼 이벤트 연결
        startButton.onClick.AddListener(OnStartButton);
        pauseButton.onClick.AddListener(OnPauseButton);
        stopButton.onClick.AddListener(OnStopButton);

        // 초기 버튼 상태
        pauseButton.gameObject.SetActive(false);
        stopButton.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (RunningManager.Instance == null) return;
        if (RunningManager.Instance.CurrentState != RunningManager.RunningState.Running &&
            RunningManager.Instance.CurrentState != RunningManager.RunningState.Paused) return;

        // 시간 업데이트
        timeText.text = RunningManager.Instance.FormatTime(RunningManager.Instance.ElapsedTime);

        // 거리 업데이트
        distanceText.text = $"{RunningManager.Instance.TotalDistance:F2} km";

        // 페이스 업데이트
        paceText.text = RunningManager.Instance.FormatPace(RunningManager.Instance.AveragePace) + "/km";

        // 속도 업데이트
        speedText.text = $"{RunningManager.Instance.CurrentSpeed:F1} km/h";

        // 칼로리 업데이트
        caloriesText.text = $"{(int)RunningManager.Instance.Calories} kcal";
    }

    // 시작 버튼
    private void OnStartButton()
    {
        RunningManager.Instance.StartRunning();

        startButton.gameObject.SetActive(false);
        pauseButton.gameObject.SetActive(true);
        stopButton.gameObject.SetActive(true);
    }

    // 일시정지/재개 버튼
    private void OnPauseButton()
    {
        if (RunningManager.Instance.CurrentState == RunningManager.RunningState.Running)
        {
            RunningManager.Instance.PauseRunning();
            pauseButton.GetComponentInChildren<TextMeshProUGUI>().text = "재개";
        }
        else if (RunningManager.Instance.CurrentState == RunningManager.RunningState.Paused)
        {
            RunningManager.Instance.ResumeRunning();
            pauseButton.GetComponentInChildren<TextMeshProUGUI>().text = "일시정지";
        }
    }

    // 종료 버튼
    private void OnStopButton()
    {
        RunningManager.Instance.FinishRunning();
        SaveManager.Instance.SaveCurrentRun();

        Debug.Log($"저장된 기록 수: {SaveManager.Instance.GetAllRecords().Count}");
        // 결과 화면으로 이동 (나중에 SceneLoader로 교체)
        UnityEngine.SceneManagement.SceneManager.LoadScene("RunningResultScene");
    }
}