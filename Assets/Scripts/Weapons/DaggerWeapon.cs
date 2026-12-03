using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class DaggerWeapon : MonoBehaviour
{
    [Header("References")]
    public GameObject slashPrefab;
    public SpriteRenderer playerSpriteRenderer;
    public PlayerWeapons playerweapons;
    public PlayerHealth playerHealth;


    [Header("Animation")]
    public Animator animator;
    public bool useAttackAnimation = true;
    public string attackTriggerName = "Attack";

    [Header("Facing")]
    public bool facingRight = true;
    public bool faceRightByDefault = true;

    [Header("Attack Settings")]
    public bool attacksEnabled = true;
    public int damage = 5;
    public float cooldown = 1.5f;
    public int baseDamage = 5;
    public float baseCooldown = 1.5f;
    public float maxSpeed = 0.3f;
    public float minSpeed = 2.5f;
    public int pierce = 0;
    public int velocity = 10;
    public int killCount = 0;
    public int killGoal = 10;
    public int damageGrowth = 1;
    public int multishot = 1;
    public bool killGoalScale = true;
    public int sacrificePenalty = 10;

    [Header("Slash Position")]
    public float slashOffsetX = 0.5f;
    public float slashOffsetY = 0f;

    [Header("Slash Visual")]
    public bool flipSlashWhenFacingLeft = true;

    [Header("Debug")]
    public bool showDebugLogs = false;

    [Header("Debug View")]
    public float attackTimer = 0f;

    private void Start()
    {
        // Check if playerSpriteRenderer is null.
        // If it is, get the SpriteRenderer from this GameObject or its children.

        if (playerSpriteRenderer == null)
        {
            playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        // Get the Animator if one has not been assigned.
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        // Set the attack timer to the cooldown value.
        attackTimer = cooldown;


        if (showDebugLogs == true)
        {
            Debug.Log("FistAttack: Started. Damage = " + damage + ", Cooldown = " + cooldown);
        }

        if (playerweapons == null)
        {
            playerweapons = gameObject.GetComponent<PlayerWeapons>();

        }




    }

    private void Update()
    {
        if (playerweapons.daggerWeaponLevel == 0)
        {
            return;
        }
        UpdateFacingFromSprite();
        UpdateAutoAttack();
    }

    private void UpdateFacingFromSprite()
    {
        if (playerSpriteRenderer == null)
        {
            return;
        }

        // Check whether the player's sprite faces right by default.
        if (faceRightByDefault == true)
        {
            // TODO: Set facingRight based on whether the SpriteRenderer is flipped
            if (playerSpriteRenderer.flipX == false)
            {
                facingRight = true;
            }


            // Set facingRight based on whether the SpriteRenderer is flipped.
            if (playerSpriteRenderer.flipX == true)
            {
                facingRight = false;
            }

        }
    }

    private void UpdateAutoAttack()
    {
        if (attacksEnabled == false)
        {
            return;
        }

        // Reduce the attack timer each frame.
        attackTimer -= Time.deltaTime;

        // When the timer reaches 0, attack and reset the timer.
        if (attackTimer <= 0f)
        {
            // Call the Attack function.
            Attack();


            // Reset attackTimer to the cooldown value.
            cooldown = baseCooldown / playerweapons.globalCooldownMult;
            attackTimer = cooldown;

        }
    }

    private void Attack()
    {
        // Call the function that performs the melee slash.

        StartCoroutine(PlayAttacks(0.1f));

        // Call the function that plays the attack animation.

        PlayAttackAnimation();
    }

    private void PlayAttackAnimation()
    {
        if (useAttackAnimation == false)
        {
            return;
        }

        if (animator == null)
        {
            if (showDebugLogs == true)
            {
                Debug.LogWarning("DaggerAttack: No Animator found.");
            }

            return;
        }

        // Play the attack animation.
        animator.SetTrigger(attackTriggerName);

        if (showDebugLogs == true)
        {
            Debug.Log("DaggerAttack: Attack animation triggered.");
        }
    }
    public void DamageScale()
    {
        if (killCount >= killGoal)
        {
            killCount -= killGoal;
            if (killGoalScale == true)
                killGoal += 10;
            else
                killGoal = 50;
                baseDamage += damageGrowth;
            if (showDebugLogs == true)
                Debug.Log("Damage increased to " + damage);
            
            playerHealth.MaxHPChange(-sacrificePenalty);
            
        }
    }

    IEnumerator PlayAttacks(float delayInSeconds)
    {


        for (int i = 0; i < multishot; i++)
        {
            slashOffsetY *= Random.Range(-0.5f, 0.5f);
            PerformSlash();

            yield return new WaitForSeconds(delayInSeconds);
        }
    }
    private void PerformSlash()
    {
        if (slashPrefab == null)
        {
            if (showDebugLogs == true)
            {
                Debug.LogWarning("DaggerAttack: No slashPrefab assigned.");
            }

            return;
        }

        // Choose which direction the slash should appear.
        float direction = facingRight ? 1f : -1f;
        
        Vector3 localSpawnPosition = new Vector3(slashOffsetX * direction, slashOffsetY, 0f);

        // Create the slash as a child of the player.
        GameObject slashObj = Instantiate(slashPrefab, transform);

        slashObj.transform.localPosition = localSpawnPosition;
        slashObj.transform.localRotation = Quaternion.identity;

        if (flipSlashWhenFacingLeft == true)
        {
            // TODO: Get the SpriteRenderer from the slash object.

            SpriteRenderer slashRenderer = slashObj.GetComponentInChildren<SpriteRenderer>();

            // TODO: Check that slashRenderer is not null.
            // If it exists, set its flipX value based on facingRight.
            if (slashRenderer != null)
            {

                if (direction == 1f)
                {
                    slashRenderer.flipX = false;
                }
                else
                {
                    slashRenderer.flipX = true;
                }
            }
            else
            {
                Debug.Log("fucky wucky");
            }

        }

        // TODO: Get the MeleeSlash script from the slash object.
        MeleeSlash slash = slashObj.GetComponent<MeleeSlash>();

        // TODO: Check that slash is not null.
        // If it exists, call Initialize and give it the player's damage.
        if (slash != null)
        {
            damage = Mathf.RoundToInt(baseDamage * playerweapons.globalDamageMult);
            slash.Initialize(damage);
        }

        if (showDebugLogs == true)
        {
            Debug.Log("SingleMeleeAutoAttack: Auto slash spawned. FacingRight = " + facingRight + ", Damage = " + damage);
        }
    }
    public void ItemDaggerBoost(int level)
    {
        switch (level)
        {
            case 1:
                {
                    break;
                }


            case 2:
                {
                    sacrificePenalty -= 3;
                    cooldown -= 0.2f;
                    break;
                }
            case 3:
                {
                    multishot++;
                    break;
                }
            case 4:
                {
                    pierce++;
                    velocity += 3;
                    break;
                }
            case 5:
                {
                    sacrificePenalty -= 4;
                    cooldown -= 0.3f;
                    break;
                }
            case 6:
                {
                    pierce++;
                    velocity += 3;
                    break;
                }
            case 7:
                {
                    multishot++;
                    cooldown -= 0.25f;
                    break;
                }
            case 8:
                {
                    damageGrowth += 1;
                    pierce++;
                    killGoalScale = false;
                    cooldown -= 0.25f;
                    break;
                }
        }
    }
}