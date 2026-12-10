using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] protected float speed = -3f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private int points = 100;

    [Space]
    [Header("Escape")]
    [SerializeField] private int escapePenalty = 50;
    [SerializeField] private float escapeMargin = 1f;

    [Space]
    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;

    protected Transform player;
    private float bottomLimit;

    protected virtual void Start()
    {
        Destroy(gameObject, lifeTime);

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        bottomLimit = Camera.main.ViewportToWorldPoint(Vector3.zero).y - escapeMargin;
    }

    void Update()
    {
        Move();
        CheckEscaped();
    }

    protected virtual void Move()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void CheckEscaped()
    {
        if (transform.position.y < bottomLimit)
        {
            GameManager.Instance.RemoveScore(escapePenalty);
            Destroy(gameObject);
        }
    }

    public virtual void SetSpeedMultiplier(float multiplier)
    {
        speed *= multiplier;
    }

    protected bool IsPlayerAlive()
    {
        return player != null && player.gameObject.activeInHierarchy;
    }

    public void DestroyByBomb()
    {
        GameManager.Instance.AddScore(points);
        Explode();
    }

    private void Explode()
    {
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerShot"))
        {
            GameManager.Instance.AddScore(points);
            GameManager.Instance.TryDropPowerUp(transform.position);
            Explode();
        }
        else if (other.CompareTag("Player"))
        {
            Explode();
        }
    }
}