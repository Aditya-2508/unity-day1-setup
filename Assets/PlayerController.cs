using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TextMeshProUGUI victoryText;
    [SerializeField] private int targetScore = 5;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveInput;
    private int score = 0;
    private bool gameEnded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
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
            score += 1;
            UpdateScoreUI();
            Destroy(other.gameObject);

            if (score >= targetScore)
            {
                TriggerVictory();
            }
        }
        else if (other.CompareTag("Hazard"))
        {
            TriggerGameOver();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    void TriggerVictory()
    {
        gameEnded = true;
        rb.linearVelocity = Vector2.zero;

        if (victoryText != null)
        {
            victoryText.text = "You WIN !!!";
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
        Debug.Log("Hit a Hazard! Click Play Again to restart.");
    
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
}