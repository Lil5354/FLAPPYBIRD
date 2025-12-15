using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using UnityEngine.EventSystems;

public class BlueBird : MonoBehaviour
{
    public Animator animator;
    private Rigidbody2D myBody;
    float speed = 3;
    // Giữ lại biến static để tương thích với code cũ (EndGame.cs, v.v.)
    public static int score = 0;
    public TMP_Text ScoreText; // Có thể giữ lại hoặc xóa, tùy bạn muốn dùng GameManager hay không
    public AudioSource pingAudio, dieAudio, flyAudio;
    public static bool isAlive = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myBody = GetComponent<Rigidbody2D>();
        // Nếu có GameManager, không cần set text ở đây nữa
        if (ScoreText != null)
        {
            ScoreText.text = "0";
        }
        animator.SetBool("isAlive", true);
    }

    // Update is called once per frame
    void Update()
    {
        BirdMovement();
    }

    void BirdMovement()
    {
        if (isAlive)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                myBody.linearVelocity = new Vector2(myBody.linearVelocity.x, speed);
                flyAudio.PlayOneShot(flyAudio.clip);
                animator.SetBool("Jump", true);
            }
            if (myBody.linearVelocity.y > 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 40);
            }
            else if (myBody.linearVelocity.y == 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
            else if (myBody.linearVelocity.y < 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, -40);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Xử lý tính điểm - nếu có GameManager thì dùng GameManager, nếu không thì dùng cách cũ
        if (collision.tag == "PipeHolder")
        {
            // Sử dụng GameManager nếu có
            if (GameManager.instance != null)
            {
                GameManager.instance.AddScore();
                score = GameManager.instance.GetScore(); // Đồng bộ với biến static để tương thích
            }
            else
            {
                // Fallback về cách cũ nếu không có GameManager
                score++;
                if (ScoreText != null)
                {
                    ScoreText.text = score.ToString();
                }
            }
            pingAudio.PlayOneShot(pingAudio.clip);
        }
        if(collision.tag == "Pipe" || collision.tag == "Ground")
        {
            DieMovement();
        }
    }

    private void DieMovement()
    {
        EventSystem.current.enabled = false;
        GetComponent<SpriteRenderer>().sortingOrder = 1;
        isAlive = false;
        animator.SetBool("isAlive", false);
        myBody.linearVelocity = Vector2.zero;
        myBody.gravityScale = 3f;
        GetComponent<Collider2D>().enabled = false;
        dieAudio.PlayOneShot(dieAudio.clip);
        StartCoroutine(ShowSceneGameOver());
    }

    IEnumerator ShowSceneGameOver()
    {
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("GameOver");
    }
}
