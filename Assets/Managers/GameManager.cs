using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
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
    [Header("Pause")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private string menuSceneName = "MainMenu";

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
    private bool isPaused = false;
    private bool isGameOver = false;

    public bool IsPaused => isPaused;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        pausePanel.SetActive(false);
        roundText.gameObject.SetActive(false);
        bombFlashImage.gameObject.SetActive(false);
    }

    void Start()
    {
        UpdateScoreText();
    }

    void OnEnable()
    {
        pauseAction.action.Enable();
        pauseAction.action.started += OnPause;
    }

    void OnDisable()
    {
        pauseAction.action.started -= OnPause;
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

    private void UpdateScoreText()
    {
        scoreText.text = "Puntos: " + score;
    }

    public void PlayBombFlash()
    {
        AudioManager.Instance.PlayBomb();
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

    public void TryDropPowerUp(Vector3 position)
    {
        if (powerUpPrefabs.Length == 0) return;
        if (Random.value > powerUpDropChance) return;

        GameObject prefab = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
        Instantiate(prefab, position, Quaternion.identity);
    }

    private void OnPause(InputAction.CallbackContext ctx)
    {
        if (isGameOver) return;

        if (isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        AudioManager.Instance.SetMusicPaused(true);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        AudioManager.Instance.SetMusicPaused(false);
    }

    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        finalScoreText.text = "Ronda " + currentRound + "\nPuntos: " + score;
        gameOverPanel.SetActive(true);
        AudioManager.Instance.PlayGameOver();
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}