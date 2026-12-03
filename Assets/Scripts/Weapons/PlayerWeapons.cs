using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

public class PlayerWeapons : MonoBehaviour
{
    public int fistWeaponLevel = 1;
    public int bowWeaponLevel = 0;
    public int tomeWeaponLevel = 0;
    public int daggerWeaponLevel = 0;
    public int axeWeaponLevel = 1;
    public int negativeHeartLevel = 0;
    public int falseMarrowLevel = 0;
    public int dragonsFeatherLevel = 0;
    public int madnessLevel = 0;
    public int eyeOfYogLevel = 0;

    public float globalCooldownMult = 1f;
    public float globalDamageMult = 1f;

    [Header("References")]
    public FistWeapon fistWeapon;
    public TomeWeapon tomeWeapon;
    public BowWeapon bowWeapon;
    public DaggerWeapon daggerWeapon;
    public AxeWeapon axeWeapon;
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;

    public TextMeshProUGUI fistLevelText;
    public TextMeshProUGUI bowLevelText;
    public TextMeshProUGUI tomeLevelText;
    public TextMeshProUGUI axeLevelText;
    public TextMeshProUGUI daggerLevelText;
    public TextMeshProUGUI heartLevelText;
    public TextMeshProUGUI boneLevelText;
    public TextMeshProUGUI featherLevelText;
    public TextMeshProUGUI brainLevelText;
    public TextMeshProUGUI eyeLevelText;






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerHealth == null)
            playerHealth = gameObject.GetComponent<PlayerHealth>();

        if (playerMovement == null)
            playerMovement = gameObject.GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Dookie()
    {
        Debug.Log("samta");
    }

    
    public void ItemLevelUp(string option)
    {
        switch (option)
        {
            case "Fists":
                {
                    fistWeaponLevel++;
                    fistWeapon.ItemFistBoost(fistWeaponLevel);
                    fistLevelText.text += "I";
                    break;
                }

            case "Bow and Arrow":
                {
                    bowWeaponLevel++;
                    bowWeapon.ItemBowBoost(bowWeaponLevel);
                    bowLevelText.text += "I";
                    break;
                }

            case "Unholy Tome":
                {
                    tomeWeaponLevel++;
                    tomeWeapon.ItemTomeBoost(tomeWeaponLevel);
                    tomeLevelText.text += "I";
                    break;
                }
            case "Sacrifical Dagger":
                {
                    daggerWeaponLevel++;
                    daggerWeapon.ItemDaggerBoost(daggerWeaponLevel);
                    daggerLevelText.text += "I";
                    break;
                }
            case "Throwing Axe":
                {
                    axeWeaponLevel++;
                    axeWeapon.ItemAxeBoost(axeWeaponLevel);
                    axeLevelText.text += "I";
                    break;
                }
            case "Negative Heart":
                {
                    negativeHeartLevel++;
                    NegativeHeartScale(negativeHeartLevel);
                    heartLevelText.text += "I";
                    break;
                }
            case "False Marrow":
                {
                    falseMarrowLevel++;
                    FalseMarrowScale(falseMarrowLevel);
                    boneLevelText.text += "I";
                    break;
                }
            case "Dragon's Feather":
                {
                    dragonsFeatherLevel++;
                    DragonsFeatherScale(dragonsFeatherLevel);
                    featherLevelText.text += "I";
                    break;
                }
            case "Echoing Maddness":
                {
                    madnessLevel++;
                    EchoingMaddnessScale(madnessLevel);
                    brainLevelText.text += "I";
                    break;
                }
            case "Eye of Yog":
                {
                    eyeOfYogLevel++;
                    EyeOfYogScale(eyeOfYogLevel);
                    eyeLevelText.text += "I";
                    break;
                }

            default: // Runs if no other case matches
                Debug.LogWarning("Invalid item leveled.");
                break;
        }
    }

    private void NegativeHeartScale(int level)
    {
        switch (level)
        {
            case 1:
                {
                    playerHealth.maxHP += 25;
                    playerHealth.currentHP += 25;
                    playerHealth.regenAmount++;
                    break;
                }


            case 2:
                {
                    playerHealth.maxHP += 25;
                    playerHealth.currentHP += 25;
                    playerHealth.regenAmount++;
                    break;
                }
            case 3:
                {
                    playerHealth.maxHP += 25;
                    playerHealth.currentHP += 25;
                    playerHealth.regenAmount++;
                    break;
                }
            case 4:
                {
                    playerHealth.maxHP += 25;
                    playerHealth.currentHP += 25;
                    playerHealth.regenAmount++;
                    break;
                }
            case 5:
                {
                    playerHealth.maxHP += 50;
                    playerHealth.currentHP += 50;
                    playerHealth.regenAmount++;
                    break;
                }
            case 6:
                {
                    playerHealth.maxHP += 25;
                    playerHealth.currentHP += 25;
                    playerHealth.regenAmount++;
                    break;
                }
            case 7:
                {
                    playerHealth.maxHP += 25;
                    playerHealth.currentHP += 25;
                    playerHealth.regenAmount++;
                    break;
                }
            case 8:
                {
                    playerHealth.maxHP += 50;
                    playerHealth.currentHP += 50;
                    playerHealth.regenAmount += 2;
                    break;
                }
        }


    }

    private void DragonsFeatherScale(int level)
    {
        switch (level)
        {
            case 1:
                {
                    playerMovement.moveSpeed += 0.3f;
                    break;
                }


            case 2:
                {
                    playerMovement.moveSpeed += 0.3f;
                    playerHealth.iFrameMax += 2;
                    break;
                }
            case 3:
                {
                    playerMovement.moveSpeed += 0.3f;
                    break;
                }
            case 4:
                {
                    playerMovement.moveSpeed += 0.3f;
                    playerHealth.iFrameMax += 2;
                    break;
                }
            case 5:
                {
                    playerMovement.moveSpeed += 0.3f;
                    break;
                }
            case 6:
                {
                    playerMovement.moveSpeed += 0.3f;
                    playerHealth.iFrameMax += 2;
                    break;
                }
            case 7:
                {
                    playerMovement.moveSpeed += 0.3f;
                    break;
                }
            case 8:
                {
                    playerMovement.moveSpeed += 0.3f;
                    playerHealth.iFrameMax += 2;
                    break;
                }
        }
    }

        private void FalseMarrowScale(int level)
    {
        switch (level)
        {
            case 1:
                {
                    playerHealth.defense += 0.1f;
                    break;
                }


            case 2:
                {
                    playerHealth.defense += 0.05f;
                    break;
                }
            case 3:
                {
                    playerHealth.defense += 0.05f;
                    break;
                }
            case 4:
                {
                    playerHealth.defense += 0.05f;
                    break;
                }
            case 5:
                {
                    playerHealth.defense += 0.1f;
                    break;
                }
            case 6:
                {
                    playerHealth.defense += 0.05f;
                    break;
                }
            case 7:
                {
                    playerHealth.defense += 0.05f;
                    break;
                }
            case 8:
                {
                    playerHealth.defense += 0.15f;
                    break;
                }
        }
    }

    private void EchoingMaddnessScale(int level)
    {
        switch (level)
        {
            case 1:
                {
                    globalCooldownMult += 0.1f;
                    break;
                }


            case 2:
                {
                    globalCooldownMult += 0.05f;
                    break;
                }
            case 3:
                {
                    globalCooldownMult += 0.05f;
                    break;
                }
            case 4:
                {
                    globalCooldownMult += 0.05f;
                    break;
                }
            case 5:
                {
                    globalCooldownMult += 0.05f;
                    break;
                }
            case 6:
                {
                    globalCooldownMult += 0.05f;
                    break;
                }
            case 7:
                {
                    globalCooldownMult += 0.05f;
                    break;
                }
            case 8:
                {
                    globalCooldownMult += 0.1f;
                    break;
                }
        }


    }
    private void EyeOfYogScale(int level)
    {
        switch (level)
        {
            case 1:
                {
                    globalDamageMult += 0.1f;
                    break;
                }


            case 2:
                {
                    globalDamageMult += 0.05f;
                    break;
                }
            case 3:
                {
                    globalDamageMult += 0.05f;
                    break;
                }
            case 4:
                {
                    globalDamageMult += 0.05f;
                    break;
                }
            case 5:
                {
                    globalDamageMult += 0.05f;
                    break;
                }
            case 6:
                {
                    globalDamageMult += 0.05f;
                    break;
                }
            case 7:
                {
                    globalDamageMult += 0.05f;
                    break;
                }
            case 8:
                {
                    globalDamageMult += 0.1f;
                    break;
                }
        }


    }
}

    
        

