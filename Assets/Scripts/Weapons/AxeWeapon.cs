using UnityEngine;
using System.Collections;
public class AxeWeapon : MonoBehaviour
{
    [Header("References")]
    public GameObject axePrefab;
    public SpriteRenderer playerSpriteRenderer;
    public PlayerWeapons playerweapons;


    [Header("Animation")]
    public Animator animator;
    public bool useAttackAnimation = true;
    public string attackTriggerName = "Attack";

    [Header("Facing")]
    public bool facingRight = true;
    public bool faceRightByDefault = true;

    [Header("Attack Settings")]
    public bool attacksEnabled = true;
    public int damage = 7;
    public float cooldown = 2.3f;
    public int baseDamage = 7;
    public float baseCooldown = 2.3f;
    public float maxSpeed = 0.5f;
    public float minSpeed = 3f;
    public int pierce = 3;
    public int velocity = 6;
    public int multishot = 1;
   

    [Header("Slash Position")]
    public float slashOffsetX = 0f;
    public float slashOffsetY = 0f;

    [Header("Slash Visual")]
    public bool flipSlashWhenFacingRight = true;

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
        if (playerweapons.axeWeaponLevel == 0)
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

    IEnumerator PlayAttacks(float delayInSeconds)
    {
        
        
        for (int i = 0; i < multishot; i++)
        {
            PerformSlash();
            
             
            yield return new WaitForSeconds(delayInSeconds);
        }
    }

    private void PerformSlash()
    {
        if (axePrefab == null)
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
        GameObject axeObj = Instantiate(axePrefab, transform);

        axeObj.transform.localPosition = localSpawnPosition;
        axeObj.transform.localRotation = Quaternion.identity;

        if (flipSlashWhenFacingRight == true)
        {
            // TODO: Get the SpriteRenderer from the slash object.

            SpriteRenderer slashRenderer = axeObj.GetComponentInChildren<SpriteRenderer>();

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
        MeleeSlash axe = axeObj.GetComponent<MeleeSlash>();

        // TODO: Check that slash is not null.
        // If it exists, call Initialize and give it the player's damage.
        if (axe != null)
        {
            damage = Mathf.RoundToInt(baseDamage * playerweapons.globalDamageMult);
            axe.Initialize(damage);
        }

        if (showDebugLogs == true)
        {
            Debug.Log("SingleMeleeAutoAttack: Auto slash spawned. FacingRight = " + facingRight + ", Damage = " + damage);
        }
    }
    public void ItemAxeBoost(int level)
    {
        switch (level)
        {
            case 1:
                {
                    break;
                }


            case 2:
                {
                    baseDamage += 3;
                    cooldown -= 0.3f;
                    break;
                }
            case 3:
                {
                    
                    multishot++;
                    break;
                }
            case 4:
                {
                    baseDamage += 4;
                    pierce += 1;
                    break;
                }
            case 5:
                {
                    baseDamage += 5;
                    cooldown -= 0.3f;
                    break;
                }
            case 6:
                {
                    cooldown -= 0.2f;
                    multishot++;
                    break;
                }
            case 7:
                {
                    pierce += 2;
                    break;
                }
            case 8:
                {
                    
                    multishot++;
                    cooldown -= 0.2f;
                    baseDamage += 6;
                    break;
                }
        }
    }

}
