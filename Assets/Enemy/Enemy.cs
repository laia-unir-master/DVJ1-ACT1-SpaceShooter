using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private int points = 100;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }
        public void SetSpeedMultiplier(float multiplier)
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