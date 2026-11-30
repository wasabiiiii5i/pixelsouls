using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Header("Combat")]
    public int damage = 1;
    public ParticleSystem attackEffect;

    [Header("Movement")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 10f;

    [Header("Roll")]
    public float rollSpeed = 15f;
    public float rollDuration = 0.2f;

    [Header("Stamina")]
    public float MaxStamina = 100f;
    public float Stamina;
    public float RunCost = 10f;
    public float RollCost = 20f;
    public float StaminaRegen = 15f;

    [Header("References")]
    public Animator animator;
<<<<<<< Updated upstream
    public Image StaminaBar;
    public Image HealthBar;
=======
    public Image StaminaBar = null;
>>>>>>> Stashed changes

    private Rigidbody2D rb;
    private Vector2 movementInput;

    private bool isSprinting;
    private bool isRolling;

    private float rollTimer;
    private Vector2 rollDirection;

    public bool IsRolling => isRolling;
    public float scoring = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Stamina = MaxStamina;

        if (StaminaBar != null)
            StaminaBar.fillAmount = 1f;
    }

    private void Update()
    {
        RegenerateStamina();

        if (!isRolling)
        {
            WalkInput();
            SprintInput();
            RollInput();
            AttackInput();
        }

        UpdateStaminaBar();
<<<<<<< Updated upstream
        UpdateHealthBar();
=======

>>>>>>> Stashed changes
    }

    private void FixedUpdate()
    {
        if (isRolling)
        {
            rb.linearVelocity = rollDirection * rollSpeed;

            rollTimer -= Time.fixedDeltaTime;

            if (rollTimer <= 0)
            {
                isRolling = false;
                rb.linearVelocity = Vector2.zero;
            }

            return;
        }

        float speed = isSprinting ? sprintSpeed : walkSpeed;
        rb.linearVelocity = movementInput * speed;
    }

    private void WalkInput()
    {
        if (Keyboard.current == null)
            return;

        movementInput = Vector2.zero;

        if (Keyboard.current.dKey.isPressed)
            movementInput.x += 1;

        if (Keyboard.current.aKey.isPressed)
            movementInput.x -= 1;

        if (Keyboard.current.wKey.isPressed)
            movementInput.y += 1;

        if (Keyboard.current.sKey.isPressed)
            movementInput.y -= 1;

        movementInput = movementInput.normalized;

        if (animator != null)
        {
            animator.speed = isSprinting ? 2f : 1f;

            if (movementInput != Vector2.zero)
            {
                animator.SetFloat("horizontal", movementInput.x);
                animator.SetFloat("vertical", movementInput.y);
                animator.SetBool("walk", true);

            }
            else
            {
                animator.SetBool("walk", false);
            }
        }
    }

    private void SprintInput()
    {
        if (Keyboard.current == null)
            return;

        bool moving = movementInput != Vector2.zero;

        if (Keyboard.current.leftShiftKey.isPressed &&
            moving &&
            Stamina > 0)
        {
            isSprinting = true;

            Stamina -= RunCost * Time.deltaTime;
            Stamina = Mathf.Clamp(Stamina, 0, MaxStamina);
        }
        else
        {
            isSprinting = false;
        }
    }

    private void RollInput()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame &&
            movementInput != Vector2.zero &&
            Stamina >= RollCost)
        {
            if (animator != null)
            {
                animator.SetBool("Roll", true);
            }
            Stamina -= RollCost;

            isRolling = true;
            rollTimer = rollDuration;
            rollDirection = movementInput;

            return;
        }
        if (animator != null)
        {
            animator.SetBool("Roll", false);
        }
    }

    private void RegenerateStamina()
    {
        if (!isSprinting &&
            !isRolling &&
            Stamina < MaxStamina)
        {
            Stamina += StaminaRegen * Time.deltaTime;
            Stamina = Mathf.Clamp(Stamina, 0, MaxStamina);
        }
    }

    private void UpdateStaminaBar()
    {
        if (StaminaBar != null)
            StaminaBar.fillAmount = Stamina / MaxStamina;
    }

<<<<<<< Updated upstream
    private void UpdateHealthBar()
    {
        if (HealthBar != null && Health != null)
        {
            HealthBar.fillAmount = (float)Health.hp / Health.maxHp;
        }
    }
=======


>>>>>>> Stashed changes

    private void AttackInput()
    {
        if (Mouse.current == null)
            return;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            if (animator != null)
            {
                animator.SetBool("Attack", false);
                return;
            }
        if (animator != null)
        {
            animator.SetBool("Attack", true);
        }


        if (attackEffect != null)
        {
            attackEffect.Play();

            if (movementInput != Vector2.zero)
                attackEffect.transform.right = movementInput;
        }

        Vector3 direction = movementInput;

        if (direction == Vector3.zero)
            direction = Vector3.right;

        Vector3 origin = transform.position + direction * 0.5f;
        Vector2 size = Vector2.one;

        RaycastHit2D[] hits = Physics2D.BoxCastAll(
            origin,
            size,
            0f,
            Vector2.zero,
            0f
        );

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.transform == transform)
                continue;

            Health health = hit.transform.GetComponent<Health>();

            if (health != null)
                health.TakeDamage(damage);
        }
    }
}
