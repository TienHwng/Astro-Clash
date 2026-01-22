using Unity.Netcode;
using Unity.Netcode.Transports.UTP; // <--- QUAN TRỌNG: Thêm thư viện này
using UnityEngine;

public class AutoStartTest : MonoBehaviour
{
    private void Start()
    {
        // --- BƯỚC FIX LỖI ---
        // Lấy component UnityTransport ra
        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        
        // Ép nó dùng địa chỉ Localhost (127.0.0.1) và cổng 7777
        // Việc này sẽ ghi đè cấu hình Relay mặc định, giúp chạy Offline không tốn API.
        transport.SetConnectionData("127.0.0.1", 7777);

        // --------------------

        Debug.Log("BOOTSTRAP: Đang khởi động Host Local (Offline Mode)...");
        
        // Bây giờ StartHost sẽ dùng cấu hình Localhost vừa set ở trên
        if (NetworkManager.Singleton.StartHost())
        {
            Debug.Log("Host Started! Loading Scene...");
            
            // Chỉ load scene khi Host đã start thành công
            NetworkManager.Singleton.SceneManager.LoadScene(
                SceneName.LoadingScene.ToString(), 
                UnityEngine.SceneManagement.LoadSceneMode.Single
            );
        }
        else
        {
            Debug.LogError("Không thể Start Host!");
        }
    }
}