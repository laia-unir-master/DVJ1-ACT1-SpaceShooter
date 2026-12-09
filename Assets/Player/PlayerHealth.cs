using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float invulnerabilityTime = 1.5f;
    [SerializeField] private float blinkInterval = 0.1f;

    private int currentLives;
    private bool isInvulnerable = false;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        currentLives = maxLives;
    }

    void Start()
    {
        GameManager.Instance.UpdateLives(currentLives);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("EnemyShot"))
        {
            TakeDamage();
        }
    }

    public void TakeDamage()
    {
        if (isInvulnerable) return;

        currentLives--;
        GameManager.Instance.UpdateLives(currentLives);

        if (currentLives <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvulnerabilityCoroutine());
        }
    }

    IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;

        int blinks = Mathf.RoundToInt(invulnerabilityTime / blinkInterval);
        for (int i = 0; i < blinks; i++)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
        }

        spriteRenderer.enabled = true;
        isInvulnerable = false;
    }

    private void Die()
    {
        gameObject.SetActive(false);
        GameManager.Instance.GameOver();
    }
}