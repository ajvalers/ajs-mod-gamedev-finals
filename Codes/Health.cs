
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class Health : MonoBehaviour
{
    [SerializeField] int playerLives = 3;
    [SerializeField] int score = 0;
    [SerializeField] TMP_Text scoreText, livesText;

    void Update()
    {
        {
            livesText.text = playerLives.ToString() + " HITS UNTIL YOUR DAMNATION...";
            scoreText.text = score.ToString() + " PTS";
        }
    }
    private void Awake()
    {
        int numGameSessions = FindObjectsOfType<Health>().Length;
        if (numGameSessions > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    public void ProcessPlayerDeath()
    {
        if (playerLives > 1)
        {
            TakeLife();
        }
        else
        {
            RestGame();
        }
    }
    private void TakeLife()
    {
        playerLives -= 1;
    }

    public void AddScore()
    {
        score += 5;
    }

    private void RestGame()
    {
        SceneManager.LoadScene(0); Destroy(gameObject);
    }
}