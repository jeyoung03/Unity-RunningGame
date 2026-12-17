using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PetInfoItemUI : MonoBehaviour
{
    [SerializeField] private Image petImage;
    [SerializeField] private TextMeshProUGUI petNameText;
    [SerializeField] private TextMeshProUGUI petLevelText;
    [SerializeField] private Button visibleButton;
    [SerializeField] private Button releaseButton;
    [SerializeField] private TextMeshProUGUI visibleButtonText;

    private OwnedPet ownedPet;
    private PetInfoUI petInfoUI;

    private void Start()
    {
        visibleButton.onClick.AddListener(OnVisibleButton);
        releaseButton.onClick.AddListener(OnReleaseButton);
    }

    public void SetPet(OwnedPet pet, PetInfoUI ui)
    {
        this.ownedPet = pet;
        this.petInfoUI = ui;

   
        petNameText.text = pet.petName;


        petLevelText.text = $"Lv. {pet.level}";

        PetData petData = PetManager.Instance.GetPetData(pet.petName);
        if (petData != null)
        {
            Sprite sprite = petData.GetSprite(pet.level);
            if (sprite != null)
                petImage.sprite = sprite;
        }

        UpdateVisibleButton();
    }

    private void OnVisibleButton()
    {
        ownedPet.isVisible = !ownedPet.isVisible;
        PetManager.Instance.SaveData.runningPoints = PetManager.Instance.SaveData.runningPoints; // 저장 트리거
        PetFarmManager.Instance.SpawnPets();
        UpdateVisibleButton();
    }

    // 방생 버튼
    private void OnReleaseButton()
    {
        PetManager.Instance.SaveData.ownedPets.Remove(ownedPet);
        PetFarmManager.Instance.SpawnPets();
        petInfoUI.UpdateUI();
        Debug.Log($"{ownedPet.petName} 방생");
    }

    private void UpdateVisibleButton()
    {
        visibleButtonText.text = ownedPet.isVisible ? "숨기기" : "보이기";
    }
}