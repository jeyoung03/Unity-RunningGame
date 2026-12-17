using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    private const string SaveKey = "PlayerData";
    public PlayerData Data { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadPlayer();
    }

    // 런닝 종료 후 경험치 추가
    public void AddExpFromRun(float distanceKm, float timeSeconds)
    {
        int expFromDistance = (int)(distanceKm * 100);   // 1km = 100 exp
        int expFromTime = (int)(timeSeconds / 60f * 10); // 1분 = 10 exp
        int totalExp = expFromDistance + expFromTime;

        Data.currentExp += totalExp;
        Data.totalExp += totalExp;
        Data.totalDistance += distanceKm;
        Data.totalRunCount++;

        Debug.Log($"경험치 획득! +{totalExp} exp (거리:{expFromDistance} + 시간:{expFromTime})");

        // 레벨업 체크
        CheckLevelUp();
        SavePlayer();
    }

    // 레벨업 체크
    private void CheckLevelUp()
    {
        while (Data.CanLevelUp())
        {
            Data.currentExp -= Data.ExpToNextLevel();
            Data.level++;
            Debug.Log($"레벨업! 현재 레벨: {Data.level}");
        }
    }

    // 저장
    private void SavePlayer()
    {
        string json = JsonUtility.ToJson(Data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
        Debug.Log("플레이어 저장 완료!");
    }

    // 불러오기
    private void LoadPlayer()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            Data = JsonUtility.FromJson<PlayerData>(json);
            Debug.Log($"플레이어 불러오기! 레벨:{Data.level} 경험치:{Data.currentExp}");
        }
        else
        {
            Data = new PlayerData();
            Debug.Log("새 플레이어 생성!");
        }
    }
}