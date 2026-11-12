# Tính năng AI — Đặc tả nháp

> Giảng viên yêu cầu game phải tích hợp AI, và có bot là đủ. Bot (AI-01 tới AI-03) đáp ứng yêu cầu đó; AI-04 và AI-05 là hướng phát triển, chưa làm bây giờ. File này mô tả các tính năng AI dự kiến để làm nguồn cho A01 (use case, acceptance criteria, kiến trúc, API). Mọi con số là giá trị đề xuất, cần chỉnh sau khi playtest.
> MoSCoW ở đây là đề xuất, chờ nhóm chốt (xem `decisions.md`).

| Mã | Tính năng | MoSCoW đề xuất |
| --- | --- | --- |
| AI-01 | Bot đối thủ | Must |
| AI-02 | 3 mức độ khó | Must |
| AI-03 | Thêm bot vào phòng LAN/Online | Must (chốt ngày 2026-11-02) |
| AI-04 | AI Coach sau trận (LLM qua backend) | Won't (bản này; hướng phát triển) |
| AI-05 | Bot học máy (ML-Agents) | Won't (bản này) |

## AI-01 — Bot đối thủ

Bot điều khiển một tàu như người chơi: cùng luật recoil, ArcDash, đạn giới hạn, power-up. Bot **không gian lận**: chỉ dùng thông tin người chơi cũng thấy được, và đi qua cùng đường input (ngắm, bắn, dash, dùng power-up) như người.

**Máy trạng thái hữu hạn (FSM):** Là Must, kể cả Evade (chốt ngày 2026-11-02). `BotBrain.Think()` hiện dùng danh sách ưu tiên, không có Evade, và sẽ được viết lại theo các state này trước A02.

| Trạng thái | Khi nào vào | Làm gì |
| --- | --- | --- |
| Roam | Không có mục tiêu trong tầm | Bắn nhẹ để di chuyển tới vùng trống hoặc power-up |
| Chase | Có mục tiêu ngoài tầm bắn hiệu quả | Bắn ngược hướng mục tiêu để recoil đẩy tàu lại gần |
| Attack | Mục tiêu trong tầm và có đường bắn trực tiếp (qua 1 lần ricochet ở mức Hard: Should, FR-31) | Ngắm có dự đoán rồi bắn |
| Evade | Có đạn sắp trúng (dự đoán va chạm trong T giây tới) | ArcDash hoặc bắn để né |
| Collect | Có power-up gần hơn mục tiêu | Di chuyển tới nhặt |
| Reload | Hết đạn | Giữ khoảng cách, né, chờ hồi đạn |

Bot ra quyết định theo chu kỳ (ví dụ mỗi 0,1–0,3 giây tùy độ khó), không mỗi frame, để tiết kiệm CPU trên điện thoại.

**Ngắm có dự đoán (lead targeting):** với mục tiêu ở vị trí P, vận tốc V, đạn tốc độ s bắn từ vị trí B, tìm thời gian chạm t nhỏ nhất dương thỏa |P + V·t − B| = s·t, rồi ngắm vào P + V·t. Cộng sai số góc ngẫu nhiên theo độ khó.

**Recoil để di chuyển:** muốn đi theo hướng D thì bắn theo hướng −D. Vận tốc sau khi bắn: v' = v + (−d̂ · lựcGiật / khốiLượng).

**Phản xạ đạn (ricochet):** hướng sau va chạm r = d − 2(d·n)n, với n là pháp tuyến tường. Bot có thể tính trước 1 lần nảy để bắn vòng. Trong code hiện tại đạn không nảy (biến mất ở lần va chạm đầu), nên đạn nảy và kiểu bắn này là **Should** (FR-31, quyết định 2026-11-02).

## AI-02 — Mức độ khó

Giá trị của bản build đang chạy (`Bots.Profile()` trong `Bots.cs`), giống chương 2, Bảng 2.28 (quyết định 2026-11-12).

| Tham số | Easy | Normal | Hard |
| --- | --- | --- | --- |
| Chu kỳ ra quyết định | 0,25 s | 0,12 s | 0,07 s |
| Sai số ngắm | ±15° | ±7° | ±3° |
| Hệ số ngắm đón (ngắm dự đoán) | 0,2 | 0,7 | 0,95 |
| Khoảng nghỉ giữa hai phát bắn | 0,8–1,3 s | 0,4–0,8 s | 0,28–0,5 s |
| Tầm giao chiến | 16 đơn vị | 22 đơn vị | 26 đơn vị |
| Xác suất mỗi lần quyết định lao (dash) vào địch trong 7 đơn vị | 8% | 25% | 40% |
| Thời gian chờ giữa hai vật phẩm | 3 s | 1,2 s | 0,6 s |
| Xác suất né viên đạn sắp trúng trong 0,5 s (trạng thái Evade, **sắp làm**, W-04) | 20% | 50% | 85% |
| Bắn qua ricochet (Should, FR-31, chưa làm) | Không | Không | Có |

Hiện các giá trị này viết trong `Bots.cs`; W-03 chuyển nguyên sang ScriptableObject (`BotProfileSO`) để chỉnh không cần sửa code. Acceptance criteria đo được, ví dụ: trong 20 trận thử Easy, người chơi mới thắng ít nhất 70%.

## AI-03 — Bot trong phòng LAN/Online

- Host thêm hoặc xóa bot trong phòng chờ, chọn một độ khó chung cho mọi bot trong trận (Must, FR-22). Chọn độ khó cho từng bot là Should (FR-32, quyết định 2026-11-02).
- Bot chạy trên máy host (host-authoritative), được đồng bộ tới client như một người chơi thường.
- Bot chiếm một chỗ trong giới hạn 8 tàu mỗi trận (chốt ngày 2026-11-02).
- Host rời phòng thì bot biến mất cùng trận.

## AI-04 — AI Coach sau trận (hướng phát triển, chưa làm bây giờ)

> Giữ lại làm thiết kế cho sau này. A01 có thể trình bày như hướng phát triển; phần này không nằm trong phạm vi nghiệm thu A02.

**Luồng:** hết trận → app gom thống kê trận → gửi lên backend → backend gọi LLM với prompt cố định → trả về 3 lời khuyên ngắn → app hiển thị trên màn kết quả.

**Dữ liệu gửi đi (không có thông tin cá nhân):** mode, thời lượng, số phát bắn, tỉ lệ trúng, số kill, số lần chết, số lần tự sát, số lần dùng ArcDash, power-up đã dùng, nguyên nhân chết phổ biến.

**API đề xuất:**
- `POST /coach/analyze` — body là thống kê trận; trả `{ "tips": ["...", "...", "..."] }`.
- Lỗi: 400 (dữ liệu sai), 401 (chưa đăng nhập), 429 (vượt giới hạn số lần gọi mỗi ngày), 503 (LLM không phản hồi).
- App xử lý: 429 và 503 hoặc mất mạng → hiện lời khuyên dựng sẵn theo luật đơn giản (ví dụ tỉ lệ trúng < 20% → gợi ý ngắm dự đoán), không chặn người chơi.

**Bảo mật:** API key của LLM chỉ ở backend. App gọi backend bằng HTTPS với token đăng nhập. Giới hạn số lần gọi mỗi người mỗi ngày để kiểm soát chi phí.

## AI-05 — Bot học máy (Won't)

Đã cân nhắc Unity ML-Agents (reinforcement learning). Loại khỏi bản này vì cần huấn luyện bằng Python tốn thời gian, khó kết hợp với Netcode, và khó giải thích khi vấn đáp. Ghi vào Won't để A01 cho thấy đã cân nhắc và có lý do.
