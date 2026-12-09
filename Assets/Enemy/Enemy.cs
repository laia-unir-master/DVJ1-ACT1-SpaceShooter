using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] protected float speed = -3f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private int points = 100;

    protected virtual void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        Move();
    }

    protected virtual void Move()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    public virtual void SetSpeedMultiplier(float multiplier)
    {
        speed *= multiplier;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerShot"))
        {
            GameManager.Instance.AddScore(points);
        }
        Destroy(gameObject);
    }
}