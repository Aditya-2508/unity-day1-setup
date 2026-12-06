using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement & Scoring")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int targetCoins = 5;
    [SerializeField] private int pointsPerCoin = 10;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TextMeshProUGUI victoryText;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip gameOverClip;

    private const string HighScoreKey = "HighScore";

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    private Vector2 moveInput;
    private int score = 0;
    private int bestScore = 0;
    private int coinsCollected = 0;
    private float elapsedTime = 0f;
    private bool gameEnded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        // Generate fallback retro tones if custom .wav/.mp3 clips are not assigned yet
        if (coinClip == null) coinClip = CreateToneClip("CoinBeep", 880f, 0.12f);
        if (winClip == null) winClip = CreateToneClip("WinChime", 1175f, 0.45f);
        if (gameOverClip == null) gameOverClip = CreateToneClip("HazardBuzz", 180f, 0.40f);

        bestScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        UpdateScoreUI();

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (gameEnded)
        {
            moveInput = Vector2.zero;
            return;
        }

        elapsedTime += Time.deltaTime;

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
        }

        moveInput = rawInput.normalized;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (gameEnded) return;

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
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }

        if (highScoreText != null)
        {
            highScoreText.text = "Best: " + bestScore;
        }
    }

    void TriggerVictory()
    {
        gameEnded = true;
        rb.linearVelocity = Vector2.zero;
        PlaySound(winClip);

        int timeBonus = Mathf.Max(0, Mathf.RoundToInt((20f - elapsedTime) * 5f));
        score += timeBonus;
        CheckHighScore();
        UpdateScoreUI();

        if (victoryText != null)
        {
            victoryText.text = "You WIN !!!\n+" + timeBonus + " Speed Bonus";
            victoryText.color = Color.yellow;
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    void TriggerGameOver()
    {
        gameEnded = true;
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

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    [ContextMenu("Reset High Score")]
    public void ResetHighScore()
    {
        PlayerPrefs.DeleteKey(HighScoreKey);
        bestScore = 0;
        UpdateScoreUI();
        Debug.Log("High Score reset to 0.");
    }

    // Synthesizes a clean faded sine-wave AudioClip in memory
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