# Astro-Clash Mobile: Recoil Arena — Cài đặt và chơi

Bản nháp của TV1 (Core & Integration). Các mục đánh dấu **[CẦN ĐIỀN]** phải được cập nhật sau khi chốt release.

## 1. Thông tin bản build

| Mục | Giá trị |
| --- | --- |
| Unity | 6000.3.26f1 |
| Netcode for GameObjects | 2.13.3 |
| Package name (Android / iOS) | `com.astroclash.mobile` |
| Version | 1.0 (Android version code 1) |
| Hướng màn hình | Landscape |
| Commit / tag của APK | **[CẦN ĐIỀN]** |
| Thiết bị đã test | **[CẦN ĐIỀN: model máy, phiên bản Android]** |

Mọi máy chơi chung phải dùng bản build từ **cùng một commit**. Khác phiên bản NGO hoặc khác code thì không kết nối được.

## 2. Cài đặt

### Android
1. Chép `AstroClash_Mobile_v1.0.apk` vào điện thoại.
2. Cho phép cài ứng dụng từ nguồn không xác định khi hệ thống hỏi.
3. Mở **Astro-Clash**.

### PC / Mac (để làm host hoặc test)
Mở file build trong thư mục `Builds/`. Hoặc mở project bằng Unity 6000.3.26f1 và nhấn Play.

## 3. Cách chơi

- Dùng joystick để xoay tàu. Tàu bắn về hướng đó và bị đẩy ngược lại (recoil).
- Dùng lực giật để di chuyển trong đấu trường không trọng lực.
- Mỗi tàu có 3 HP. Trúng đạn mất 1 HP, về 0 thì tàu nổ và hồi sinh sau khoảng 3 giây.
- Đạn có số lượng giới hạn và nạp lại dần.

### Luật trận
- Mỗi trận kéo dài **120 giây**.
- Hạ được đối thủ thì cộng 1 kill.
- Hết giờ, ai nhiều kills hơn thì thắng. Bằng nhau hoặc không ai có kill thì hòa (DRAW). Chơi một mình sẽ hiện TIME UP.
- Màn kết quả hiện số kills của từng người. **Host** bấm **Play Again** để bắt đầu trận mới (reset thời gian, kills và HP). Client chờ ở dòng *Waiting for host...*.

### Điều khiển
Mọi nền tảng dùng cùng giao diện: joystick ở góc dưới trái; nút **FIRE**, **DASH** và **POWER** ở góc dưới phải.

| Thao tác | Điện thoại | PC |
| --- | --- | --- |
| Xoay tàu và ngắm | Kéo joystick | **W A S D** hoặc phím mũi tên (hoặc kéo joystick bằng chuột) |
| Bắn | Nút FIRE | **Enter** hoặc bấm nút FIRE bằng chuột |
| Dash (giữ để quay, thả để dừng) | Nút DASH | **Space**, chuột phải hoặc nút DASH |
| Dùng Power-Up | Nút POWER | phím **'** (dấu nháy đơn), **Q** hoặc nút POWER |

## 4. Chơi nhiều người

### Cùng Wi-Fi (LAN)
1. Cả hai máy nối cùng một mạng Wi-Fi.
2. Máy host chọn **Host**. Nhập IP và port nếu cần (port mặc định **[CẦN XÁC NHẬN: 7777]**).
3. Máy còn lại nhập IP của host rồi chọn **Join**.
4. Nếu không kết nối được, kiểm tra tường lửa của host có chặn UDP đến port trên không.

### Qua Internet bằng Tailscale
Bạn của TV1 đã thử và báo thành công. Chưa có log đi kèm. Khi có số liệu, điền vào đây:
- IP Tailscale của host: **[CẦN ĐIỀN]**
- Port: **[CẦN ĐIỀN]**
- Có cần mở firewall UDP không: **[CẦN ĐIỀN]**

### iOS
Bản iOS chưa được thử trên iPhone thật. Khi build, post-build script `Assets/_Project/Scripts/Editor/IOSPostBuild.cs` thêm `NSLocalNetworkUsageDescription` để iOS cho phép kết nối mạng nội bộ.

## 5. Build từ source

1. Cài Unity 6000.3.26f1 (kèm Android Build Support, và iOS Build Support nếu cần).
2. Cài **Git LFS** (`git lfs install`) trước khi clone, vì repo lưu `.png` và `.wav` bằng LFS.
3. Mở project, chọn scene `GameScene_Quang`.
4. **File → Build Profiles**, chọn Android (hoặc iOS), rồi Build.
5. Không cập nhật package (Input System, Multiplayer Services...) giữa các lần build để giữ cùng phiên bản.

## 6. Known Issues

Chỉ ghi những gì đã quan sát được.

| Vấn đề | Tác động | Ghi chú |
| --- | --- | --- |
| Cảnh báo TMP *No Font Asset* | Không chặn chơi | Chờ TV2 gán font |
| Cảnh báo *Rigidbody2D but no NetworkRigidbody2D* trên prefab tàu | Chưa thấy lỗi | Không thêm component vì sẽ đổi cách đồng bộ vật lý. Chỉ xem xét nếu tàu giật qua mạng |
| iOS chưa test trên máy thật | Không rõ | Mới có kế hoạch build iOS Simulator |
| Tailscale chưa có log | Chưa xác nhận bằng số liệu | Xem mục 4 |
| Mất kết nối giữa trận (TC-06) | **[CẦN TEST]** | |
| Chơi liên tục 10 trận (TC-07) | **[CẦN TEST]** | |
| FPS và bộ nhớ trên máy thật (TC-09) | **[CẦN ĐO]** | Chỉ ghi KPI sau khi đo thật |
