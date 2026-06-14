using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI foodText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI keyText;

    [Header("Condiciones puerta")]
    public int enemiesRequiredToOpen = 2;
    public Door door;

    private int food = 0;
    private int lives = 3;
    private int enemiesKilled = 0;
    private bool hasKey = false;

    const int foodPerLife = 3;

    [Header("Game Over")]
    public GameObject gameOverPanel;

    [Header("Has Ganado")]
    public GameObject winPanel;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddScore(int points)
    {
        enemiesKilled++;
        door.UpdateVisual();
        UpdateUI();
    }

    public void CollectFood()
    {
        food++;
        if (food >= foodPerLife)
        {
            food = 0;
            lives++;
        }
        UpdateUI();
    }

    public void CollectKey()
    {
        hasKey = true;
        door.UpdateVisual();
        UpdateUI();
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public int GetLives() => lives;

    public bool IsDoorOpen()
    {
        return hasKey && enemiesKilled >= enemiesRequiredToOpen;
    }

    void UpdateUI()
    {
        scoreText.text = "Enemigos derrotados: " + enemiesKilled;
        foodText.text = "Comida: " + food + "/" + foodPerLife;
        livesText.text = "Vidas: " + lives;
        keyText.text = hasKey ? "Llave: SI" : "Llave: NO";
    }

    public void WinGame()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}