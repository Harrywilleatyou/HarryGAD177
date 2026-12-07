using UnityEngine;
using System.Collections;

public class ReaperScript : MonoBehaviour
{
    public float SpawnTime = 660f;
    public bool isCheesed = false;

    public Timer timer;
    public GameManager gameManager;
    public Camera mainCamera;
    public bool zoomEnabled = false;
    public GameObject reaperPrefab;
    public EnemyChase reaperMovement;
    public Rigidbody2D rigidbody;
    public PlayerWeapons playerWeapons;
    public PlayerMovement playerMovement;
    public Animator animator;
    void Start()
    {
        if (timer == null)
            timer = GameObject.FindAnyObjectByType<Timer>();
        if (reaperMovement == null)
            reaperMovement = gameObject.GetComponent<EnemyChase>();

        gameManager = GameObject.FindAnyObjectByType<GameManager>();

        mainCamera = Camera.main;

        playerWeapons = GameObject.FindAnyObjectByType<PlayerWeapons>();

        playerMovement = GameObject.FindAnyObjectByType<PlayerMovement>();

        reaperMovement.moveSpeed = playerMovement.moveSpeed + 1;

        rigidbody = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (zoomEnabled == true && mainCamera.orthographicSize > 2.5f)
        {
            
            mainCamera.orthographicSize -= Time.deltaTime * 1.5f;
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }
        rigidbody.constraints = RigidbodyConstraints2D.FreezePosition;

        
        playerWeapons.DisableWeapons();

        zoomEnabled = true;

        if (playerMovement != null)
            playerMovement.moveSpeed = 0f;
        if (isCheesed == false)
            StartCoroutine(DeathAfterDelay());
        else if (isCheesed == true)
            StartCoroutine(WinAfterDelay());
    }
    private IEnumerator DeathAfterDelay()
    {
        yield return new WaitForSeconds(2.5f);
        animator.SetBool("Angy", true);
        yield return new WaitForSeconds(0.7f);
        ShowGameOverAfterDelay();
    }

    private IEnumerator WinAfterDelay()
    {
        yield return new WaitForSeconds(2.5f);
        animator.SetBool("Happi", true);
        yield return new WaitForSeconds(1.2f);
        ShowGameWinAfterDelay();
    }
    private void ShowGameOverAfterDelay()
    {
        
            gameManager.GameOver1();
        
    }
    private void ShowGameWinAfterDelay()
    {
        
        
            gameManager.Victory();
        
    }


}
