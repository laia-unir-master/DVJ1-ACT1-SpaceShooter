using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private int livesCap = 5;
    [SerializeField] private float invulnerabilityTime = 1.5f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Space]
    [Header("Shield")]
    [SerializeField] private GameObject shieldVisual;

    private int currentLives;
    private bool isInvulnerable = false;
    private bool isShielded = false;
    private SpriteRenderer spriteRenderer;
    private Coroutine shieldCoroutine;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentLives = maxLives;
        shieldVisual.SetActive(false);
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
        if (isInvulnerable || isShielded) return;

        currentLives--;
        GameManager.Instance.UpdateLives(currentLives);
        AudioManager.Instance.PlayHurt();

        if (currentLives <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvulnerabilityCoroutine());
        }
    }

    public void AddLife()
    {
        if (currentLives < livesCap)
        {
            currentLives++;
            GameManager.Instance.UpdateLives(currentLives);
        }
    }

    public void ActivateShield(float duration)
    {
        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
        }
        shieldCoroutine = StartCoroutine(ShieldCoroutine(duration));
    }

    IEnumerator ShieldCoroutine(float duration)
    {
        isShielded = true;
        shieldVisual.SetActive(true);
        yield return new WaitForSeconds(duration);
        isShielded = false;
        shieldVisual.SetActive(false);
        shieldCoroutine = null;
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