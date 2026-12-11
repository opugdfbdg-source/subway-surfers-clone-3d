using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int score = 0;
    public bool IsGameOver { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddScore(int amount)
    {
        if (!IsGameOver)
        {
            score += amount;
            UIManager.Instance.UpdateScore(score);
        }
    }

    public void GameOver()
    {
        IsGameOver = true;
        UIManager.Instance.ShowGameOver();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}