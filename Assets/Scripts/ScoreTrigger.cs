using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem vật va chạm có phải là Chim (Bird) không
        // Đảm bảo GameObject "Bird" của bạn có Tag là "Player" hoặc "Bird"
        if (collision.gameObject.CompareTag("Player")) 
        {
            // Gọi hàm tăng điểm bên GameManager
            if (GameManager.instance != null)
            {
                GameManager.instance.AddScore();
            }
        }
    }
}


