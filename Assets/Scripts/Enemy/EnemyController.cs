using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Patrulla")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Transform target;
    private Vector3 originalScale;

    void Start()
    {
        target = pointB;
        originalScale = transform.localScale;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        float dist = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.y),
            new Vector2(target.position.x, target.position.y)
        );

        if (dist < 0.5f)
        {
            target = (target == pointB) ? pointA : pointB;
        }

        // Voltear según dirección
        float dirX = target.position.x - transform.position.x;
        if (dirX > 0)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (dirX < 0)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
    }

    public void Die()
    {
        GameManager.Instance.AddScore(100);
        Destroy(gameObject);
    }
}