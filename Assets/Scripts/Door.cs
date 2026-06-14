using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite spriteClosed;
    public Sprite spriteOpen;

    [Header("Efecto entrada")]
    public float fadeSpeed = 2f;

    private SpriteRenderer sr;
    private bool isOpen = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = spriteClosed;
    }

    public void UpdateVisual()
    {
        if (GameManager.Instance.IsDoorOpen() && !isOpen)
        {
            isOpen = true;
            sr.sprite = spriteOpen;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && isOpen)
        {
            StartCoroutine(EnterDoor(other.gameObject));
        }
    }

    IEnumerator EnterDoor(GameObject player)
    {
        // Desactivar control del jugador
        player.GetComponent<PlayerController>().enabled = false;

        SpriteRenderer playerSr = player.GetComponent<SpriteRenderer>();
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();

        // Parar al jugador
        playerRb.velocity = Vector2.zero;
        playerRb.gravityScale = 0;

        // Mover hacia el centro de la puerta y reducir tamaño
        Vector3 targetPos = transform.position;
        Vector3 originalScale = player.transform.localScale;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            player.transform.position = Vector3.Lerp(player.transform.position, targetPos, t);
            player.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
            playerSr.color = new Color(1, 1, 1, 1 - t);
            yield return null;
        }

        player.SetActive(false);
        GameManager.Instance.WinGame();
    }
}