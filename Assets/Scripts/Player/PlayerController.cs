using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Fuerza de salto")]
    public float jumpForceMin = 2f;
    public float jumpForceMax = 20f;
    public float jumpForceStep = 5f;

    [Header("Suelo")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("UI")]
    public TextMeshProUGUI jumpForceText;

    [Header("Daño")]
    public float knockbackForce = 5f;
    public int blinkCount = 4;
    public float blinkDuration = 0.1f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isGrounded;
    private bool isInvincible = false;

    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
        UpdateJumpUI();
    }

    void Update()
    {
        if (isInvincible) return;

        // --- Movimiento horizontal ---
        float input = 0f;
        if (Input.GetKey(KeyCode.RightArrow)) input = 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) input = -1f;
        rb.velocity = new Vector2(input * moveSpeed, rb.velocity.y);

        // Voltear según dirección
        if (input > 0)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (input < 0)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);

        // --- Ajuste de fuerza de salto ---
        if (Input.GetKey(KeyCode.RightBracket))
        {
            jumpForce += jumpForceStep * Time.deltaTime;
            jumpForce = Mathf.Clamp(jumpForce, jumpForceMin, jumpForceMax);
            UpdateJumpUI();
        }
        if (Input.GetKey(KeyCode.Slash))
        {
            jumpForce -= jumpForceStep * Time.deltaTime;
            jumpForce = Mathf.Clamp(jumpForce, jumpForceMin, jumpForceMax);
            UpdateJumpUI();
        }

        // --- Comprobar si está en el suelo ---
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // --- Salto ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !isInvincible)
        {
            // Empujón hacia atrás
            Vector2 knockbackDir = (transform.position - collision.transform.position).normalized;
            rb.velocity = new Vector2(knockbackDir.x * knockbackForce, knockbackForce);

            GameManager.Instance.LoseLife();

            if (GameManager.Instance.GetLives() <= 0)
                Destroy(gameObject);
            else
                StartCoroutine(BlinkAndInvincible());
        }
    }

    IEnumerator BlinkAndInvincible()
    {
        isInvincible = true;

        for (int i = 0; i < blinkCount; i++)
        {
            sr.enabled = false;
            yield return new WaitForSeconds(blinkDuration);
            sr.enabled = true;
            yield return new WaitForSeconds(blinkDuration);
        }

        isInvincible = false;
    }

    void UpdateJumpUI()
    {
        if (jumpForceText != null)
            jumpForceText.text = "Fuerza de salto: " + jumpForce.ToString("F1");
    }
}