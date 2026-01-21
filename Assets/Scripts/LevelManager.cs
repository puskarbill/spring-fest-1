using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Level Setup")]
    public LevelData[] allLevels;
    private int currentLevelIndex = 0;

    [Header("UI References")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI killCountText;
    public GameObject victoryPanel;
    public GameObject defeatPanel;
    public GameObject levelUI;

    [Header("Background")]
    public SpriteRenderer backgroundRenderer;

    [Header("Player Setup")]
    public GameObject playerPrefab;
    public Vector3 playerStartPosition = new Vector3(0, -3.41f, 0);

    private GameObject currentPlayer;
    private LevelData currentLevel;
    private float timeRemaining;
    private int enemiesKilled;
    private bool levelActive = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
        if (!levelActive) return;

        timeRemaining -= Time.deltaTime;
        UpdateUI();

        if (timeRemaining <= 0 || enemiesKilled >= currentLevel.enemiesToKill)
        {
            LevelComplete();
        }
    }

    // ---------------- GAME FLOW ----------------

    public void StartGame()
    {
        currentLevelIndex = 0;
        LoadLevel(currentLevelIndex);
    }

    void LoadLevel(int index)
    {
        if (index >= allLevels.Length)
        {
            GameComplete();
            return;
        }

        ClearEnemies();
        ClearMissiles();
        ResetPlayer();

        currentLevelIndex = index;
        currentLevel = allLevels[index];

        enemiesKilled = 0;
        timeRemaining = currentLevel.survivalTime;
        levelActive = true;

        if (backgroundRenderer != null)
        {
            backgroundRenderer.color = currentLevel.backgroundColor;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateSpawnSettings(
                currentLevel.enemyPrefabs,
                currentLevel.spawnInterval,
                currentLevel.enemySpeed
            );
        }

        levelUI.SetActive(true);
        UpdateUI();
    }

    // ---------------- UI ----------------

    void UpdateUI()
    {
        if (levelText)
            levelText.text = $"Level {currentLevel.levelNumber}";

        if (timeText)
            timeText.text = $"Time: {Mathf.CeilToInt(timeRemaining)}";

        if (killCountText)
            killCountText.text = $"Kills: {enemiesKilled}/{currentLevel.enemiesToKill}";
    }

    // ---------------- EVENTS ----------------

    public void AddKill()
    {
        enemiesKilled++;
    }

    public void PlayerDied()
    {
        levelActive = false;

        if (GameManager.Instance != null)
            GameManager.Instance.StopSpawning();

        defeatPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void LevelComplete()
    {
        levelActive = false;

        if (GameManager.Instance != null)
            GameManager.Instance.StopSpawning();

        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void NextLevel()
    {
        victoryPanel.SetActive(false);
        Time.timeScale = 1f;
        LoadLevel(currentLevelIndex + 1);
    }

    public void RestartLevel()
    {
        defeatPanel.SetActive(false);
        Time.timeScale = 1f;
        LoadLevel(currentLevelIndex);
    }

    void GameComplete()
    {
        Debug.Log("🎉 GAME COMPLETED!");
        Time.timeScale = 0f;
    }

    // ---------------- HELPERS ----------------

    void ResetPlayer()
    {
        if (currentPlayer == null)
        {
            currentPlayer = Instantiate(
                playerPrefab,
                playerStartPosition,
                Quaternion.identity
            );
        }
        else
        {
            currentPlayer.transform.position = playerStartPosition;
            currentPlayer.SetActive(true);
        }
    }

    void ClearEnemies()
    {
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
            Destroy(e);
    }

    void ClearMissiles()
    {
        foreach (GameObject m in GameObject.FindGameObjectsWithTag("Missile"))
            Destroy(m);
    }
}