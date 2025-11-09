using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private GameObject gameMenuUI;
    [SerializeField] private GameObject gameOverUI;
    public static event Action OnGameOver;
    [SerializeField] public GameObject canvas;
    public void TriggerGameOver()
    {
        Time.timeScale = 0f;
        gameOverUI.SetActive(true);
        OnGameOver?.Invoke();
        canvas.SetActive(false);
    }
    public void Awake()
    {
        Instance = this;
    }
    public void RestartGame()
    {
        Debug.Log("выполняется метод перезагрущки сцены");
        Time.timeScale = 1f;
        SceneManager.LoadScene("EndlessWave");
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    public void StartNormalDifficulty()
    {
        Debug.Log("Пытается загурзить сцену");
        SceneManager.LoadScene("EndlessWave", LoadSceneMode.Single);
        Time.timeScale = 1f;
        WaveController.amountToKillForBoss = 10;
        WaveController.cooldown = 5f;
        Debug.Log("Пытается загурзить сцену");
    }
    public void StartHardDifficulty()
    {
        SceneManager.LoadScene("EndlessWave", LoadSceneMode.Single);
        Time.timeScale = 1f;
        WaveController.amountToKillForBoss = 5;
        WaveController.cooldown = 3f;
    }
    public void StartBossOnly()
    {
        SceneManager.LoadScene("EndlessWave", LoadSceneMode.Single);
        Time.timeScale = 1f;
        WaveController.amountToKillForBoss = 0;
        WaveController.cooldown = 5f;
    }
    public void EnterMenu()
    {
        Time.timeScale = 0f;
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }
}