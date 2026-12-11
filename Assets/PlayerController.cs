using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement & Dash")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 1.0f;

    [Header("Scoring")]
    [SerializeField] private int targetCoins = 5;
    [SerializeField] private int pointsPerCoin = 10;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TextMeshProUGUI victoryText;
    [SerializeField] private TextMeshProUGUI victoryButtonText;
    [SerializeField] private GameObject pausePanel;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip dashClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip gameOverClip;

    private const string HighScoreKey = "HighScore";

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    private Color defaultColor;

    private Vector2 moveInput;
    private Vector2 dashDirection;
    private bool isDashing = false;
    private float dashEndTime = 0f;
    private float nextDashTime = 0f;

    private int score = 0;
    private int bestScore = 0;
    private int coinsCollected = 0;
    private float elapsedTime = 0f;
    private bool gameEnded = false;
    private bool hasWon = false;
    private bool isPaused = false;

    void Awake()
    {
        Time.timeScale = 1f;

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        if (spriteRenderer != null)
        {
            defaultColor = spriteRenderer.color;
        }
    }

    void Start()
    {
        if (coinClip == null) coinClip = CreateToneClip("CoinBeep", 880f, 0.12f);
        if (dashClip == null) dashClip = CreateToneClip("DashWhoosh", 520f, 0.10f);
        if (winClip == null) winClip = CreateToneClip("WinChime", 1175f, 0.45f);
        if (gameOverClip == null) gameOverClip = CreateToneClip("HazardBuzz", 180f, 0.40f);

        bestScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        UpdateScoreUI();

        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        if (gameEnded)
        {
            moveInput = Vector2.zero;
            return;
        }

        if (Keyboard.current != null &&
            (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame))
        {
            TogglePause();
        }

        if (isPaused) return;

        elapsedTime += Time.deltaTime;

        if (isDashing && Time.time >= dashEndTime)
        {
            isDashing = false;
            if (spriteRenderer != null)
            {
                spriteRenderer.color = defaultColor;
            }
        }

        Vector2 rawInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                rawInput.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                rawInput.x += 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                rawInput.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                rawInput.y -= 1f;

            moveInput = rawInput.normalized;

            bool dashPressed = Keyboard.current.spaceKey.wasPressedThisFrame ||
                               Keyboard.current.leftShiftKey.wasPressedThisFrame;

            if (dashPressed && !isDashing && Time.time >= nextDashTime && moveInput != Vector2.zero)
            {
                StartDash();
            }
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            rb.linearVelocity = dashDirection * dashSpeed;
        }
        else
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
    }

    public void TogglePause()
    {
        if (isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void StartDash()
    {
        isDashing = true;
        dashDirection = moveInput;
        dashEndTime = Time.time + dashDuration;
        nextDashTime = Time.time + dashCooldown;
        PlaySound(dashClip);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.cyan;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (gameEnded || isPaused) return;

        if (other.CompareTag("Coin"))
        {
            coinsCollected += 1;
            score += pointsPerCoin;
            PlaySound(coinClip);
            CheckHighScore();
            UpdateScoreUI();
            Destroy(other.gameObject);

            if (coinsCollected >= targetCoins)
            {
                TriggerVictory();
            }
        }
        else if (other.CompareTag("Hazard"))
        {
            TriggerGameOver();
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    void CheckHighScore()
    {
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt(HighScoreKey, bestScore);
            PlayerPrefs.Save();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (highScoreText != null) highScoreText.text = "Best: " + bestScore;
    }

    void TriggerVictory()
    {
        gameEnded = true;
        hasWon = true;
        isDashing = false;
        rb.linearVelocity = Vector2.zero;
        PlaySound(winClip);

        int timeBonus = Mathf.Max(0, Mathf.RoundToInt((20f - elapsedTime) * 5f));
        score += timeBonus;
        CheckHighScore();
        UpdateScoreUI();

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        bool hasNextLevel = nextIndex < SceneManager.sceneCountInBuildSettings;

        if (victoryText != null)
        {
            string title = hasNextLevel ? "Level " + currentIndex + " Clear!" : "All Levels Clear!";
            victoryText.text = title + "\n+" + timeBonus + " Speed Bonus";
            victoryText.color = Color.yellow;
        }

        if (victoryButtonText != null)
        {
            victoryButtonText.text = hasNextLevel ? "Next Level" : "Play Again";
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    void TriggerGameOver()
    {
        gameEnded = true;
        hasWon = false;
        isDashing = false;
        rb.linearVelocity = Vector2.zero;
        PlaySound(gameOverClip);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.black;
        }

        if (victoryText != null)
        {
            victoryText.text = "Game Over!";
            victoryText.color = Color.red;
        }

        if (victoryButtonText != null)
        {
            victoryButtonText.text = "Try Again";
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    public void HandleVictoryPanelButton()
    {
        Time.timeScale = 1f;
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (hasWon && nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else if (hasWon)
        {
            // Loop back to Level 1 (Index 1) rather than MainMenu (Index 0)
            SceneManager.LoadScene(1);
        }
        else
        {
            SceneManager.LoadScene(currentIndex);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    [ContextMenu("Reset High Score")]
    public void ResetHighScore()
    {
        PlayerPrefs.DeleteKey(HighScoreKey);
        bestScore = 0;
        UpdateScoreUI();
        Debug.Log("High Score reset to 0.");
    }

    AudioClip CreateToneClip(string clipName, float frequency, float duration)
    {
        int sampleRate = 44100;
        int sampleCount = Mathf.RoundToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float fadeOut = 1f - ((float)i / sampleCount);
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * 0.25f * fadeOut;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}