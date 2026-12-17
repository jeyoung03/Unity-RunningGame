using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class OwnedPet
{
    public string petName;     
    public int level;        
    public int currentExp;     
    public bool isHatched;
    public bool isVisible = true;


    public OwnedPet(string name)
    {
        petName = name;
        level = 1;
        currentExp = 0;
        isHatched = true;
    }

    // 다음 레벨 필요 경험치
    public int ExpToNextLevel()
    {
        return level * level * 50;
    }

    // 레벨업 가능 여부
    public bool CanLevelUp()
    {
        return level < 50 && currentExp >= ExpToNextLevel();
    }
}

[Serializable]
public class OwnedEgg
{
    public string eggName;        
    public float remainingTime;    
    public bool isHatching;        

    public OwnedEgg(string name, float hatchTime)
    {
        eggName = name;
        remainingTime = hatchTime;
        isHatching = false;
    }
}

[Serializable]
public class PetSaveData
{
    public List<OwnedPet> ownedPets = new List<OwnedPet>();
    public List<OwnedEgg> ownedEggs = new List<OwnedEgg>();
    public float runningPoints = 0f;   
}

public class PetManager : MonoBehaviour
{
    private float saveTimer = 0f; 
    private const float saveInterval = 10f; 
    public static PetManager Instance { get; private set; }

    private const string SaveKey = "PetData";
    public PetSaveData SaveData { get; private set; }

    [Header("펫 데이터")]
    [SerializeField] private PetData[] allPetData;     
    [SerializeField] private EggData[] allEggData;      

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadData();
    }

    private void Update()
    {
        foreach (OwnedEgg egg in SaveData.ownedEggs)
        {
            if (egg.remainingTime > 0)
            {
                egg.remainingTime -= Time.deltaTime;
            }
        }

        saveTimer += Time.deltaTime;
        if(saveTimer >= saveInterval)
        {
            saveTimer = 0f;
            SavePetData();
        }
    }


    public void AddRunningPoints(float minutes, float pace)
    {
        float points = minutes * (10 - pace);
        if (points < 0) points = 0;
        SaveData.runningPoints += points;
        Debug.Log($"런닝포인트 획득! +{points} (총 {SaveData.runningPoints})");
        SavePetData();
    }


    public bool UsePointsForEgg(int eggIndex, float points)
    {
        if (eggIndex >= SaveData.ownedEggs.Count) return false;
        if (SaveData.runningPoints < points) return false;

        SaveData.runningPoints -= points;
        SaveData.ownedEggs[eggIndex].remainingTime -= points * 6f;  

        if (SaveData.ownedEggs[eggIndex].remainingTime <= 0)
        {
            SaveData.ownedEggs[eggIndex].remainingTime = 0;
        }

        SavePetData();
        return true;
    }

    // 알 구매
    public bool BuyEgg(EggData eggData, int cost)
    {
        OwnedEgg newEgg = new OwnedEgg(eggData.eggName, eggData.hatchTime);
        newEgg.isHatching = true;
        SaveData.ownedEggs.Add(newEgg);
        Debug.Log($"알 구매! {eggData.eggName}");
        SavePetData();
        return true;
    }

    public OwnedPet HatchEgg(int eggIndex)
    {
        if (eggIndex >= SaveData.ownedEggs.Count) return null;

        OwnedEgg egg = SaveData.ownedEggs[eggIndex];
        if (egg.remainingTime > 0) return null;

        EggData eggData = GetEggData(egg.eggName);
        if (eggData == null || eggData.possiblePets.Length == 0) return null;

        int randomIndex = UnityEngine.Random.Range(0, eggData.possiblePets.Length);
        PetData petData = eggData.possiblePets[randomIndex];

        OwnedPet newPet = new OwnedPet(petData.petName);
        SaveData.ownedPets.Add(newPet);

        SaveData.ownedEggs.RemoveAt(eggIndex);

        Debug.Log($"부화 성공! {petData.petName} 획득!");
        SavePetData();
        return newPet;
    }

    public void AddPetExp(int petIndex, int exp)
    {
        if (petIndex >= SaveData.ownedPets.Count) return;

        OwnedPet pet = SaveData.ownedPets[petIndex];
        pet.currentExp += exp;

        while (pet.CanLevelUp())
        {
            pet.currentExp -= pet.ExpToNextLevel();
            pet.level++;
            Debug.Log($"{pet.petName} 레벨업! Lv.{pet.level}");
        }

        SavePetData();
    }


    public PetData GetPetData(string name)
    {
        foreach (PetData pet in allPetData)
        {
            if (pet.petName == name) return pet;
        }
        return null;
    }

    public EggData GetEggData(string name)
    {
        foreach (EggData egg in allEggData)
        {
            if (egg.eggName == name) return egg;
        }
        return null;
    }

    // 저장
    private void SavePetData()
    {
        string json = JsonUtility.ToJson(SaveData);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    // 불러오기
    private void LoadData()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            SaveData = JsonUtility.FromJson<PetSaveData>(json);
        }
        else
        {
            SaveData = new PetSaveData();
        }
    }

    private void OnApplicationQuit()
    {
        SavePetData();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause) SavePetData();  
    }
}