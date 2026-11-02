# Nhật ký quyết định

> Mọi quyết định quan trọng ghi ở đây kèm ngày, lý do và người quyết. Sau khi nộp A01, mọi thay đổi so với spec cũng ghi ở đây (rubric CO3043 bắt buộc change log có lý do).
> Mới nhất ở trên cùng.

| Ngày | Quyết định | Lý do | Người quyết |
| --- | --- | --- | --- |
| 2026-10-31 | Mục tiêu: **full điểm cả đồ án**, A01 100/100 và A02 100/100 (mở rộng mục tiêu chỉ cho A01 ngày 2026-10-27) | Nhóm nhắm mức Excellent ở mọi tiêu chí CO3043 | Hwng |
| 2026-10-31 | **Yêu cầu AI:** game phải tích hợp AI (quy định của giảng viên cho cả CO3043 và CO3045), và có bot là đủ. Bot (AI-01, AI-02, AI-03) là phạm vi AI hiện tại; AI Coach (AI-04) và bot học máy (AI-05) là **hướng phát triển**, chưa làm bây giờ | Trên văn bản đề chỉ nhắc AI ở hướng 3, nhưng giảng viên yêu cầu với game; bot đã có trong code, còn AI Coach cần LLM, endpoint backend và phí API | Hwng (yêu cầu của giảng viên) |
| 2026-10-31 | Astro Clash **không** phải đồ án CO3045 của nhóm; chỉ dùng cho CO3043. Rubric CO3045 và template GDD chỉ là tài liệu tham khảo | Hwng xác nhận lại sau khi đọc rubric CO3045 | Hwng |
| 2026-10-27 | Có **backend riêng** (đề xuất Supabase, chưa chốt nhà cung cấp) | Lưu hồ sơ, lịch sử trận, bảng xếp hạng; giữ API key của LLM cho AI Coach; rubric 1.5 cần ERD + API, 2.4 cần backend thật, 2.6 cấm lộ key | Nhóm (Hwng) |
| 2026-10-27 | **3 cách kết nối:** Offline vs Bot, LAN, Online qua Unity Lobby + Relay; host được thêm bot vào phòng LAN/Online | Offline đáp ứng NFR chơi không mạng; LAN đã có trên `feature/ios-port`; Relay cho chơi qua Internet bằng mã phòng | Nhóm (Hwng) |
| 2026-10-27 | **2 bộ luật:** Quick Match (luật `feature/ios-port`) và Classic (luật GDD trên `dev`). Tên mode là đề xuất | Giữ cả bản đã chạy được trên mobile và thiết kế sâu của GDD | Nhóm (Hwng) |
| 2026-10-27 | Đồ họa **pixel art, phong cách indie** | Bản sắc hình ảnh của nhóm | Nhóm (Hwng) |
| 2026-10-27 | Mục tiêu giai đoạn này: **A01 đạt 100/100**, hạn khoảng 2026-11-10 | Dự án mới bắt đầu | Hwng |
| 2026-10-27 | Game 2D (giảng viên cho phép 2D hoặc 3D) | Code hiện có là 2D | Giảng viên |
| 2026-10-27 | Astro Clash **chỉ nộp môn CO3043 Mobile App**; kiến thức môn Game chỉ dùng để gây ấn tượng | Xác nhận của Hwng | Hwng |
| Trước 2026-10 | Mô hình mạng host-authoritative với Netcode for GameObjects | Thiết kế ban đầu trong GDD 1.0 | Nhóm |

## Đề xuất chờ chốt

| Đề xuất | Trạng thái |
| --- | --- |
| Quick Match là Must, Classic là Should (vì mọi Must bị nghiệm thu ở A02) | Chờ nhóm duyệt |
| Bot AI (AI-01, AI-02) là Must | Chờ nhóm duyệt (AI-04 và AI-05 đã chốt là hướng phát triển ngày 2026-10-31) |
| AI-03 (bot trong phòng online) để Must hay Should | Chờ ước lượng độ khó |
| Nhà cung cấp backend (nhà cung cấp LLM chỉ khi sau này làm AI Coach) | Chưa chốt |
| Tên chính thức của hai mode | Chưa chốt |
| Thời điểm merge `feature/ios-port` vào `dev` | Chưa chốt |
