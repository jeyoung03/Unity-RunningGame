using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PetInfoUI : MonoBehaviour
{
    [Header("패널")]
    [SerializeField] private GameObject petInfoPanel;

    [Header("스크롤뷰")]
    [SerializeField] private Transform content;

    [Header("프리팹")]
    [SerializeField] private GameObject petInfoItemPrefab;

    private List<GameObject> spawnedItems = new List<GameObject>();

    private void Start()
    {
        UpdateUI();
    }

    // UI 업데이트
    public void UpdateUI()
    {
        foreach (GameObject item in spawnedItems)
            Destroy(item);
        spawnedItems.Clear();

        if (PetManager.Instance == null) return;

        if (PetManager.Instance.SaveData.ownedPets.Count == 0)
        {
            Debug.Log("보유한 펫이 없습니다!");
            return;
        }

        foreach (OwnedPet pet in PetManager.Instance.SaveData.ownedPets)
        {
            GameObject obj = Instantiate(petInfoItemPrefab, content);
            PetInfoItemUI itemUI = obj.GetComponent<PetInfoItemUI>();
            if (itemUI != null)
                itemUI.SetPet(pet, this);
            spawnedItems.Add(obj);
        }
    }
}