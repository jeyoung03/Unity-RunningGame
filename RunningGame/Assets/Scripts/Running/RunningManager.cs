using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunningManager : MonoBehaviour
{
    public static RunningManager Instance { get; private set; }

    // 런닝 상태
    public enum RunningState { Idle, Running, Paused, Finished }
    public RunningState CurrentState { get; private set; } = RunningState.Idle;

    // 런닝 데이터
    public float TotalDistance { get; private set; }   
    public float ElapsedTime { get; private set; }      
    public float CurrentSpeed { get; private set; }    
    public float AveragePace { get; private set; }      
    public float Calories { get; private set; }      

    // 경로 기록
    public List<Vector2> Route { get; private set; } = new List<Vector2>();

    // 내부 계산용
    private float lastDistance = 0f;
    private float speedUpdateTimer = 0f;
    private const float speedUpdateInterval = 3f;  

    // 체중 
    private const float playerWeight = 70f;  

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (CurrentState != RunningState.Running) return; 

        // 시간 업데이트
        ElapsedTime += Time.deltaTime;

        // GPS 거리 동기화
        if (GPSManager.Instance != null)
        {
            TotalDistance = GPSManager.Instance.TotalDistance / 1000f;  

            // 경로 기록
            Vector2 currentPos = new Vector2(
                GPSManager.Instance.Latitude,
                GPSManager.Instance.Longitude
            );
            if (Route.Count == 0 || Vector2.Distance(Route[Route.Count - 1], currentPos) > 0.0001f)
            {
                Route.Add(currentPos);
            }
        }

        // 속도 계산 
        speedUpdateTimer += Time.deltaTime;
        if (speedUpdateTimer >= speedUpdateInterval)
        {
            float distanceDelta = TotalDistance - lastDistance;  // km
            CurrentSpeed = (distanceDelta / speedUpdateInterval) * 3600f;  // km/h
            lastDistance = TotalDistance;
            speedUpdateTimer = 0f;
        }

        // 페이스 계산
        if (CurrentSpeed > 0.5f)
        {
            AveragePace = 60f / CurrentSpeed;  // 분/km
        }

        // 칼로리 계산 
        float MET = CurrentSpeed < 8f ? 7f : 10f;  
        Calories = MET * playerWeight * (ElapsedTime / 3600f);
    }

    // 런닝 시작
    public void StartRunning()
    {
        if (CurrentState == RunningState.Running) return;

        ResetData();
        CurrentState = RunningState.Running;
        StartCoroutine(GPSManager.Instance.StartGPS());
        Debug.Log("런닝 시작!");
    }

    // 일시정지
    public void PauseRunning()
    {
        if (CurrentState != RunningState.Running) return;
        CurrentState = RunningState.Paused;
        Debug.Log("런닝 일시정지");
    }

    // 재개
    public void ResumeRunning()
    {
        if (CurrentState != RunningState.Paused) return;
        CurrentState = RunningState.Running;
        Debug.Log("런닝 재개");
    }

    // 런닝 종료
    public void FinishRunning()
    {
        if (CurrentState == RunningState.Idle) return;

        CurrentState = RunningState.Finished;
        GPSManager.Instance.StopGPS();

        // 런닝포인트 추가
        float minutes = ElapsedTime / 60f;
        PetManager.Instance.AddRunningPoints(minutes, AveragePace);

        Debug.Log($"런닝 종료! 거리: {TotalDistance:F2}km, 시간: {FormatTime(ElapsedTime)}");
    }

    // 데이터 초기화
    private void ResetData()
    {
        TotalDistance = 0f;
        ElapsedTime = 0f;
        CurrentSpeed = 0f;
        AveragePace = 0f;
        Calories = 0f;
        lastDistance = 0f;
        speedUpdateTimer = 0f;
        Route.Clear();
        GPSManager.Instance.ResetDistance();
    }

    // 시간 포맷 
    public string FormatTime(float seconds)
    {
        int h = (int)(seconds / 3600);
        int m = (int)(seconds % 3600 / 60);
        int s = (int)(seconds % 60);
        return $"{h:00}:{m:00}:{s:00}";
    }

    // 페이스 포맷
    public string FormatPace(float pace)
    {
        if (pace <= 0 || pace > 30) return "--'--\"";
        int m = (int)pace;
        int s = (int)((pace - m) * 60);
        return $"{m}'{s:00}\"";
    }
}