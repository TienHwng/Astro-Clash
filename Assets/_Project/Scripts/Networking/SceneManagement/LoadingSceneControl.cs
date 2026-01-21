using System.Collections;
using Unity.Netcode; 
using UnityEngine;
using UnityEngine.UI; // Thư viện UI (Để dùng Slider)
using UnityEngine.SceneManagement; // Thư viện Scene
using TMPro;
public class LoadingSceneControl : NetworkBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Slider progressBar; // Biến để chứa thanh Slider
    [SerializeField] private TextMeshProUGUI progressText;  // Biến chứa Text %

    [Header("Settings")]
    [SerializeField] private float fakeDuration = 3.0f; // Thời gian giả vờ load (giây)

    private void Start()
    {
        // 1. Ngay khi vào Scene, bắt đầu chạy thanh loading (Visual Effect)
        // Việc này chạy trên cả máy Host và Client để ai cũng thấy mượt.
        StartCoroutine(RunFakeLoading());

        // 2. Lên lịch chuyển cảnh (Logic Mạng)
        // Chỉ có SERVER (Host) mới có quyền ra lệnh chuyển sang màn chơi thật.
        // Client không được chạy đoạn này, nếu chạy sẽ gây lỗi.
        if (NetworkManager.Singleton.IsServer)
        {
            StartCoroutine(ServerWaitAndLoadGame());
        }
    }

    // Coroutine: Làm thanh trượt chạy từ từ
    private IEnumerator RunFakeLoading()
    {
        float timer = 0f;
        progressBar.value = 0f; // Reset về 0

        while (timer < fakeDuration)
        {
            timer += Time.deltaTime; // Cộng dồn thời gian
            
            // Tính % (từ 0 đến 1)
            float progress = Mathf.Clamp01(timer / fakeDuration);
            
            // Cập nhật UI
            progressBar.value = progress;
            
            // Nếu có Text thì cập nhật luôn (VD: "Loading... 45%")
            if (progressText != null)
                progressText.text = $"{(int)(progress * 100)}%";

            yield return null; // Đợi đến frame tiếp theo
        }

        // Đảm bảo kết thúc luôn là 100%
        progressBar.value = 1f;
        if (progressText != null) progressText.text = "100%";
    }

    // Coroutine: Chờ loading xong thì chuyển map
    private IEnumerator ServerWaitAndLoadGame()
    {
        // Server cũng phải đợi thanh loading chạy xong cho đồng bộ với mọi người
        yield return new WaitForSeconds(fakeDuration);

        // Đợi thêm 0.5 giây cho chắc chắn
        yield return new WaitForSeconds(0.5f);

        // LỆNH QUAN TRỌNG NHẤT: Chuyển tất cả sang GameScene
        // LoadSceneMode.Single: Đóng LoadingScene lại, mở GameScene ra.
        NetworkManager.Singleton.SceneManager.LoadScene(SceneName.GameScene.ToString(), LoadSceneMode.Single);
    }
}