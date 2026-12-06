using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    private float timePassed = 0f;
    private float difficultyCooldown = 60f;
    private float cooldownTimer = 0f;
    private float eliteTimer = 0f;
    private float eliteCooldown = 120f;

    [Header("Enemy")]
    public EnemySpawner enemySpawner;
    public int spawnedEnemy = 1;
    public float scaleMult = 1f;
    public float xpMult = 1f;

    [Header("Debug")]
    public bool enableDebugKeys = false;
    public bool showDebugLogs = false;

    public Key debugTimeForwardKey = Key.Space;
    public int debugSeconds = 60;

    public bool showTime = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (enemySpawner == null)
            enemySpawner = GameObject.FindAnyObjectByType<EnemySpawner>();
        cooldownTimer = difficultyCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTime();
        DifficultyScale();
        HandleDebugInput();

        int minutes = Mathf.FloorToInt(timePassed / 60);
        int seconds = Mathf.FloorToInt(timePassed % 60);
        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (timePassed > 60 && timePassed < 240)
        {
            SpawnWave1();
            enemySpawner.spawnRateMult = 2f;
        }
        else if (timePassed > 240 && timePassed < 360)
        {
            enemySpawner.spawnAmount = 5;
            enemySpawner.spawnRateMult = 1.5f;
            SpawnWave2();
        }
        else if (timePassed > 360)
        {
            SpawnWave0();
            enemySpawner.spawnAmount = 7;
            enemySpawner.spawnRateMult = 2f;
        }

    }

    public void UpdateTime()
    {
        if (Time.timeScale > 0)
            timePassed += Time.deltaTime;
    }

    public void DifficultyScale()
    {
        cooldownTimer -= Time.deltaTime;
        eliteCooldown -= Time.deltaTime;

        if (cooldownTimer <= 0)
        {
            difficultyCooldown = 30f;
            cooldownTimer = difficultyCooldown;
            scaleMult += 0.1f;
            xpMult += 0.2f;
            enemySpawner.spawnRateMult += 0.1f;
            
        }
        
        if (eliteCooldown <= 0)
        {
            eliteCooldown = 60f;
            enemySpawner.SpecialSpawnEnemy();
        }

    }

    public void HandleDebugInput()
    {
        if (enableDebugKeys == false)
        {
           
            return;
        }

        if (Keyboard.current == null)
        {
            
            return;
        }
        
        // If the debug key is pressed,
        // Skip time forward by debugSeconds
        if (Keyboard.current[debugTimeForwardKey].wasPressedThisFrame)
        {
            timePassed += debugSeconds;
            if (showDebugLogs == true)
            Debug.Log("time skipped by " + debugSeconds + " seconds");
        }
    }
    private void SpawnWave0()
    {
        enemySpawner.enemy0Chance = 100;
        enemySpawner.enemy1Chance = 0;
        enemySpawner.enemy2Chance = 0;
        enemySpawner.enemy3Chance = 0;
    }

    private void SpawnWave1()
    {
        enemySpawner.enemy0Chance = 60;
        enemySpawner.enemy1Chance = 40;
        enemySpawner.enemy2Chance = 0;
        enemySpawner.enemy3Chance = 0;
    }
    private void SpawnWave2()
    {
        enemySpawner.enemy0Chance = 0;
        enemySpawner.enemy1Chance = 0;
        enemySpawner.enemy2Chance = 100;
        enemySpawner.enemy3Chance = 0;
    }
}
