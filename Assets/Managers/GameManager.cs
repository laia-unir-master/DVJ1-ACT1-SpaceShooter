using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;

    [Space]
    [Header("Rounds")]
    [SerializeField] private float roundTextDuration = 2f;

    private int score = 0;
    private int currentRound = 0;

        void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        roundText.gameObject.SetActive(false);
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

    public void UpdateLives(int lives)
    {
        livesText.text = "Vidas: " + lives;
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
}