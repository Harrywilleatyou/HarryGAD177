using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class PlayerExperience : MonoBehaviour
{
    // Complete each section marked TODO.

    [Header("Experience")]
    public int level = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 10;
    public AudioSource audioSource;
    public AudioClip xpSound;

    [Header("XP UI")]
    public Slider xpSlider;
    public bool useXpSlider = true;

    [Header("Level UI")]
    public TextMeshProUGUI levelText;
    public bool useLevelText = true;
    public LevelMenu levelMenu;
    public GameObject levelScreen;

    [Header("Debug")]
    public bool enableDebugKeys = true;
    public int debugXpAmount = 5;
    public Key debugKey = Key.J;
    public bool xpDebugLog = true;

    [Header("Game Over UI")]
    public TextMeshProUGUI gameOverLevelText;

    private void Start()
    {
        // TODO: Call the function that sets up the XP slider.

        SetupXpSlider();

        // TODO: Call the function that updates the XP UI.

        UpdateXpUI();

        // TODO: Call the function that updates the Level UI.

        UpdateLevelUI();
        
        if (levelMenu == null)
            levelMenu = GameObject.FindAnyObjectByType<LevelMenu>();


        // TODO: Print the player's starting level and XP to the Console.
        if (xpDebugLog == true)
        {
            Debug.Log("Starting Level: " + level);
            Debug.Log("Starting XP: " + currentXP);
        }
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (currentXP >= xpToNextLevel && Time.deltaTime > 0)
        {
            LevelUp();
        }
        if (enableDebugKeys == true)
        {
            HandleDebugInput();
        }
    }

    private void HandleDebugInput()
    {
        

        if (Keyboard.current == null)
        {
            return;
        }

        // If the debug XP key is pressed, add the debug XP amount.
        if (Keyboard.current[debugKey].wasPressedThisFrame)
        {
            // TODO: Call AddXP and give it debugXpAmount.

            AddXP(debugXpAmount);

            // TODO: Print the amount of XP added and the player's current XP.
            if (xpDebugLog == true)
            {
                Debug.Log(debugXpAmount + "XP added");
                Debug.Log("Curent XP: " + currentXP);
            }
        }
    }

    public void AddXP(int amount)
    {
        // TODO: Add amount to the player's current XP.

        currentXP = currentXP + amount;

        // TODO: Check whether the player has enough XP to level up.
        // If they do, call the LevelUp function.

        PlayExperienceSound();

        // TODO: Call the function that updates the XP UI.
        UpdateXpUI();

    }

    private void LevelUp()
    {
        // TODO: Remove the required XP from the player's current XP.

        currentXP = currentXP - xpToNextLevel;

        if (xpDebugLog == true)
        {
            Debug.Log(xpToNextLevel + "Xp removed");
        }
        // TODO: Increase the player's level by 1.

        level = level + 1;
        
        // TODO: Print the player's new level to the Console.

        if (xpDebugLog == true)
        {
            Debug.Log("Level increased to " + level);
        }

        // TODO: Call the function that updates the Level UI.
        
        UpdateXpUI();

        

        // TODO: Increase the XP required for the next level by 25.
        xpToNextLevel += 17;

        levelScreen.SetActive(true);
        levelMenu = levelScreen.GetComponent<LevelMenu>();
       
        levelMenu.OpenLevelMenu();
              
        // TODO: Call the function that updates the XP UI.


        UpdateXpUI();
        Debug.Log("level is now " + level);
    }

    private void SetupXpSlider()
    {
        if (useXpSlider == false)
        {
            return;
        }

        if (xpSlider == null)
        {
            Debug.LogWarning("PlayerExperience: No xpSlider assigned in the Inspector.");
            return;
        }

        xpSlider.minValue = 0;

        // TODO: Set the slider's maximum value to the XP required for the next level.
        xpSlider.maxValue = xpToNextLevel;

        // TODO: Set the slider's current value to the player's current XP.
        xpSlider.value = currentXP;
    }

    private void UpdateXpUI()
    {
        if (useXpSlider == false)
        {
            return;
        }

        if (xpSlider == null)
        {
            return;
        }

        // TODO: Keep the slider's maximum value matched to the XP required for the next level.
        xpSlider.maxValue = xpToNextLevel;

        // TODO: Set the slider's current value to the player's current XP.
        xpSlider.value = currentXP;

        UpdateLevelUI();
    }

    private void UpdateLevelUI()
    {
        if (useLevelText == false)
        {
            return;
        }

        if (levelText == null)
        {
            return;
        }

        // TODO: Display the player's current level.
        levelText.text = "Level: " + level;

        // TODO: Check that gameOverLevelText is not null.
        // If it exists, display the level reached on the Game Over screen.
        if (gameOverLevelText != null)
        {
            gameOverLevelText.text = "Level: " + level;
        }

    }
    private void PlayExperienceSound()
    {
        if (audioSource == null)
        {
            return;
        }

        if (xpSound == null)
        {
            return;
        }

        if (!audioSource.isPlaying)
            audioSource.PlayOneShot(xpSound);

        
    }
}