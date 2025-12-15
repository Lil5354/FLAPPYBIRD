using UnityEngine;
using UnityEngine.UI;

public class GameControl : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject backGround;
    private bool isPaused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PauseGame()
    {
        if(!isPaused)
        {
            Time.timeScale = 0f;
            isPaused = true;
            pausePanel.SetActive(true);
            backGround.SetActive(true);
        }
    }

    public void ResumeGame()
    {
        Debug.Log("Resume pressed" + isPaused);
        if (isPaused)
        {
            Time.timeScale = 1f;
            isPaused = false;
            pausePanel.SetActive(false);
            backGround.SetActive(false);
        }
    }
}
