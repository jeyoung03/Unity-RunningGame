using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using Unity.VisualScripting;

public class MainMenuUI : MonoBehaviour
{
    [Header("버튼")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button farmButton;
    [SerializeField] private Button farmCloseButton;

    [Header("버전")]
    [SerializeField] private TextMeshProUGUI versionText;

    [Header("플레이어 정보")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI expText;
    [SerializeField] private TextMeshProUGUI TitleText;

    [Header("런닝포인트")]
    [SerializeField] private TextMeshProUGUI pointsText;

    [Header("패널")]
    [SerializeField] private GameObject naviPanel;
    [SerializeField] private GameObject PetInfoPanel;


    private void Start()
    {
        startButton.onClick.AddListener(OnStartButton); //클릭하면 실행
        farmButton.onClick.AddListener(OnFarmButton);
        farmCloseButton.onClick.AddListener(OnFarmCloseButton);
        UpdateUI();
        versionText.text = "version: " + Application.version;
    }

    private void UpdateUI()
    {
        if (PlayerManager.Instance == null) return;

        PlayerData data = PlayerManager.Instance.Data;
        levelText.text = $"Lv. {data.level}";
        expText.text = $"{data.currentExp} / {data.ExpToNextLevel()} exp";

        if (PetManager.Instance != null)
            pointsText.text = $"{PetManager.Instance.SaveData.runningPoints:F0} RP";
    }

    private void OnStartButton()
    {
        SceneLoader.Instance.LoadRunning();
    }




    private void OnFarmButton()
    {
       naviPanel.SetActive(false);
       farmCloseButton.gameObject.SetActive(true);
       levelText.gameObject.SetActive(false);
       expText.gameObject.SetActive(false);
       pointsText.gameObject.SetActive(false);
        TitleText.gameObject.SetActive(false);
        PetInfoPanel.SetActive(true);
    }

    private void OnFarmCloseButton()
    {
        naviPanel.SetActive(true);
        farmCloseButton.gameObject.SetActive(false);
        levelText.gameObject.SetActive(true);
        expText.gameObject.SetActive(true);
        pointsText.gameObject.SetActive(true);
        TitleText.gameObject.SetActive(true);
        PetInfoPanel.SetActive(false);
    }

}