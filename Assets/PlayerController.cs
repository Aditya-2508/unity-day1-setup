using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private int score = 0;

    void Awake()
    {
        // Cache the Rigidbody2D reference once at startup
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Read keyboard input every visual frame for responsiveness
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
        // Apply physics velocity on Unity's fixed 50Hz physics tick
        rb.linearVelocity = moveInput * moveSpeed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            score += 1;
            Debug.Log("Coin collected! Score: " + score);
            Destroy(other.gameObject);
        }
    }
}