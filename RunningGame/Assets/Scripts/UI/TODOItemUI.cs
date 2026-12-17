using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TODOItemUI : MonoBehaviour
{
    [SerializeField] private Button checkButton;
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private TextMeshProUGUI rpText;
    [SerializeField] private Button deleteButton;
    [SerializeField] private GameObject repeatIcon;

    private TODOItem item;
    private TODOUI todoUI;

    private void Start()
    {
        checkButton.onClick.AddListener(OnCheck);
        deleteButton.onClick.AddListener(OnDelete);
    }

    public void SetItem(TODOItem item, TODOUI ui)
    {
        this.item = item;
        this.todoUI = ui;

        contentText.text = item.content;
        rpText.text = $"{item.rewardRP} RP";
        repeatIcon.SetActive(item.isRepeat);

        // 완료 상태 표시
        UpdateCompleteState();
    }

    private void UpdateCompleteState()
    {
        if (item.isComplete)
        {
            checkButton.GetComponentInChildren<TextMeshProUGUI>().text = "✅";
            contentText.color = new Color(0.5f, 0.5f, 0.5f);  // 회색
        }
        else
        {
            checkButton.GetComponentInChildren<TextMeshProUGUI>().text = "○";
            contentText.color = Color.white;
        }
    }

    // 완료 버튼
    private void OnCheck()
    {
        if (item.isComplete) return;
        TODOManager.Instance.CompleteTODO(item.id);
        UpdateCompleteState();
        todoUI.UpdateUI();
    }

    // 삭제 버튼
    private void OnDelete()
    {
        TODOManager.Instance.DeleteTODO(item.id);
        todoUI.UpdateUI();
    }
}