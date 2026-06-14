using UnityEngine;

public class EnemyHead : MonoBehaviour
{
    private EnemyController enemy;

    void Start()
    {
        enemy = GetComponentInParent<EnemyController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Solo cuenta si el jugador viene desde arriba
            Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
            if (playerRb != null && playerRb.velocity.y < -0.1f)
            {
                enemy.Die();

                // Rebotar al jugador hacia arriba
                playerRb.velocity = new Vector2(playerRb.velocity.x, 8f);
            }
        }
    }
}