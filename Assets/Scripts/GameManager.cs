using UnityEngine;
using TMPro; // Thư viện để dùng TextMeshPro

public class GameManager : MonoBehaviour
{
    // Tạo biến static để các script khác dễ dàng gọi đến (Singleton đơn giản)
    public static GameManager instance;

    [Header("Cài đặt UI")]
    public TextMeshProUGUI scoreText; // Kéo ScoreText vào đây

    private int score = 0; // Biến lưu điểm

    private void Awake()
    {
        // Đảm bảo chỉ có 1 GameManager tồn tại
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Reset điểm về 0 khi bắt đầu game
        score = 0;
        UpdateScoreUI();
    }

    // Hàm này sẽ được gọi khi chim bay qua ống
    public void AddScore()
    {
        score++; // Tăng điểm
        UpdateScoreUI(); // Cập nhật lên màn hình
        
        // (Tùy chọn) Thêm âm thanh ăn điểm tại đây nếu muốn
        Debug.Log("Score: " + score); 
    }

    // Cập nhật text hiển thị
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    // Lấy điểm số hiện tại (để các script khác có thể truy cập)
    public int GetScore()
    {
        return score;
    }

    // Reset điểm về 0 (khi bắt đầu game mới)
    public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();
    }
}


