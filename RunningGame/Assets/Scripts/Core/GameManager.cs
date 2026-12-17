using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 백그라운드 실행 설정
        Application.runInBackground = true;

    }

    private void Start()
    {
        
        PetManager.Instance.SaveData.runningPoints = 1000f;
        
        SceneLoader.Instance.LoadMainMenu();
    }

   
}