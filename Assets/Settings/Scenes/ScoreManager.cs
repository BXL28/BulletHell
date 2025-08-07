using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text scoreText;
    public Text highScoreText;
    public ScreenCollider[] screenColliders;

    private int score = 0;
    private int highScore = 0;

    private bool boost10Applied = false;
    private bool boost20Applied = false;
    public bool hit = false;
    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        scoreText.text = "Score: 0";
        highScoreText.text = "High Score: " + highScore;

    }

    public void AddPoint()
    {
        score++;
        scoreText.text = "Score: " + score;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        if (score >= 10 && !boost10Applied)
        {
            foreach (ScreenCollider sc in screenColliders)
            {
                sc.BoostSpeed(200f);
            }
            boost10Applied = true;
            Debug.Log("Speed boosted at score 10");
        }

        if (score >= 20 && !boost20Applied)
        {
            foreach (ScreenCollider sc in screenColliders)
            {
                sc.BoostSpeed(200f);
            }
            boost20Applied = true;
            Debug.Log("Speed boosted at score 20");
        }
    }

    public void ShowGameOverStats()
    {
        highScoreText.text = "High Score: " + highScore;
        highScoreText.gameObject.SetActive(true);

        if (scoreText != null)
        {
            scoreText.text = "Final Score: " + score;
            scoreText.gameObject.SetActive(true);
        }
    }

    public int GetHighScore()
    {
        return highScore;
    }

    public int GetScore()
    {
        return score;
    }



}