using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class SacrificeCircle : MonoBehaviour
{
    public GameObject sacrificeScreen;
    public GameObject rewardScreen;
    public TextMeshProUGUI sacrificeTMP;
    public PlayerWeapons playerWeapons;
    public int circleNum = 1;
    public GameObject noButton;
    public GameObject yesButton;
    public GameObject okButton;
    public GameObject warningText;
    public GameObject cheesePrefab;
    public Vector3 cheeseSpawnPos;
    public SpriteRenderer sprite;
    public Sprite inactiveSprite;
    public Sprite activeSprite;
    public Collider2D collider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerWeapons = FindAnyObjectByType<PlayerWeapons>();
        sprite = GetComponent<SpriteRenderer>();
        cheeseSpawnPos = new Vector3(871, 0, 0f);
        collider = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("Player"))
            return;
        
        SacrificeMessage(circleNum);
    }

    public void SacrificeMessage(int num)
    {
        Time.timeScale = 0;

        if (num == 1)
        {
            if (playerWeapons.fistWeaponLevel == 8)
            {
                ActivateAltar();
                OpenMessage("Sacrifice your Fists to the dark ones?");
                
            }
            else
                OpenFailMessage("Your fists are not yet worthy");

        }
        else if (num == 2)
        {
            if (playerWeapons.bowWeaponLevel == 8)
            {
                ActivateAltar();
                OpenMessage("Sacrifice your Bow to the dark ones?");
                
            }
            else
                OpenFailMessage("Your bow is not yet worthy");
        }
        else if (num == 3)
        {
            if (playerWeapons.tomeWeaponLevel == 8)
            {
                ActivateAltar();
                OpenMessage("Sacrifice your Tome to the dark ones?");
                
            }
            else
                OpenFailMessage("Your tome is not yet worthy");
        }
        else if (num == 4)
        {
            if (playerWeapons.axeWeaponLevel == 8)
            {
                ActivateAltar();
                OpenMessage("Sacrifice your Throwing Axe to the dark ones?");
                
            }
            else
                OpenFailMessage("Your axe is not yet worthy");
        }
        else if (num == 5)
        {
            if (playerWeapons.daggerWeaponLevel == 8)
            {
                ActivateAltar();
                OpenMessage("Sacrifice your Sacrificial Dagger to the dark ones?");
                
            }
            else
                OpenFailMessage("Your dagger is not yet worthy");
        }


    }
            

        
    public void ActivateAltar()
    {
        sprite.sprite = activeSprite;
        collider.enabled = false;
    }
    

    public void OpenMessage(string text)
    {
        
        sacrificeScreen.SetActive(true);
        sacrificeTMP.text = text;
        yesButton.SetActive(true);
        noButton.SetActive(true);
        okButton.SetActive(false);
        warningText.SetActive(true);
    }
    public void OpenFailMessage(string text)
    {
        sacrificeScreen.SetActive(true);
        sacrificeTMP.text = text;
        yesButton.SetActive(false);
        noButton.SetActive(false);
        okButton.SetActive(true);
        warningText.SetActive(false);
    }

    public void DetailMessage()
    {
        SacrificeItem();
        Time.timeScale = 0;
        sacrificeScreen.SetActive(false);
        OpenFailMessage("The Gods are pleased with your offering, they have released the seal to the east");
        
        
    }

    public void CloseMessage()
    {
        Time.timeScale = 1;
        sacrificeScreen.SetActive(false);

    }

    public void SacrificeItem()
    {
        
        
        playerWeapons.Sacrifice(sacrificeTMP.text);
        GameObject Cheese = Instantiate(cheesePrefab, transform);
        Cheese.transform.localPosition = cheeseSpawnPos;
        CloseMessage();
    }

    

}
