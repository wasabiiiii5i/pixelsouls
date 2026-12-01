using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UI_Manager : MonoBehaviour
{
    public Image playerHealth = null;
    [SerializeField] TMP_Text scoreText;
    public ParticleSystem Deatheffect = null;
    public ParticleSystem DammageEffect = null;


    int ActualScore = 0;
    public void AddScore(int score)
    {
        ActualScore += score;
        scoreText.SetText(" " + ActualScore);
    }
    public void DamageEffect(Vector2 placement)
    {
        Instantiate(DammageEffect, placement, Quaternion.identity);
    }

    public void DeathEffect(Vector2 placement)
    {
        Instantiate(Deatheffect,placement, Quaternion.identity);
    }

    public void SetPlayerHealth(float ratio)
    {
        playerHealth.fillAmount = ratio;
    }
}
