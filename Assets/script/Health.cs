using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public int hp = 10;

    private Player player;

    private void Awake()
    {
        player = FindFirstObjectByType<Player>();
    }

    public void TakeDamage(int damage)
    {
        if (player != null && player.IsRolling)
            return;

        hp -= damage;

        if (hp <= 0)
        {
            if (CompareTag("Player"))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            else
            {
                if (player != null)
                    player.scoring += 20;

                Destroy(gameObject);
            }
        }
    }
}