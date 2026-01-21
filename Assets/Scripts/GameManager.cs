using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Enemy Settings")]
    public GameObject[] enemyPrefabArray;
    public float minInstantiateValue = -8f;
    public float maxInstantiateValue = 8f;
    public float enemyDestroyTime = 10f;
    public float currentEnemySpeed = 3f;

    [Header("Particle Effects")]
    public GameObject explosion;
    public GameObject muzzleFlash;

    [Header("UI Panels")]
    public GameObject startMenu;
    public GameObject pauseMenu;

    private bool isSpawning = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        startMenu.SetActive(true);
        pauseMenu.SetActive(false);
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseGame(true);
        }
    }

    // ---------------- ENEMY SPAWNING ----------------

    public void UpdateSpawnSettings(GameObject[] enemies, float interval, float enemySpeed)
    {
        StopSpawning();

        if (enemies != null && enemies.Length > 0)
        {
            enemyPrefabArray = enemies;
        }

        currentEnemySpeed = enemySpeed;

        isSpawning = true;
        InvokeRepeating(nameof(InstantiateEnemy), 0.5f, interval);
    }

    public void StopSpawning()
    {
        isSpawning = false;
        CancelInvoke(nameof(InstantiateEnemy));
    }

    void InstantiateEnemy()
    {
        if (!isSpawning || enemyPrefabArray == null || enemyPrefabArray.Length == 0)
            return;

        GameObject enemyToSpawn = enemyPrefabArray[Random.Range(0, enemyPrefabArray.Length)];

        Vector3 enemyPos = new Vector3(
            Random.Range(minInstantiateValue, maxInstantiateValue),
            6f,
            0f
        );

        GameObject enemy = Instantiate(
            enemyToSpawn,
            enemyPos,
            Quaternion.Euler(0f, 0f, 180f)
        );

        EnemyController controller = enemy.GetComponent<EnemyController>();
        if (controller != null)
        {
            controller.speed = currentEnemySpeed;
        }

        Destroy(enemy, enemyDestroyTime);
    }

    // ---------------- GAME FLOW ----------------

    public void StartGameButton()
    {
        startMenu.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false; // Ensure music starts when game starts

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.StartGame();
        }
    }

    public void PlayerDied()
    {
        StopSpawning();

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.PlayerDied();
        }
    }

    // THIS IS THE ONLY VERSION OF PAUSEGAME YOU NEED
    public void PauseGame(bool isPaused)
    {
        pauseMenu.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;

        // This handles the background music
        AudioListener.pause = isPaused;
    }

    public void ResumeGame()
    {
        PauseGame(false);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}