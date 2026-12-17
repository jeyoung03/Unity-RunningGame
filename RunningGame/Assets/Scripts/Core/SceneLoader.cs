using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

    public void LoadRunning()
    {
        SceneManager.LoadScene("RunningScene");
    }

    public void LoadResult()
    {
        SceneManager.LoadScene("RunningResultScene");
    }

    public void LoadBoot()
    {
        SceneManager.LoadScene("BootScene");
    }
}