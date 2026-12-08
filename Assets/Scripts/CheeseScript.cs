using UnityEngine;

public class CheeseScript : MonoBehaviour
{
    public PlayerMovement playerMovement;
    void Start()
    {
        playerMovement = GameObject.FindAnyObjectByType<PlayerMovement>();
    }

    
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        playerMovement.isCheesed = true;

        Destroy(gameObject);

        
    }
}
