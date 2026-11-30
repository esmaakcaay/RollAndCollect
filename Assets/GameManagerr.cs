
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManagerr : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI winText;

    private int score = 0;
    public int totalCollectibles = 5;

    void Start()
    {
        scoreText.text = "Skor: 0 / " + totalCollectibles;

        levelText.text = "Seviye: " +
            (SceneManager.GetActiveScene().buildIndex + 1);

        winText.gameObject.SetActive(false);
    }

    public void AddScore()
    {
        score++;

        scoreText.text = "Skor: " + score +
            " / " + totalCollectibles;

        if (score >= totalCollectibles)
        {
            int nextLevel =
                SceneManager.GetActiveScene().buildIndex + 1;

            if (nextLevel < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextLevel);
            }
            else
            {
                winText.gameObject.SetActive(true);
            }
        }
    }
}
