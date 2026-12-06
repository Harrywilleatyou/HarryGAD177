
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
public class EnemyChase : MonoBehaviour
{
    // Complete each section marked TODO.

    [Header("Movement")]
    public float moveSpeed = 1f;

    [Header("Target")]
    public Transform target;

    private Rigidbody2D playerbody;
    public float despawnRange = 10f;
    public float despawnTimer = 5f;
    private float sqrDespawnRange;

    public EnemySpawner spawner;

    [Header("Animation")]
    public Animator animator;
    public string isMovingParameter = "isMoving";

    [Header("Sprite")]
    public SpriteRenderer spriteRenderer;
    public bool faceRightByDefault = true;

    private Rigidbody2D rb;
    public Vector2 moveDirection;

    public bool showDebugLogs = false;

    private void Awake()
    {
        // TODO: Get the Rigidbody2D component from this GameObject.

        rb = GetComponent<Rigidbody2D>();

        // TODO: Check if animator is null.
        // If it is, get the Animator component from this GameObject.

        if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

        // TODO: Check if spriteRenderer is null.
        // If it is, get the SpriteRenderer from this GameObject or its children.
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

    }

    private void Start()
    {

        if (spawner == null)
        {
            spawner = GameObject.FindAnyObjectByType<EnemySpawner>();
        }
        // Check if a target has not been assigned.
        if (target == null)
        {
            // TODO: Find the GameObject with the Player tag.
            GameObject playerObject = GameObject.FindAnyObjectByType<PlayerHealth>().gameObject;

            // TODO: Check that playerObject is not null.
            // If it exists, set target to the player's Transform.
            if (playerObject != null )
            {
                target = playerObject.GetComponent<Transform>();
            }
            playerbody = playerObject.GetComponent<Rigidbody2D>();
        }
        sqrDespawnRange = despawnRange * despawnRange;
    }

    private void FixedUpdate()
    {
        // TODO: Check if target is null.
        // If it is, stop the enemy moving and stop this function.

        if (target == null)
        {
            moveSpeed = 0f;
            return;
        }

        // TODO: Calculate the direction from the enemy to the target.
        // Normalise the direction and store it in moveDirection.

        Vector2 offset = (Vector2)transform.position - playerbody.position;

        if (offset.sqrMagnitude > sqrDespawnRange)
        {
            if (despawnTimer <= 0)
            {
                spawner.spawnedEnemies.Remove(gameObject);
                spawner.enemyCount--;
                Destroy(gameObject);
            }

            despawnTimer -= Time.deltaTime;
        }

        moveDirection = (playerbody.position - (Vector2)transform.position).normalized;


        // TODO: Move the enemy using moveDirection and moveSpeed.
        rb.linearVelocity = moveDirection * moveSpeed;

        // TODO: Call the function that updates the animation.
        UpdateAnimation();
         

        // TODO: Call the function that updates the sprite direction.
        UpdateSpriteFlip();

    }

    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        if (rb.linearVelocity.x !=0 || rb.linearVelocity.y !=0)
        {
            animator.SetBool("isMoving", true);

        }
        else
        {
            animator.SetBool("isMoving", false);
        }
    }

    private void UpdateSpriteFlip()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        
        // Only change direction when moving left or right.
        if (moveDirection.x > 0f)
        {
            if (showDebugLogs == true)
                Debug.Log(moveDirection);
            spriteRenderer.flipX = !faceRightByDefault;
            

        }
        else if (moveDirection.x < 0f)
        {
            // TODO: Set flipX so the enemy faces left.
            if (showDebugLogs == true)
                Debug.Log(moveDirection);
            spriteRenderer.flipX = faceRightByDefault;

        }
    }
}

