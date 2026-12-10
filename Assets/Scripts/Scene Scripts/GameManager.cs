using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    // Complete each section marked TODO.

    [Header("Screens")]
    public GameObject inGameScreen;
    public GameObject gameOverScreen;
    public GameObject gameOver1Screen;
    public GameObject gameWinScreen;

    public Timer timer;
    public PlayerMoney playerMoney;

    [Header("Game Over Text")]
    public TextMeshProUGUI killText;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI kill1Text;
    public TextMeshProUGUI coins1Text;
    public TextMeshProUGUI kill2Text;
    public TextMeshProUGUI coins2Text;

    [Header("Settings")]
    public bool pauseOnDeath = true;

    [Header("Spawner Tracking")]
    public int spawnerCount = 0;

    public GameObject musicPlayer;

    [Header("Debug")]
    public bool enableDebugKeys = true;
    public bool showDebugLogs = true;

    public Key addSpawnerKey = Key.Equals;
    public Key removeSpawnerKey = Key.Minus;
    public Key gameOverKey = Key.G;

    private bool gameIsOver = false;

    private void Start()
    {
        // Make sure the game is running at normal speed.
        Time.timeScale = 1f;

        // TODO: Call the function that hides the Game Over screen.
        ShowGameOverScreen(false);


        // TODO: Call the function that shows the In Game screen.

        ShowInGameScreen(true);

        // TODO: If debug logs are enabled, print the starting spawner count.
        if (showDebugLogs == true)
        {
            Debug.Log(spawnerCount + "Spawners");
        }

    }

    private void Update()
    {
        HandleDebugInput();
    }

    private void HandleDebugInput()
    {
        if (enableDebugKeys == false)
        {
            return;
        }

        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current[addSpawnerKey].wasPressedThisFrame)
        {
            // TODO: Call the function that adds a spawner.
            AddSpawner();

        }

        if (Keyboard.current[removeSpawnerKey].wasPressedThisFrame)
        {
            // TODO: Call the function that removes a spawner.
            RemoveSpawner();

        }

        if (Keyboard.current[gameOverKey].wasPressedThisFrame)
        {
            // TODO: Call the GameOver function.
            GameOver();

        }
    }

    public void GameOver()
    {
        // TODO: Check whether the game is already over.
        // If it is, stop this function.

        if (gameIsOver)
        {
            return;
        }

        // TODO: Set gameIsOver to true.
        gameIsOver = true;

        StopMusic();
        // TODO: Hide the In Game screen.

        ShowInGameScreen(false);

        // TODO: Show the Game Over screen.

        ShowGameOverScreen(true);
        
        // TODO: Check whether pauseOnDeath is true.
        // If it is, pause the game by setting Time.timeScale to 0.
        if (pauseOnDeath == true)
        {
            Time.timeScale = 0;
        }


        // TODO: If debug logs are enabled, print "GameManager: Game Over.".
        if (showDebugLogs == true)
        {
            Debug.Log("Gamemanager: Game over you suck");
        }

    }
    public void GameOver1()
    {
        // TODO: Check whether the game is already over.
        // If it is, stop this function.

        if (gameIsOver)
        {
            return;
        }

        // TODO: Set gameIsOver to true.
        gameIsOver = true;

        StopMusic();
        // TODO: Hide the In Game screen.

        ShowInGameScreen(false);

        // TODO: Show the Game Over screen.

        ShowGameOver1Screen(true);

        // TODO: Check whether pauseOnDeath is true.
        // If it is, pause the game by setting Time.timeScale to 0.
        if (pauseOnDeath == true)
        {
            Time.timeScale = 0;
        }


        // TODO: If debug logs are enabled, print "GameManager: Game Over.".
        if (showDebugLogs == true)
        {
            Debug.Log("Gamemanager: Game over you suck");
        }

    }
    public void Victory()
    {
        // TODO: Check whether the game is already over.
        // If it is, stop this function.

        if (gameIsOver)
        {
            return;
        }

        // TODO: Set gameIsOver to true.
        gameIsOver = true;

        StopMusic();
        // TODO: Hide the In Game screen.

        ShowInGameScreen(false);

        // TODO: Show the Game Over screen.

        ShowGameWinScreen(true);

        // TODO: Check whether pauseOnDeath is true.
        // If it is, pause the game by setting Time.timeScale to 0.
        if (pauseOnDeath == true)
        {
            Time.timeScale = 0;
        }


        // TODO: If debug logs are enabled, print "GameManager: Game Over.".
        if (showDebugLogs == true)
        {
            Debug.Log("Gamemanager: Game over you suck");
        }

    }

    public void ShowGameOverScreen(bool enabled)
    {
        // TODO: Check that gameOverScreen is not null.
        // If it exists, use SetActive and pass in enabled.
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(enabled);
            if (timer.timePassed >= 60)
            {
                int minutes = Mathf.FloorToInt(timer.timePassed / 60);
                int seconds = Mathf.FloorToInt(timer.timePassed % 60);
                if (seconds > 10)
                {
                    string time = minutes + ":" + seconds;
                    killText.text = string.Format("Time Survived: " + time + " minutes");
                }
                else
                {
                    string time = minutes + ":0" + seconds;
                    killText.text = string.Format("Time Survived: " + time + " minutes");
                }

                
            }
            else
                killText.text = string.Format("Time Survived: " + Mathf.FloorToInt(timer.timePassed) + " seconds");
            coinsText.text = "Kills: " + playerMoney.currentMoney;

        }

    }
    public void ShowGameOver1Screen(bool enabled)
    {
        // TODO: Check that gameOverScreen is not null.
        // If it exists, use SetActive and pass in enabled.
        if (gameOver1Screen != null)
        {
            gameOver1Screen.SetActive(enabled);
            if (timer.timePassed >= 60)
            {
                int minutes = Mathf.FloorToInt(timer.timePassed / 60);
                int seconds = Mathf.FloorToInt(timer.timePassed % 60);
                if (seconds > 10)
                {
                    string time = minutes + ":" + seconds;
                    kill1Text.text = string.Format("Time Survived: " + time + " minutes");
                }
                else
                {
                    string time = minutes + ":0" + seconds;
                    kill1Text.text = string.Format("Time Survived: " + time + " minutes");
                }


            }
            else
                kill1Text.text = string.Format("Time Survived: " + Mathf.FloorToInt(timer.timePassed) + " seconds");
            coins1Text.text = "Kills: " + playerMoney.currentMoney;
        }


    }
    public void ShowGameWinScreen(bool enabled)
    {
        // TODO: Check that gameOverScreen is not null.
        // If it exists, use SetActive and pass in enabled.
        if (gameWinScreen != null)
        {
            gameWinScreen.SetActive(enabled);
            if (timer.timePassed >= 60)
            {
                int minutes = Mathf.FloorToInt(timer.timePassed / 60);
                int seconds = Mathf.FloorToInt(timer.timePassed % 60);
                if (seconds > 10)
                {
                    string time = minutes + ":" + seconds;
                    kill2Text.text = string.Format("Time Survived: " + time + " minutes");
                }
                else
                {
                    string time = minutes + ":0" + seconds;
                    kill2Text.text = string.Format("Time Survived: " + time + " minutes");
                }


            }
            else
                kill2Text.text = string.Format("Time Survived: " + Mathf.FloorToInt(timer.timePassed) + " seconds");
            coins2Text.text = "Kills: " + playerMoney.currentMoney;
        }

    }

    public void ShowInGameScreen(bool enabled)
    {
        // TODO: Check that inGameScreen is not null.
        // If it exists, use SetActive and pass in enabled.
        if (inGameScreen != null)
        {
            inGameScreen.SetActive(enabled);
        }

    }

    public void AddSpawner()
    {
        if (gameIsOver == true)
        {
            return;
        }

        // TODO: Increase spawnerCount by 1.

        spawnerCount++;

        // TODO: If debug logs are enabled, print the current spawner count.
        if (showDebugLogs == true)
        {
            Debug.Log("Spawner count " + spawnerCount);
        }

    }

    public void RemoveSpawner()
    {
        if (gameIsOver == true)
        {
            return;
        }

        // TODO: Decrease spawnerCount by 1.

        spawnerCount--;

        // TODO: Check whether spawnerCount is below 0.
        // If it is, set spawnerCount back to 0.

        if (spawnerCount < 0)
        {
            spawnerCount = 0;
        }

        // TODO: If debug logs are enabled, print the current spawner count.

        if (showDebugLogs == true)
        {
            Debug.Log("Spawner count " + spawnerCount);
        }

        // TODO: Check whether spawnerCount is 0 or less.
        // If it is, call GameOver.
        if (spawnerCount >= 0)
        {
            GameOver();
        }

    }

    // Hook this function up to the Retry UI Button.
    public void Retry()
    {
        // Make sure the game is running again.
        Time.timeScale = 1f;

        // Reload the current scene.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Hook this function up to the Main Menu UI Button.
    public void ReturnToStartMenu()
    {
        // TODO: Make sure the game is running again.

        Time.timeScale = 1f;

        // TODO: Load Scene 0.
        // Use the Retry function above as an example.
        SceneManager.LoadScene(0);

    }

    public void StopMusic()
    {
        AudioSource player = musicPlayer.GetComponent<AudioSource>();

        if (musicPlayer = null)
        { 
            Debug.LogWarning("No Audio player found to pause");
            return;
        }
        player.Stop();
    }    
}