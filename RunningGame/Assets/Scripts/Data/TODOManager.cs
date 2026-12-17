using System;
using System.Collections.Generic;
using UnityEngine;

public class TODOManager : MonoBehaviour
{
    public static TODOManager Instance { get; private set; }

    private const string SaveKey = "TODOData";
    public TODOSaveData SaveData { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadData();
        CheckMidnight();
    }

    // 자정 체크
    private void CheckMidnight()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");

        if (SaveData.lastDate == today) return;
        if (SaveData.lastDate == "")
        {
            SaveData.lastDate = today;
            SaveTODO();
            return;
        }

        Debug.Log("날짜 바뀜! TO-DO 초기화!");

        List<TODOItem> newList = new List<TODOItem>();

        foreach (TODOItem item in SaveData.items)
        {
            if (item.isRepeat)
            {
                // 반복 항목 → 미완료로 초기화
                item.isComplete = false;
                newList.Add(item);
            }
            // 일반 항목은 완료/미완료 상관없이 삭제
        }

        SaveData.items = newList;
        SaveData.lastDate = today;
        SaveTODO();
    }

    // TO-DO 추가
    public bool AddTODO(string content, int rewardRP, bool isRepeat)
    {
        if (SaveData.items.Count >= 6)
        {
            Debug.Log("최대 6개까지 추가 가능!");
            return false;
        }

        TODOItem newItem = new TODOItem(content, rewardRP, isRepeat);
        SaveData.items.Add(newItem);
        SaveTODO();
        Debug.Log($"TO-DO 추가! {content}");
        return true;
    }

    // TO-DO 완료
    public void CompleteTODO(string id)
    {
        TODOItem item = GetItem(id);
        if (item == null) return;
        if (item.isComplete) return;

        item.isComplete = true;

        // RP 지급
        PetManager.Instance.SaveData.runningPoints += item.rewardRP;
        Debug.Log($"TO-DO 완료! RP +{item.rewardRP}");

        SaveTODO();
    }

    // TO-DO 삭제
    public void DeleteTODO(string id)
    {
        TODOItem item = GetItem(id);
        if (item == null) return;

        SaveData.items.Remove(item);
        SaveTODO();
        Debug.Log($"TO-DO 삭제!");
    }

    // TO-DO 수정
    public void UpdateTODO(string id, string content, int rewardRP, bool isRepeat)
    {
        TODOItem item = GetItem(id);
        if (item == null) return;

        item.content = content;
        item.rewardRP = rewardRP;
        item.isRepeat = isRepeat;
        SaveTODO();
    }

    // ID로 아이템 찾기
    public TODOItem GetItem(string id)
    {
        return SaveData.items.Find(x => x.id == id);
    }

    // 전체 목록
    public List<TODOItem> GetAllItems()
    {
        return SaveData.items;
    }

    // 저장
    public void SaveTODO()
    {
        string json = JsonUtility.ToJson(SaveData);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    // 불러오기
    private void LoadData()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            SaveData = JsonUtility.FromJson<TODOSaveData>(json);
        }
        else
        {
            SaveData = new TODOSaveData();
        }
    }

    private void OnApplicationQuit()
    {
        SaveTODO();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause) SaveTODO();
    }
}