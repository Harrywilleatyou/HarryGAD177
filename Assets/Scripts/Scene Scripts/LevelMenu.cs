using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

using UnityEngine.UI;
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
    public Button button1;
    public Button button2;
    public Button button3;

    public Sprite fistSprite;
    public Sprite bowSprite;
    public Sprite tomeSprite;
    public Sprite axeSprite;
    public Sprite daggerSprite;
    public Sprite heartSprite;
    public Sprite boneSprite;
    public Sprite featherSprite;
    public Sprite brainSprite;
    public Sprite eyeSprite;

    public TextMeshProUGUI rerollAmountTMP;
    public GameObject ui;
    public AudioSource uiAudio;
    public AudioClip buttonSound;
    private bool optionsShown = false;

    [SerializeField] private List<string> weapons = new List<string>();

    void Start()
    {
        playerWeapons = FindAnyObjectByType<PlayerWeapons>();
        if (uiAudio == null)
        {
            uiAudio = ui.GetComponent<AudioSource>();

        }
        RegenerateChoices();
    }

    // Update is called once per frame
    void Update()
    {
        if (optionsShown == false)
        {
            RegenerateChoices();
            optionsShown = true;
        }
    }

    private void OnEnable()
    {
        playerWeapons = FindAnyObjectByType<PlayerWeapons>();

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
        if (playerWeapons.fistWeaponLevel < 8)
            weapons.Add("Fists");
        if (playerWeapons.bowWeaponLevel < 8)
            weapons.Add("Bow and Arrow");
        if (playerWeapons.tomeWeaponLevel < 8)
            weapons.Add("Unholy Tome");
        if (playerWeapons.daggerWeaponLevel < 8)
            weapons.Add("Sacrifical Dagger");
        if (playerWeapons.axeWeaponLevel < 8)
            weapons.Add("Throwing Axe");
        if (playerWeapons.negativeHeartLevel < 4)
            weapons.Add("Negative Heart");
        if (playerWeapons.falseMarrowLevel < 4)
            weapons.Add("False Marrow");
        if (playerWeapons.dragonsFeatherLevel < 4)
            weapons.Add("Dragon's Feather");
        if (playerWeapons.madnessLevel < 4)
            weapons.Add("Echoing Maddness");
        if (playerWeapons.eyeOfYogLevel < 4)
            weapons.Add("Eye of Yog");
        Debug.Log(weapons.Count);
        if (weapons.Count < 3)
            weapons.Add(null);


        buttonText1 = GetObtainedItems();
        if (weapons.Count < 3)
            weapons.Add(null);
        buttonText2 = GetObtainedItems();
        if (weapons.Count < 3)
            weapons.Add(null);
        buttonText3 = GetObtainedItems();

        DisplayWeapon(buttonText1, button1);
        DisplayWeapon(buttonText2, button2);
        DisplayWeapon(buttonText3, button3);

        buttonTMP1.text = buttonText1;
        buttonTMP2.text = buttonText2;
        buttonTMP3.text = buttonText3;
    }

    private void DisplayWeapon(string targetItem, Button targetButton)
    {

        switch (targetItem)
        {
            case "Fists":
                {
                    targetButton.image.sprite = fistSprite;
                    break;
                }

            case "Bow and Arrow":
                {
                    targetButton.image.sprite = bowSprite;
                    break;
                }

            case "Unholy Tome":
                {
                    targetButton.image.sprite = tomeSprite;
                    break;
                }
            case "Sacrifical Dagger":
                {
                    targetButton.image.sprite = daggerSprite;
                    break;
                }
            case "Throwing Axe":
                {
                    targetButton.image.sprite = axeSprite;
                    break;
                }
            case "Negative Heart":
                {
                    targetButton.image.sprite = heartSprite;
                    break;
                }
            case "False Marrow":
                {
                    targetButton.image.sprite = boneSprite;
                    break;
                }
            case "Dragon's Feather":
                {
                    targetButton.image.sprite = featherSprite;
                    break;
                }
            case "Echoing Maddness":
                {
                    targetButton.image.sprite = brainSprite;
                    break;
                }
            case "Eye of Yog":
                {
                    targetButton.image.sprite = eyeSprite;
                    break;
                }

            default: // Runs if no other case matches
                Debug.LogWarning("Invalid item leveled.");
                break;
        }
        

    }
    public void OpenLevelMenu()
    {
        Time.timeScale = 0f;
        rerolls++;
        RegenerateChoices();
    }

    public void CloseLevelMenu()
    {
        
        Time.timeScale = 1f;
        
        this.gameObject.SetActive(false);

    }

    public string GetObtainedItems()
    {
        int tempRandom = Random.Range(0, weapons.Count);
        Debug.Log(tempRandom);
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
