using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TODOUI : MonoBehaviour
{
    [Header("패널")]
    [SerializeField] private GameObject todoPanel;
    [SerializeField] private GameObject addPopup;

    [Header("버튼")]
    [SerializeField] private Button todoButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button addButton;

    [Header("텍스트")]
    [SerializeField] private TextMeshProUGUI rpText;
    [SerializeField] private TextMeshProUGUI MainrpText;

    [Header("스크롤뷰")]
    [SerializeField] private Transform content;

    [Header("프리팹")]
    [SerializeField] private GameObject todoItemPrefab;

    [Header("AddPopup 요소")]
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Slider rpSlider;
    [SerializeField] private TextMeshProUGUI rpSliderText;
    [SerializeField] private Toggle repeatToggle;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    private List<GameObject> spawnedItems = new List<GameObject>();

    private void Start()
    {
        todoButton.onClick.AddListener(OpenTODO);
        closeButton.onClick.AddListener(CloseTODO);
        addButton.onClick.AddListener(OpenAddPopup);
        confirmButton.onClick.AddListener(OnConfirm);
        cancelButton.onClick.AddListener(CloseAddPopup);

        rpSlider.onValueChanged.AddListener(OnSliderChanged);
        rpSlider.minValue = 10;
        rpSlider.maxValue = 50;
        rpSlider.value = 10;

        todoPanel.SetActive(false);
        addPopup.SetActive(false);
    }

    // TO-DO 화면 열기
    private void OpenTODO()
    {
        todoPanel.SetActive(true);
        UpdateUI();
    }

    // TO-DO 화면 닫기
    private void CloseTODO()
    {
        todoPanel.SetActive(false);
        addPopup.SetActive(false);
    }

    // 추가 팝업 열기
    private void OpenAddPopup()
    {
        if (TODOManager.Instance.SaveData.items.Count >= 6)
        {
            Debug.Log("최대 6개까지 추가 가능!");
            return;
        }
        inputField.text = "";
        rpSlider.value = 10;
        repeatToggle.isOn = false;
        addPopup.SetActive(true);
    }

    // 추가 팝업 닫기
    private void CloseAddPopup()
    {
        addPopup.SetActive(false);
    }

    // 슬라이더 변경
    private void OnSliderChanged(float value)
    {
        rpSliderText.text = $"RP : {(int)value}";
    }

    // 확인 버튼
    private void OnConfirm()
    {
        if (inputField.text == "")
        {
            Debug.Log("내용을 입력해주세요!");
            return;
        }

        bool success = TODOManager.Instance.AddTODO(
            inputField.text,
            (int)rpSlider.value,
            repeatToggle.isOn
        );

        if (success)
        {
            CloseAddPopup();
            UpdateUI();
        }
    }

    // UI 업데이트
    public void UpdateUI()
    {
        // RP 표시
        if (PetManager.Instance != null)
            rpText.text = $"{PetManager.Instance.SaveData.runningPoints:F0} RP";
            MainrpText.text = $"{PetManager.Instance.SaveData.runningPoints:F0} RP";

        // 추가 버튼 활성화 여부
        addButton.interactable = TODOManager.Instance.SaveData.items.Count < 6;

        // 기존 아이템 삭제
        foreach (GameObject item in spawnedItems)
            Destroy(item);
        spawnedItems.Clear();

        // TO-DO 아이템 생성
        foreach (TODOItem item in TODOManager.Instance.GetAllItems())
        {
            GameObject obj = Instantiate(todoItemPrefab, content);
            TODOItemUI itemUI = obj.GetComponent<TODOItemUI>();
            if (itemUI != null)
                itemUI.SetItem(item, this);
            spawnedItems.Add(obj);
        }
    }
}