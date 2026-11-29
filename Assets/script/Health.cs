using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public int maxHp = 10;
    public int hp;

    private Player player;

    private void Awake()
    {
        player = FindFirstObjectByType<Player>();
    }
    private void Start()
    {
        hp = maxHp;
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
                    player.scoring += 30;

                Destroy(gameObject);
            }
        }
    }
}