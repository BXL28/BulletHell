using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class restart : MonoBehaviour
{
    public GameObject gameOverScreen;
    
    public ScoreManager scoreManager;
    public Text finalHighScore; 
    public Text finalScore;

    public void gameOver() { 

        gameOverScreen.SetActive(true);
        if (scoreManager != null)
        {
            scoreManager.ShowGameOverStats();
        }

        if (finalScore != null && scoreManager != null)
        {
            finalScore.text = "Score: " + scoreManager.GetScore();
        }

        if (finalHighScore != null && scoreManager != null)
        {
            finalHighScore.text = "High Score: " + scoreManager.GetHighScore();
        }






    }

    public void again() {

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }
}
