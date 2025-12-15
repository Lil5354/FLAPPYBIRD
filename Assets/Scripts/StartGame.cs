using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public GameObject BirdSpin;
    public float rotationSpeed = 150f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    { 
        
    }
    public void StartTheGame()
    {
        SceneManager.LoadScene("MainGame");
    }
}
