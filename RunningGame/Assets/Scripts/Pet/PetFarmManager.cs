using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PetFarmManager : MonoBehaviour
{
    public static PetFarmManager Instance { get; private set; }

    [Header("펫 프리팹")]
    [SerializeField] private GameObject petPrefab;

    [Header("펫 농장 부모")]
    [SerializeField] private RectTransform farmParent;

    private List<GameObject> spawnedPets = new List<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        SpawnPets();
    }

    // 보유한 펫 스폰
    public void SpawnPets()
    {
        foreach (GameObject pet in spawnedPets)
        {
            Destroy(pet);
        }
        spawnedPets.Clear();

        if (PetManager.Instance == null) return;

        foreach (OwnedPet ownedPet in PetManager.Instance.SaveData.ownedPets)
        {
            if (ownedPet.isVisible)
            {
                SpawnPet(ownedPet);
            }
        }
    }

    private void SpawnPet(OwnedPet ownedPet)
    {
        if (petPrefab == null) return;

        GameObject petObj = Instantiate(petPrefab, farmParent);
        RectTransform rt = petObj.GetComponent<RectTransform>();

        rt.anchoredPosition = new Vector2(
            Random.Range(-400f, 400f),
            Random.Range(-700f, 700f)
        );

        PetController controller = petObj.GetComponent<PetController>();
        if (controller != null)
        {
            PetData data = PetManager.Instance.GetPetData(ownedPet.petName);
            controller.petData = data;
            controller.level = ownedPet.level;
            controller.UpdateSprite();
        }

        spawnedPets.Add(petObj);
    }
}