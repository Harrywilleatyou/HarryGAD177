using UnityEngine;

public class AxeProjectile : MonoBehaviour
{
    public AxeWeapon axeWeapon;
    private Transform spriteTransform;

    [Header("Axe Settings")]
    public float lifetime = 2.8f;
    public int damage = 5;
    public float axeRotation = 360f;
    public float riseVelocity = 9f;
    public float sideVelocity = 1f;
    public int pierce = 3;
    public bool facingRight = true;

    private Vector2 moveDirection;

    [Header("Debug")]
    public bool showDebugLogs = false;

    private void Awake()
    {
        //Get the Collider2D component from this GameObject.
        Collider2D col = GetComponent<Collider2D>();

        // Check that col is not null.
        // If it exists, set it to be a trigger.
        if (col != null)
        {
            col.isTrigger = true;
        }

    }

    private void Start()
    {
        // Remove the projectile after its lifetime has passed.
        Destroy(gameObject, lifetime);
        if (axeWeapon == null)
        {
            axeWeapon = GameObject.FindAnyObjectByType<AxeWeapon>();
        }
        
        pierce = axeWeapon.pierce;
        damage = axeWeapon.damage;
        transform.SetParent(null);
        facingRight = axeWeapon.facingRight;
        
        if (axeWeapon.facingRight == true)
            axeRotation *= -1;

        sideVelocity = Random.Range(1f, 4f);
        
        spriteTransform = transform.GetChild(0);

        
    }

    public void Initialize(int damageAmount)
    {
        // Set damage to the damageAmount passed into this function.
        damage = damageAmount;


    }
    private void Update()
    {
        riseVelocity -= Time.deltaTime * 10;
        AxeMove();

    }

    private void AxeMove()
    {
        
        if (Time.timeScale != 0f)
        {
            if (facingRight == true)
                transform.Translate(Vector2.right * sideVelocity * Time.deltaTime);
            else
                transform.Translate(Vector2.left * sideVelocity * Time.deltaTime);
            

            transform.Translate(Vector2.up * riseVelocity * Time.deltaTime);

            spriteTransform.Rotate(0f, 0f, axeRotation * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // TODO: Try to get the EnemyHealth component from the object that entered the trigger.
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();

        // TODO: Check that enemy is not null.
        if (enemy != null)
        {
            // TODO: Call the enemy's TakeDamage function and give it this slash's damage amount.
            
            enemy.TakeDamage(damage);
            pierce -= 1;
            // TODO: If debug logs are enabled, print the enemy hit and damage dealt.
            if (showDebugLogs == true)
            {
                Debug.Log(damage + " damage dealt to " + enemy);
            }



            if (pierce < 0)
            {
                Destroy(gameObject);
            }

        }
    }
}
