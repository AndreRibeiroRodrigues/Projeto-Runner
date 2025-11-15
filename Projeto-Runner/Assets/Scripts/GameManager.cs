using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public bool paused;
    public int score;
    public static GameManager instance;
    public GameObject gameOverPanel;

    public TextMeshProUGUI ScoreText;
    
    public void IncrementScore()
    {
        score++;
        ScoreText.text = "Score: " + score.ToString();
    }
    private void Awake()
    {
        instance = this;
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // pausa o jogo (opcional)
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        paused = Input.GetKeyDown(KeyCode.Escape);
        if (paused)
        {
            if (Time.timeScale == 1f)
            {
                Time.timeScale = 0f; // Pausa o jogo
            }
            else
            {
                Time.timeScale = 1f; // Retoma o jogo
            }
        }
    }
}
