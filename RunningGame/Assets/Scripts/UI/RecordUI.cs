using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RecordUI : MonoBehaviour
{
    [Header("패널")]
    [SerializeField] private GameObject recordPanel;

    [Header("버튼")]
    [SerializeField] private Button recordButton;
    [SerializeField] private Button closeButton;

    [Header("스크롤뷰")]
    [SerializeField] private Transform content;

    [Header("프리팹")]
    [SerializeField] private GameObject recordItemPrefab;

    private List<GameObject> spawnedItems = new List<GameObject>();

    private void Start()
    {
        recordButton.onClick.AddListener(OpenRecord);
        closeButton.onClick.AddListener(CloseRecord);
        recordPanel.SetActive(false);
    }

    // 기록 화면 열기
    private void OpenRecord()
    {
        recordPanel.SetActive(true);
        LoadRecords();
    }

    // 기록 화면 닫기
    private void CloseRecord()
    {
        recordPanel.SetActive(false);
    }

    // 기록 불러오기
    private void LoadRecords()
    {
        // 기존 아이템 삭제
        foreach (GameObject item in spawnedItems)
        {
            Destroy(item);
        }
        spawnedItems.Clear();

        if (SaveManager.Instance == null) return;

        List<RunningRecord> records = SaveManager.Instance.GetAllRecords();
        Debug.Log($"화면에 표시할 기록 수: {records.Count}");  // 추가!

        if (records.Count == 0)
        {
            // 기록 없을 때
            GameObject item = Instantiate(recordItemPrefab, content);
            TextMeshProUGUI[] texts = item.GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length > 0) texts[0].text = "기록이 없습니다!";
            spawnedItems.Add(item);
            return;
        }

        // 최신 기록부터 표시
        for (int i = records.Count - 1; i >= 0; i--)
        {
            RunningRecord record = records[i];
            GameObject item = Instantiate(recordItemPrefab, content);
            RecordItem recordItem = item.GetComponent<RecordItem>();
            if (recordItem != null)
            {
                recordItem.SetRecord(record);
            }
            spawnedItems.Add(item);
        }
    }
}