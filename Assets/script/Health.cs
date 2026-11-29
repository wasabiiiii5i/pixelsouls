using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class Health : MonoBehaviour
{
    public int hp = 10;
    Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    public void TakeDamage(int damage)
    {
        if (player != null && player.IsRolling)
            return;

        hp -= damage;

        if (hp <= 0)
        {
            player.scoring += 30;
            if (CompareTag("Player"))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            else
                Destroy(gameObject);
          
        }
    }
}