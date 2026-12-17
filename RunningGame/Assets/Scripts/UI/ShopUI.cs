using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [Header("상점 팝업")]
    [SerializeField] private GameObject shopPopup;
    [SerializeField] private GameObject naviPanel;

    [Header("텍스트")]
    [SerializeField] private TextMeshProUGUI pointsText;
    [SerializeField] private TextMeshProUGUI pointsTextShop;

    [Header("버튼")]
    [SerializeField] private Button shopButton;
    [SerializeField] private Button buyNormalEggButton;
    [SerializeField] private Button closeButton;

    [Header("알 데이터")]
    [SerializeField] private EggData normalEggData;

    private void Start()
    {
        shopButton.onClick.AddListener(OpenShop);
        buyNormalEggButton.onClick.AddListener(OnBuyNormalEgg);
        closeButton.onClick.AddListener(CloseShop);

        // 처음엔 팝업 닫혀있음
        shopPopup.SetActive(false);
    }

    // 상점 열기
    private void OpenShop()
    {
        shopPopup.SetActive(true);
        naviPanel.SetActive(false);
        UpdateUI();
    }

    // 상점 닫기
    private void CloseShop()
    {
        shopPopup.SetActive(false);
        naviPanel.SetActive(true);
    }

    // UI 업데이트
    private void UpdateUI()
    {
        if (PetManager.Instance == null) return;
        pointsText.text = $"{PetManager.Instance.SaveData.runningPoints:F0} RP";
        pointsTextShop.text = $"{PetManager.Instance.SaveData.runningPoints:F0} RP";
    }

    // 일반 알 구매
    private void OnBuyNormalEgg()
    {
        if (PetManager.Instance == null) return;

        float points = PetManager.Instance.SaveData.runningPoints;

        if (points < normalEggData.price)
        {
            Debug.Log("포인트가 부족해요!");
            return;
        }

        PetManager.Instance.SaveData.runningPoints -= normalEggData.price;
        PetManager.Instance.BuyEgg(normalEggData, normalEggData.price);

        Debug.Log($"일반 알 구매 완료! 남은 포인트: {PetManager.Instance.SaveData.runningPoints}");
        UpdateUI();
    }
}