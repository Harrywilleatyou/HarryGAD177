using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
public class LevelMenu : MonoBehaviour
{
    public GameObject levelMenu;
    public GameObject xpChecker;
    public string option1;
    public string option2;
    public string option3;
    public PlayerWeapons playerWeapons;
    public PlayerExperience playerExperience;
    public int maxWeight;
    public int itemRoll;

    public int rerolls = 1;

    [Header("Item Enhanceability")]
    public int fistEnhanceability = 1;
    public int bowEnhanceability = 1;
    public int tomeEnhanceability = 1;
    public int daggerEnhanceability = 1;

    public string buttonText1;
    public string buttonText2;
    public string buttonText3;
    public string rerollAmountText;

    public TextMeshProUGUI buttonTMP1;
    public TextMeshProUGUI buttonTMP2;
    public TextMeshProUGUI buttonTMP3;
    public TextMeshProUGUI rerollAmountTMP;
    public GameObject ui;
    public AudioSource uiAudio;
    public AudioClip buttonSound;

    [SerializeField] private List<string> weapons = new List<string>();

    void Start()
    {
        playerWeapons = FindAnyObjectByType<PlayerWeapons>();
        if (uiAudio == null)
        {
            uiAudio = ui.GetComponent<AudioSource>();

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        RegenerateChoices();
        
    }

    public void RerollText()
    {
        rerollAmountText = ("Rerolls: " + rerolls);
        rerollAmountTMP.text = rerollAmountText;
    }

    public void RerollChoices()
    {
        if (rerolls <= 0)
        {
            return;
        }
        rerolls--;
        RegenerateChoices();
    }

    void RegenerateChoices()
    {
        RerollText();
        weapons.Clear();
        weapons.Add("Fists");
        weapons.Add("Bow and Arrow");
        weapons.Add("Unholy Tome");
        weapons.Add("Sacrifical Dagger");
        weapons.Add("Throwing Axe");
        weapons.Add("Negative Heart");
        weapons.Add("False Marrow");
        weapons.Add("Dragon's Feather");
        weapons.Add("Echoing Maddness");
        weapons.Add("Eye of Yog");

        buttonText1 = GetObtainedItems();
        buttonText2 = GetObtainedItems();
        buttonText3 = GetObtainedItems();

        buttonTMP1.text = buttonText1;
        buttonTMP2.text = buttonText2;
        buttonTMP3.text = buttonText3;
    }

    public void OpenLevelMenu()
    {
        Time.timeScale = 0f;
        rerolls++;
        RerollText();
    }

    public void CloseLevelMenu()
    {
        
        Time.timeScale = 1f;
        
        this.gameObject.SetActive(false);

    }

    public string GetObtainedItems()
    {
        int tempRandom = Random.Range(0, weapons.Count+1);
        string result = weapons[tempRandom];
        weapons.Remove(weapons[tempRandom]);
        return result;
    }
  

    public void LevelOptionOne()
    {
        PlayButtonSound();
        playerWeapons.ItemLevelUp(buttonText1);
        CloseLevelMenu();
    }
    public void LevelOptionTwo()
    {
        PlayButtonSound();
        playerWeapons.ItemLevelUp(buttonText2);
        CloseLevelMenu();
    }
    public void LevelOptionThree()
    {
        PlayButtonSound();
        playerWeapons.ItemLevelUp(buttonText3);
        CloseLevelMenu();
    }

    private void PlayButtonSound()
    {
        if (uiAudio == null)
        {
            return;
        }


        if (!uiAudio.isPlaying)
            uiAudio.PlayOneShot(buttonSound);
        
    }
}
