using UnityEngine;

public class bullet_damage : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();

        if (health != null)
        {
            Player player = collision.GetComponent<Player>();
            health.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}