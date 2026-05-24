using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public Transform player;
    public TextMeshProUGUI scoreText;
    public PlayerController playerController;   
    private int bestScore;
    public TextMeshProUGUI bestScoreText;

    private int score;

    void Start()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
    }

    void Update()
    {
        score = Mathf.FloorToInt(player.position.z);

        scoreText.text = "Score: " + score;
        if (score > bestScore)
        {
            bestScore = score;

            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }

        bestScoreText.text =
            "Best: " + bestScore;
        
        if (score >= 4000)
            playerController.SetSpeed(70);
        else if (score >= 3000)
            playerController.SetSpeed(60);
        else if (score >= 2500)
            playerController.SetSpeed(50);
        else if (score >= 2000)
            playerController.SetSpeed(40);
        else if (score >= 1500)
            playerController.SetSpeed(30);
        else if (score >= 1000)
            playerController.SetSpeed(20);
        else if (score >= 600)
            playerController.SetSpeed(16);

        else if (score >= 300)
            playerController.SetSpeed(14);

        else if (score >= 100)
            playerController.SetSpeed(12);

        else
            playerController.SetSpeed(10);
    }
}
