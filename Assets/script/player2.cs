using UnityEngine;
using UnityEngine.InputSystem;

public class Player2 : MonoBehaviour
{
    [Header("Combat")]
    public int damage = 1;
    public ParticleSystem attackEffect;

    [Header("Movement")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 10f;

    [Header("References")]
    public Animator animator;

    private Rigidbody2D rb;
    private Vector2 movementInput;
    private bool isSprinting;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        SprintInput();
        WalkInput();
        AttackInput();
    }

    private void FixedUpdate()
    {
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

        if (movementInput != Vector2.zero)
        {
            animator.SetFloat("horizontal", movementInput.x);
            animator.SetFloat("vertical", movementInput.y);
            animator.SetBool("walk", true);

            animator.speed = isSprinting ? 2f : 1f;
        }
        else
        {
            animator.SetBool("walk", false);
        }
    }

    private void SprintInput()
    {
        if (Keyboard.current == null)
            return;

        isSprinting = Keyboard.current.spaceKey.isPressed;
    }

    private void AttackInput()
    {
        if (Mouse.current == null)
            return;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        if (attackEffect != null)
        {
            attackEffect.Play();

            if (movementInput != Vector2.zero)
            {
                attackEffect.transform.right = movementInput;
            }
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
            {
                health.TakeDamage(damage);
            }
        }
    }
}
