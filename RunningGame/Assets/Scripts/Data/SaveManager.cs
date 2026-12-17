using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private const string SaveKey = "RunningRecords";
    private RunningRecordList recordList = new RunningRecordList();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadRecords();
    }

    // 런닝 기록 저장
    public void SaveRecord(RunningRecord record)
    {
        recordList.records.Add(record);
        string json = JsonUtility.ToJson(recordList);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
        Debug.Log($"기록 저장 완료! 총 {recordList.records.Count}개");
    }

    // 기록 불러오기
    public void LoadRecords()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            recordList = JsonUtility.FromJson<RunningRecordList>(json);
            Debug.Log($"기록 불러오기 완료! 총 {recordList.records.Count}개");
        }
    }

    // 전체 기록 반환
    public List<RunningRecord> GetAllRecords()
    {
        return recordList.records;
    }

    // 최근 기록 반환
    public RunningRecord GetLastRecord()
    {
        if (recordList.records.Count == 0) return null;
        return recordList.records[recordList.records.Count - 1];
    }

    // 현재 런닝 데이터로 기록 생성 후 저장
    public void SaveCurrentRun()
    {
        RunningRecord record = new RunningRecord();
        record.totalDistance = RunningManager.Instance.TotalDistance;
        record.totalTime = RunningManager.Instance.ElapsedTime;
        record.avgSpeed = RunningManager.Instance.CurrentSpeed;
        record.avgPace = RunningManager.Instance.AveragePace;
        record.calories = RunningManager.Instance.Calories;
        record.route = RunningManager.Instance.Route;

        SaveRecord(record);
    }
}