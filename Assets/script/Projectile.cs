using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.EventSystems;

public class Projectile : MonoBehaviour
{
    enum BulletType { Straight, Spin }

    [SerializeField] private float moveSpeed = 22f;
    [SerializeField] private bool isEnemyProjectile = false;
    [SerializeField] private float projectileRange = 10f;
    [SerializeField] private float lifeTime = 3f;

    [Header("Spawner Attributes")]
    [SerializeField] private BulletType Bullettype;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
        Destroy(gameObject, lifeTime);
    }

    private void FixedUpdate()
    {
        MoveProjectile();
        if (Bullettype == BulletType.Spin) transform.eulerAngles = new Vector3(0f, 0f, transform.eulerAngles.z + 0.5f);
        DetectFireDistance();
    }
    public bool GetIsEnemyProjectile()
    {
        return isEnemyProjectile;
    }

    public void UpdateProjectileRange(float projectileRange)
    {
        this.projectileRange = projectileRange;
    }

    public void UpdateMoveSpeed(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;  
    }

    private void MoveProjectile()
    {
        if (Vector3.Distance(transform.position, startPosition)> projectileRange)
        {
            Destroy(gameObject);
        }
    }
    
    private void DetectFireDistance()
    {
        transform.Translate(Vector3.right * Time.fixedDeltaTime * moveSpeed);
    }
}

