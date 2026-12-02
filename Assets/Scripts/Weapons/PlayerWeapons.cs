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

    [Header("References")]
    public FistWeapon fistWeapon;
    public TomeWeapon tomeWeapon;
    public BowWeapon bowWeapon;
    public DaggerWeapon daggerWeapon;
    public AxeWeapon axeWeapon;
    public PlayerHealth playerHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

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
                    break;
                }

            case "Bow and Arrow":
                {
                    bowWeaponLevel++;
                    bowWeapon.ItemBowBoost(bowWeaponLevel);
                    break;
                }

            case "Unholy Tome":
                {
                    tomeWeaponLevel++;
                    tomeWeapon.ItemTomeBoost(tomeWeaponLevel);
                    break;
                }
            case "Sacrifical Dagger":
                {
                    daggerWeaponLevel++;
                    daggerWeapon.ItemDaggerBoost(daggerWeaponLevel);
                    break;
                }
            case "Throwing Axe":
                {
                    axeWeaponLevel++;
                    axeWeapon.ItemAxeBoost(axeWeaponLevel);
                    break;
                }
            case "Negative Heart":
                {
                    negativeHeartLevel++;
                    NegativeHeartScale(negativeHeartLevel);
                    break;
                }
            case "False Marrow":
                {
                    falseMarrowLevel++;
                    axeWeapon.ItemAxeBoost(falseMarrowLevel);
                    break;
                }
            case "Dragon's Feather":
                {
                    dragonsFeatherLevel++;
                    axeWeapon.ItemAxeBoost(dragonsFeatherLevel);
                    break;
                }
            case "Echoing Maddness":
                {
                    madnessLevel++;
                    axeWeapon.ItemAxeBoost(madnessLevel);
                    break;
                }
            case "Eye of Yog":
                {
                    eyeOfYogLevel++;
                    axeWeapon.ItemAxeBoost(eyeOfYogLevel);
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
}

    
        

