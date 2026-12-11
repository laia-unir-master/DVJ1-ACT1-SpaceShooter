using UnityEngine;

public abstract class PowerUp : MonoBehaviour
{
    [Header("PowerUp")]
    [SerializeField] private float fallSpeed = 2f;
    [SerializeField] private float lifeTime = 8f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Apply(other.gameObject);
            AudioManager.Instance.PlayPowerUp();
            Destroy(gameObject);
        }
    }

    protected abstract void Apply(GameObject player);
}