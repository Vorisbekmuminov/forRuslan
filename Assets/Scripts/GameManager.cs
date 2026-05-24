using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    private bool isGameOver = false;

    private void Awake()
    {
        // Создаем глобальный экземпляр GameManager
        instance = this;
    }

    public void GameOver()
    {
        // Защита от повторного вызова Game Over
        if (isGameOver)
            return;

        isGameOver = true;

        // Получаем текущий счет игрока
        int score = Mathf.FloorToInt(
            FindFirstObjectByType<ScoreManager>()
                .player.position.z
        );

        // Загружаем сохраненный рекорд
        int best = PlayerPrefs.GetInt(
            "BestScore",
            0
        );

        // Отображаем результат на экране смерти
        finalScoreText.text =
            "Score: " + score +
            "\nBest: " + best;

        // Показываем экран смерти
        gameOverPanel.SetActive(true);

        // Останавливаем игру
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        // Возвращаем нормальное течение времени
        Time.timeScale = 1f;

        // Перезагружаем текущую сцену
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}