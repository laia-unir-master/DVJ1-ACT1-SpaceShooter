using UnityEngine;

public class EnemyZigzag : Enemy
{
    [Header("Zigzag")]
    [SerializeField] private float amplitude = 2f;
    [SerializeField] private float frequency = 2f;

    private float startX;
    private float timer = 0f;

    protected override void Start()
    {
        base.Start();
        startX = transform.position.x;
    }

    protected override void Move()
    {
        timer += Time.deltaTime;
        float newX = startX + Mathf.Sin(timer * frequency) * amplitude;
        float newY = transform.position.y + speed * Time.deltaTime;
        transform.position = new Vector3(newX, newY, 0f);
    }
}