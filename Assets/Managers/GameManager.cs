using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text bombsText;
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private Image bombFlashImage;

    [Space]
    [Header("Rounds")]
    [SerializeField] private float roundTextDuration = 2f;

    [Space]
    [Header("Bomb")]
    [SerializeField] private float bombFlashDuration = 0.4f;
    [SerializeField] private float bombFlashMaxAlpha = 0.8f;
        [Space]
    [Header("PowerUps")]
    [SerializeField] private GameObject[] powerUpPrefabs;
    [SerializeField, Range(0f, 1f)] private float powerUpDropChance = 0.15f;

    private int score = 0;
    private int currentRound = 0;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        roundText.gameObject.SetActive(false);
        bombFlashImage.gameObject.SetActive(false);
    }

    void Start()
    {
        UpdateScoreText();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScoreText();
    }
    public void RemoveScore(int points)
    {
        score = Mathf.Max(0, score - points);
        UpdateScoreText();
    }

    public void UpdateLives(int lives)
    {
        livesText.text = "Vidas: " + lives;
    }

    public void UpdateBombs(int bombs)
    {
        bombsText.text = "Bombas: " + bombs;
    }

    public void PlayBombFlash()
    {
        StartCoroutine(BombFlashCoroutine());
    }

    IEnumerator BombFlashCoroutine()
    {
        bombFlashImage.gameObject.SetActive(true);
        Color flashColor = bombFlashImage.color;

        float timer = 0f;
        while (timer < bombFlashDuration)
        {
            timer += Time.deltaTime;
            flashColor.a = Mathf.Lerp(bombFlashMaxAlpha, 0f, timer / bombFlashDuration);
            bombFlashImage.color = flashColor;
            yield return null;
        }

        bombFlashImage.gameObject.SetActive(false);
    }

    public void ShowRound(int round)
    {
        currentRound = round;
        StartCoroutine(ShowRoundCoroutine());
    }

    IEnumerator ShowRoundCoroutine()
    {
        roundText.text = "RONDA " + currentRound;
        roundText.gameObject.SetActive(true);
        yield return new WaitForSeconds(roundTextDuration);
        roundText.gameObject.SetActive(false);
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        finalScoreText.text = "Ronda " + currentRound + "\nPuntos: " + score;
        gameOverPanel.SetActive(true);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void UpdateScoreText()
    {
        scoreText.text = "Puntos: " + score;
    }
    public void TryDropPowerUp(Vector3 position)
    {
        if (powerUpPrefabs.Length == 0) return;
        if (Random.value > powerUpDropChance) return;

        GameObject prefab = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
        Instantiate(prefab, position, Quaternion.identity);
    }
}