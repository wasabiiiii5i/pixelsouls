using UnityEngine;

public class Enemies : MonoBehaviour
{
    public float moveSpeed;
    private float saveSpeed;
    public Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (moveSpeed == 0)
        {
            moveSpeed = saveSpeed;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );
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