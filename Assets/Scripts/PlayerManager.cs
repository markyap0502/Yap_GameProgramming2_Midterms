using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    [SerializeField]
    public TextMeshProUGUI scoreText, finalScore;
    public GameObject gameOverPanel;
    public int score;

    private void Start()
    {
        score = 0;
    }

    private void Update()
    {
        scoreText.text = score.ToString();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Collectible")
        {
            score++;
        }
        if (collision.tag == "Enemy")
        {
            Time.timeScale = 0;
            finalScore.text = scoreText.text; 
            gameOverPanel.SetActive(true);
        }
    }

    public void ResetGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
