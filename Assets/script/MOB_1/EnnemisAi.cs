using UnityEngine;

public class EnemmisAi : MonoBehaviour
{
    private shooter shooter;

    private void Start()
    {
        shooter = GetComponent<shooter>();
    }

    private void Update()
    {
        shooter.Attack();
    }
}

