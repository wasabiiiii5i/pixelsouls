using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public int hp = 10;
    public int maxHp =0;

    public bool isPlayer = false;
    private Player player;
    private UI_Manager uiManager = null;

    private void Awake()
    {
        uiManager = FindAnyObjectByType<UI_Manager>();
        player = FindFirstObjectByType<Player>();
        maxHp = hp;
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

        if (isPlayer)
        {
            float healthRatio = (float)hp / maxHp;
            Debug.Log(healthRatio);
            Debug.Log(uiManager);

            uiManager.SetPlayerHealth(healthRatio);
        }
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