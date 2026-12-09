using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] protected float speed = -3f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private int points = 100;

    protected Transform player;

    protected virtual void Start()
    {
        Destroy(gameObject, lifeTime);

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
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

    protected bool IsPlayerAlive()
    {
        return player != null && player.gameObject.activeInHierarchy;
    }
    public void DestroyByBomb()
    {
        GameManager.Instance.AddScore(points);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerShot"))
        {
            GameManager.Instance.AddScore(points);
            GameManager.Instance.TryDropPowerUp(transform.position);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}