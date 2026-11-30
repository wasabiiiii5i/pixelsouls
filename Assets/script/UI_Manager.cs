using UnityEngine;
using UnityEngine.UI;
public class UI_Manager : MonoBehaviour
{
    public Image playerHealth = null;

    public void SetPlayerHealth(float ratio)
    {
        playerHealth.fillAmount = ratio;
    }
}
