using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int score= 0;
    public TMP_Text scoreText;
    


    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        UpdateScoreUi();
    }

    public void AddScore(int value)
    {
        score += value;
        UpdateScoreUi();
    }
    void UpdateScoreUi()
    { if(scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}
