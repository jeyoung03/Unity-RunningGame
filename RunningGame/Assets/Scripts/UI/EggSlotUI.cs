using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EggSlotUI : MonoBehaviour
{
    [Header("UI 요소")]
    [SerializeField] private Image eggImage;
    [SerializeField] private TextMeshProUGUI eggNameText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private Button actionButton;
    [SerializeField] private TextMeshProUGUI actionButtonText;

    private int eggIndex = -1;
    private HatcheryUI hatcheryUI;
    private bool isEmpty = true;

    private void Start()
    {
        actionButton.onClick.AddListener(OnActionButton);
    }




    // 알 설정
    public void SetEgg(OwnedEgg egg, int index, HatcheryUI ui)
    {
        eggIndex = index;
        hatcheryUI = ui;
        isEmpty = false;

        gameObject.SetActive(true);
        eggNameText.text = egg.eggName;

        // 알 이미지 설정
        EggData eggData = PetManager.Instance.GetEggData(egg.eggName);
        if (eggData != null && eggData.eggSprite != null)
            eggImage.sprite = eggData.eggSprite;
    }

    // 빈 슬롯
    public void SetEmpty()
    {
        isEmpty = true;
        eggIndex = -1;
        gameObject.SetActive(true);
        eggNameText.text = "비어있음";
        timeText.text = "";
        actionButtonText.text = "+";
    }

    // 버튼 클릭
    private void OnActionButton()
    {
        if (isEmpty) return;
        if (eggIndex < 0) return;

        OwnedEgg egg = PetManager.Instance.SaveData.ownedEggs[eggIndex];

        // 부화 완료된 알
        if (egg.remainingTime <= 0)
        {
            OwnedPet newPet = PetManager.Instance.HatchEgg(eggIndex);
            if (newPet != null)
            {
                Debug.Log($"펫 획득! {newPet.petName}");
                hatcheryUI.UpdateUI();


                PetFarmManager.Instance.SpawnPets();
            }
            return;
        }

        // RP로 시간 차감 (100RP = 10분 차감)
        float rpToUse = 100f;
        if (PetManager.Instance.SaveData.runningPoints >= rpToUse)
        {
            PetManager.Instance.UsePointsForEgg(eggIndex, rpToUse);
            hatcheryUI.UpdateUI();
            Debug.Log($"RP 사용! 100RP → 10분 차감");
        }
        else
        {
            Debug.Log("RP가 부족해요!");
        }
    }

    // 시간 포맷 (초 → 00:00)
    private string FormatTime(float seconds)
    {
        int m = (int)(seconds / 60);
        int s = (int)(seconds % 60);
        return $"{m:00}:{s:00}";
    }

    public void UpdateTime()
    {
        if (isEmpty) return;
        if (eggIndex < 0) return;
        if (PetManager.Instance == null) return;
        if (eggIndex >= PetManager.Instance.SaveData.ownedEggs.Count) return;

        OwnedEgg egg = PetManager.Instance.SaveData.ownedEggs[eggIndex];

        if (egg.remainingTime > 0)
        {
            timeText.text = $"남은시간 : {FormatTime(egg.remainingTime)}";
            actionButtonText.text = "RP 사용";
        }
        else
        {
            timeText.text = "부화 완료!";
            actionButtonText.text = "부화!";
        }
    }
}