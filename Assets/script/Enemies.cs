using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Enemies : MonoBehaviour
{
    public float moveSpeed;
    private float saveSpeed;
    public Transform player;
    public Animator animator;
    private Rigidbody2D ennemyrigidbody = null;

    private void Awake()
    {
        ennemyrigidbody = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (moveSpeed == 0)
        {
            moveSpeed = saveSpeed;
        }
        Vector2 playerDirection = (player.transform.position - transform.position).normalized;
        ennemyrigidbody.MovePosition(ennemyrigidbody.position + playerDirection * (moveSpeed * Time.fixedDeltaTime));
        animator.SetFloat("horizontal", playerDirection.x);
        animator.SetFloat("vertical", playerDirection.y);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == player.gameObject)
        {
            saveSpeed = moveSpeed;
            moveSpeed = 0;
            Health health = player.GetComponent<Health>();
            health.TakeDamage(1);
        }
    }
}