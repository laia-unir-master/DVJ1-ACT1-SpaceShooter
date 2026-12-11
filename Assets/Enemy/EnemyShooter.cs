using System.Collections;
using UnityEngine;

public class EnemyShooter : Enemy
{
    [Header("Shooter")]
    [SerializeField] private GameObject enemyShotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float fireRate = 1.5f;
    [SerializeField] private float stopY = 3f;

    protected override void Start()
    {
        base.Start();
        StartCoroutine(ShootCoroutine());
    }

    protected override void Move()
    {
        if (transform.position.y > stopY)
        {
            base.Move();
        }
    }

    IEnumerator ShootCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(fireRate);

            if (IsPlayerAlive())
            {
                Vector3 direction = (player.position - shotPosition.position).normalized;
                GameObject shotInstance = Instantiate(enemyShotPrefab, shotPosition.position, Quaternion.identity);
                shotInstance.GetComponent<EnemyShot>().SetDirection(direction);
                AudioManager.Instance.PlayEnemyShoot();
            }
        }
    }
}