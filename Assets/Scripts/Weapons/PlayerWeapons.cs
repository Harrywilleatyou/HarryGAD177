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

    public void DisableWeapons()
    {
        fistWeapon.attacksEnabled = false;
        bowWeapon.attacksEnabled = false;
        axeWeapon.attacksEnabled = false;
        daggerWeapon.attacksEnabled = false;
    }
    
    public void ItemLevelUp(string option)
    {
        switch (option)
        {
            case "Fists":
                {
                    fistWeaponLevel++;
                    fistWeapon.ItemFistBoost(fistWeaponLevel);
                    fistLevelText.text = (fistWeaponLevel + "/8");
                    break;
                }

            case "Bow and Arrow":
                {
                    bowWeaponLevel++;
                    bowWeapon.ItemBowBoost(bowWeaponLevel);
                    bowLevelText.text = (bowWeaponLevel + "/8");
                    break;
                }

            case "Unholy Tome":
                {
                    tomeWeaponLevel++;
                    tomeWeapon.ItemTomeBoost(tomeWeaponLevel);
                    tomeLevelText.text = (tomeWeaponLevel + "/8");
                    break;
                }
            case "Sacrifical Dagger":
                {
                    daggerWeaponLevel++;
                    daggerWeapon.ItemDaggerBoost(daggerWeaponLevel);
                    daggerLevelText.text = (daggerWeaponLevel + "/8");
                    break;
                }
            case "Throwing Axe":
                {
                    axeWeaponLevel++;
                    axeWeapon.ItemAxeBoost(axeWeaponLevel);
                    axeLevelText.text = (axeWeaponLevel + "/8");
                    break;
                }
            case "Negative Heart":
                {
                    negativeHeartLevel++;
                    NegativeHeartScale(negativeHeartLevel);
                    heartLevelText.text = (negativeHeartLevel + "/4");
                    break;
                }
            case "False Marrow":
                {
                    falseMarrowLevel++;
                    FalseMarrowScale(falseMarrowLevel);
                    boneLevelText.text = (falseMarrowLevel + "/4");
                    break;
                }
            case "Dragon's Feather":
                {
                    dragonsFeatherLevel++;
                    DragonsFeatherScale(dragonsFeatherLevel);
                    featherLevelText.text = (dragonsFeatherLevel + "/4");
                    break;
                }
            case "Echoing Maddness":
                {
                    madnessLevel++;
                    EchoingMaddnessScale(madnessLevel);
                    brainLevelText.text = (madnessLevel + "/4");
                    break;
                }
            case "Eye of Yog":
                {
                    eyeOfYogLevel++;
                    EyeOfYogScale(eyeOfYogLevel);
                    eyeLevelText.text = (eyeOfYogLevel + "/4");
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
                    playerHealth.maxHP += 50;
                    playerHealth.currentHP += 50;
                    playerHealth.regenAmount++;
                    break;
                }


            case 2:
                {
                    playerHealth.maxHP += 50;
                    playerHealth.currentHP += 50;
                    playerHealth.regenAmount++;
                    break;
                }
            case 3:
                {
                    playerHealth.maxHP += 50;
                    playerHealth.currentHP += 50;
                    playerHealth.regenAmount++;
                    break;
                }
            case 4:
                {
                    playerHealth.maxHP += 50;
                    playerHealth.currentHP += 50;
                    playerHealth.regenAmount++;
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
                    playerMovement.moveSpeed += 0.5f;
                    playerHealth.iFrameMax += 2.5f;
                    break;
                }


            case 2:
                {
                    playerMovement.moveSpeed += 0.5f;
                    playerHealth.iFrameMax += 2.5f;
                    break;
                }
            case 3:
                {
                    playerMovement.moveSpeed += 0.5f;
                    playerHealth.iFrameMax += 2.5f;
                    break;
                }
            case 4:
                {
                    playerMovement.moveSpeed += 0.5f;
                    playerHealth.iFrameMax += 2.5f;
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
                    playerHealth.defense += 0.15f;
                    break;
                }


            case 2:
                {
                    playerHealth.defense += 0.15f;
                    break;
                }
            case 3:
                {
                    playerHealth.defense += 0.15f;
                    break;
                }
            case 4:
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
                    globalCooldownMult += 0.125f;
                    break;
                }


            case 2:
                {
                    globalCooldownMult += 0.125f;
                    break;
                }
            case 3:
                {
                    globalCooldownMult += 0.125f;
                    break;
                }
            case 4:
                {
                    globalCooldownMult += 0.125f;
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
                    globalDamageMult += 0.15f;
                    break;
                }


            case 2:
                {
                    globalDamageMult += 0.15f;
                    break;
                }
            case 3:
                {
                    globalDamageMult += 0.15f;
                    break;
                }
            case 4:
                {
                    globalDamageMult += 0.15f;
                    break;
                }
            
        }


    }

    public void Sacrifice(string wep)
    {
        Debug.Log(wep);

        switch (wep)
        {
            case "Sacrifice your Fists to the dark ones?":
                {
                    fistWeaponLevel = 1;
                    fistWeapon.baseDamage = 7;
                    fistWeapon.baseCooldown = 0.6f;
                    fistWeapon.fistScale = 1;
                    fistLevelText.text = (fistWeaponLevel + "/8");
                    break;
                }
            case "Sacrifice your Bow to the dark ones?":
                {
                    bowWeaponLevel = 1;
                    bowWeapon.baseDamage = 7;
                    bowWeapon.pierce = 1;
                    bowWeapon.baseCooldown = 2.5f;
                    bowWeapon.velocity = 14;
                    bowLevelText.text = (bowWeaponLevel + "/8");
                    break;
                }
            case "Sacrifice your Tome to the dark ones?":
                {
                    tomeWeaponLevel = 1;
                    tomeWeapon.damage = 4;
                    tomeWeapon.cooldown = 1.5f;
                    tomeWeapon.auraScale = 1;
                    tomeLevelText.text = (tomeWeaponLevel + "/8");
                    break;
                }
            case "Sacrifice your Throwing Axe to the dark ones?":
                {
                    axeWeaponLevel = 1;
                    axeWeapon.baseDamage = 7;
                    axeWeapon.pierce = 1;
                    axeWeapon.baseCooldown = 2.3f;
                    axeWeapon.multishot = 1;
                    axeLevelText.text = (axeWeaponLevel + "/8");
                    break;
                }
            case "Sacrifice your Sacrificial Dagger to the dark ones?":
                {
                    daggerWeaponLevel = 1;
                    daggerWeapon.damageGrowth = 1;
                    daggerWeapon.killGoal = 1;
                    daggerWeapon.multishot = 1;
                    daggerWeapon.killCount = 1;
                    daggerWeapon.sacrificePenalty = 10;
                    daggerWeapon.baseCooldown = 1.5f;
                    daggerWeapon.baseDamage = 5;
                    daggerWeapon.pierce = 0;
                    daggerWeapon.velocity = 20;
                    daggerWeapon.killGoalScale = true;
                    daggerLevelText.text = (daggerWeaponLevel + "/8");
                    break;
                }
        }


    }
}

    
        

