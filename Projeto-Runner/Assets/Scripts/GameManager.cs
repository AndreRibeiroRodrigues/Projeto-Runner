using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{

    public int score;
    public static GameManager instance;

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
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
