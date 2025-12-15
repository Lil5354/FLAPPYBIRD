using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class EndGame : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TMP_Text FinalScoreText;

    void Start()
    {
        EventSystem.current.enabled = true;
        // Sử dụng GameManager nếu có, nếu không thì dùng BlueBird.score
        int finalScore = 0;
        if (GameManager.instance != null)
        {
            finalScore = GameManager.instance.GetScore();
        }
        else
        {
            finalScore = BlueBird.score;
        }
        FinalScoreText.text = "Your Score\n" + finalScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TryAgain()
    {
        BlueBird.isAlive = true;
        BlueBird.score = 0;
        // Reset điểm trong GameManager nếu có
        if (GameManager.instance != null)
        {
            GameManager.instance.ResetScore();
        }
        SceneManager.LoadScene("MainGame");
    }
}
