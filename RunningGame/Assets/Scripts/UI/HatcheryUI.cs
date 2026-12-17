using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HatcheryUI : MonoBehaviour
{
    [Header("패널")]
    [SerializeField] private GameObject hatcheryPanel;
    [SerializeField] private GameObject blockPanel;
 
    [Header("텍스트")]
    [SerializeField] private TextMeshProUGUI pointsText;

    [Header("버튼")]
    [SerializeField] private Button hatcheryButton;
    [SerializeField] private Button closeButton;

    [Header("알 슬롯")]
    [SerializeField] private EggSlotUI[] eggSlots; 

    private void Start()
    {
        hatcheryButton.onClick.AddListener(OpenHatchery);
        closeButton.onClick.AddListener(CloseHatchery);
        hatcheryPanel.SetActive(false);
    }

    // 부화장 열기
    private void OpenHatchery()
    {
        blockPanel.SetActive(true);
        hatcheryPanel.SetActive(true);
        UpdateUI();
    }

    // 부화장 닫기
    private void CloseHatchery()
    {
        blockPanel.SetActive(false);
        hatcheryPanel.SetActive(false);
    }

    private void Update()
    {
        if (!hatcheryPanel.activeSelf) return;
        if (PetManager.Instance == null) return;

        for (int i = 0; i < eggSlots.Length; i++)
        {
            if (i < PetManager.Instance.SaveData.ownedEggs.Count)
            {
                eggSlots[i].UpdateTime();
            }
        }
    }

    // UI 업데이트
    public void UpdateUI()
    {
        Debug.Log($"알 개수: {PetManager.Instance.SaveData.ownedEggs.Count}");
        Debug.Log($"슬롯 개수: {eggSlots.Length}");
        if (PetManager.Instance == null) return;

        pointsText.text = $"보유 RP : {PetManager.Instance.SaveData.runningPoints:F0}";

        // 슬롯 업데이트
        for (int i = 0; i < eggSlots.Length; i++)
        {
            if (i < PetManager.Instance.SaveData.ownedEggs.Count)
            {
                eggSlots[i].SetEgg(PetManager.Instance.SaveData.ownedEggs[i], i, this);
            }
            else
            {
                eggSlots[i].SetEmpty();
            }
        }
    }
}