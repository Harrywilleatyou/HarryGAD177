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
    public TextMeshProUGUI descriptionTMP1;
    public TextMeshProUGUI descriptionTMP2;
    public TextMeshProUGUI descriptionTMP3;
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

        DisplayWeapon(buttonText1, button1, descriptionTMP1);
        DisplayWeapon(buttonText2, button2, descriptionTMP2);
        DisplayWeapon(buttonText3, button3, descriptionTMP3);

        buttonTMP1.text = buttonText1;
        buttonTMP2.text = buttonText2;
        buttonTMP3.text = buttonText3;
    }

    private void DisplayWeapon(string targetItem, Button targetButton, TextMeshProUGUI description)
    {

        switch (targetItem)
        {
            case "Fists":
                {
                    targetButton.image.sprite = fistSprite;
                    if (playerWeapons.fistWeaponLevel == 0)
                        description.text = "A good fist for punching rats. Low Range, High Damage and Attack Speed";
                    else if (playerWeapons.fistWeaponLevel == 1)
                        description.text = "Increased Attack Speed and Damage";
                    else if (playerWeapons.fistWeaponLevel == 2)
                        description.text = "Increased Attack Speed and Damage";
                    else if (playerWeapons.fistWeaponLevel == 3)
                        description.text = "Increased Damage and Size";
                    else if (playerWeapons.fistWeaponLevel == 4)
                        description.text = "Increased Attack Speed and Damage";
                    else if (playerWeapons.fistWeaponLevel == 5)
                        description.text = "Increased Damage and Size";
                    else if (playerWeapons.fistWeaponLevel == 6)
                        description.text = "Greatly Increased Damage";
                    else 
                        description.text = "Increased Attack Speed, Damage and Size";

                    break;
                }

            case "Bow and Arrow":
                {
                    targetButton.image.sprite = bowSprite;
                    if (playerWeapons.bowWeaponLevel == 0)
                        description.text = "A Powerful bow for sniping enemies from afar. High Range, High Damage, Low Attack Speed";
                    else if (playerWeapons.bowWeaponLevel == 1)
                        description.text = "Increased Attack Speed and Pierce";
                    else if (playerWeapons.bowWeaponLevel == 2)
                        description.text = "Increased Damage";
                    else if (playerWeapons.bowWeaponLevel == 3)
                        description.text = "Increased Attack Speed, Pierce and Velocity";
                    else if (playerWeapons.bowWeaponLevel == 4)
                        description.text = "Increased Damage";
                    else if (playerWeapons.bowWeaponLevel == 5)
                        description.text = "Increased Damage and Pierce";
                    else if (playerWeapons.bowWeaponLevel == 6)
                        description.text = "Greatly Increased Attack Speed";
                    else
                        description.text = "Increased Attack Speed, Damage, Pierce and Velocity";
                    break;
                }

            case "Unholy Tome":
                {
                    if (playerWeapons.fistWeaponLevel == 0)
                        description.text = "A Magic Tome used by those weak of skill, Damages Enemies that enter its aura. Low Range, Low Damage, High attack Speed";
                    else if (playerWeapons.tomeWeaponLevel == 1)
                        description.text = "Increased Attack Speed and Damage";
                    else if (playerWeapons.tomeWeaponLevel == 2)
                        description.text = "Increased Attack Speed and Area";
                    else if (playerWeapons.tomeWeaponLevel == 3)
                        description.text = "Increased Attack speed and Damage";
                    else if (playerWeapons.tomeWeaponLevel == 4)
                        description.text = "Increased Attack Speed and Area";
                    else if (playerWeapons.tomeWeaponLevel == 5)
                        description.text = "Greatly Increased Damage";
                    else if (playerWeapons.tomeWeaponLevel == 6)
                        description.text = "Increased Attack Speed and Damage";
                    else
                        description.text = "Increased Attack Speed, Damage and Area";
                    targetButton.image.sprite = tomeSprite;
                    break;
                }
            case "Sacrifical Dagger":
                {
                    targetButton.image.sprite = daggerSprite;
                    if (playerWeapons.daggerWeaponLevel == 0)
                        description.text = "A Cultists Dagger that grows in power as it kills, but power comes at a cost. Medium Damage, Attack Speed and Range";
                    else if (playerWeapons.daggerWeaponLevel == 1)
                        description.text = "Increased Attack Speed, Reduced penalty from Power Growth";
                    else if (playerWeapons.daggerWeaponLevel == 2)
                        description.text = "Increased Projectiles";
                    else if (playerWeapons.daggerWeaponLevel == 3)
                        description.text = "Increased Pierce and Velocity";
                    else if (playerWeapons.daggerWeaponLevel == 4)
                        description.text = "Increased Attack Speed, Further Reduced penalty from Power Growth";
                    else if (playerWeapons.daggerWeaponLevel == 5)
                        description.text = "Increased Pierce and Velocity";
                    else if (playerWeapons.daggerWeaponLevel == 6)
                        description.text = "Increased Attack Speed and Projectiles";
                    else
                        description.text = "Increased Attack Speed, Damage Growth and Pierce. Power growth becomes easier.";
                    break;
                }
            case "Throwing Axe":
                {
                    targetButton.image.sprite = axeSprite;
                    if (playerWeapons.axeWeaponLevel == 0)
                        description.text = "An Axe thrown up in an arc before falling down. High Damage, Low Attack Speed, Low Accuracy";
                    else if (playerWeapons.axeWeaponLevel == 1)
                        description.text = "Increased Attack Speed and Damage";
                    else if (playerWeapons.axeWeaponLevel == 2)
                        description.text = "Increased Projectiles";
                    else if (playerWeapons.axeWeaponLevel == 3)
                        description.text = "Increased Damage and Pierce";
                    else if (playerWeapons.axeWeaponLevel == 4)
                        description.text = "Increased Attack Speed and Damage";
                    else if (playerWeapons.axeWeaponLevel == 5)
                        description.text = "Increased Attack Speed and Projectiles";
                    else if (playerWeapons.axeWeaponLevel == 6)
                        description.text = "Greatly Increased Pierce";
                    else
                        description.text = "Increased Attack Speed, Damage and Projectiles";
                    break;
                }
            case "Negative Heart":
                {
                    targetButton.image.sprite = heartSprite;
                    if (playerWeapons.negativeHeartLevel == 0)
                        description.text = "A Heart Stolen from a being outside time. Increases Max Health to 150 and Regeneration by 1";
                    else if (playerWeapons.negativeHeartLevel == 1)
                        description.text = "Increased Health to 200 and Regeneration by 1";
                    else if (playerWeapons.negativeHeartLevel == 2)
                        description.text = "Increased Health to 250 and Regeneration by 1";
                    else
                        description.text = "Increased Health to 300 and Regeneration by 1";
                    break;
                }
            case "False Marrow":
                {
                    targetButton.image.sprite = boneSprite;
                    if (playerWeapons.falseMarrowLevel == 0)
                        description.text = "The Marrow of a fallen false god. Reduces damage taken by 15%";
                    else if (playerWeapons.falseMarrowLevel == 1)
                        description.text = "Reduction increases to 30%";
                    else if (playerWeapons.falseMarrowLevel == 2)
                        description.text = "Reduction increases to 45%";
                    else
                        description.text = "Reduction increases to 60%";
                    break;
                }
            case "Dragon's Feather":
                {
                    targetButton.image.sprite = featherSprite;
                    if (playerWeapons.dragonsFeatherLevel == 0)
                        description.text = "A Feather plucked from the tail of a dragon. Increases speed by 0.5, increases immunity frame duration by 25%";
                    else if (playerWeapons.dragonsFeatherLevel == 1)
                        description.text = "Speed increased by 0.5, immunity frame duration increased by another 25%";
                    else if (playerWeapons.dragonsFeatherLevel == 2)
                        description.text = "Speed increased by 0.5, immunity frame duration increased by another 25%";
                    else
                        description.text = "Speed increased by 0.5, immunity frame duration increased by another 25%";
                    break;
                }
            case "Echoing Maddness":
                {
                    targetButton.image.sprite = brainSprite;
                    if (playerWeapons.madnessLevel == 0)
                        description.text = "The inchor of demented knowledge that brings madness. Increases Attack Speed by 12.5%";
                    else if (playerWeapons.madnessLevel == 1)
                        description.text = "Increases Attack Speed by 12.5%";
                    else if (playerWeapons.madnessLevel == 2)
                        description.text = "Increases Attack Speed by 12.5%";
                    else
                        description.text = "Increases Attack Speed by 12.5%";
                    break;
                }
            case "Eye of Yog":
                {
                    targetButton.image.sprite = eyeSprite;
                    if (playerWeapons.eyeOfYogLevel == 0)
                        description.text = "Y'AI'NG'NGAH, YOG-SOTHOTH H'EE-L'GEB F'AI THRODOG UAAAH. Increases Damage by 15%";
                    else if (playerWeapons.eyeOfYogLevel == 1)
                        description.text = "Increases Damage by 15%";
                    else if (playerWeapons.eyeOfYogLevel == 2)
                        description.text = "Increases Damage by 15%";
                    else
                        description.text = "Increases Damage by 15%";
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
