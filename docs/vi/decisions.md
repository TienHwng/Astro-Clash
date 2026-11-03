# Nhật ký quyết định

> Mọi quyết định quan trọng ghi ở đây kèm ngày, lý do và người quyết. Sau khi nộp A01, mọi thay đổi so với spec cũng ghi ở đây (rubric CO3043 bắt buộc change log có lý do).
> Mới nhất ở trên cùng.

| Ngày | Quyết định | Lý do | Người quyết |
| --- | --- | --- | --- |
| 2026-11-03 | **Bỏ loading scene (O-13):** `LoadingScene` và `LoadingSceneControl` bị gỡ khỏi build và khỏi project; màn hình khởi chạy của `LobbyScreen` (lớp phủ có mẹo chơi, SCR-09) là màn duy nhất hiện khi trận đang tải, và FR-11 dẫn tới nó | Không đường vào trận nào dùng scene này từ merge `9f4a3c1` (2026-01-23); nếu nối lại, nó sẽ tải `GameScene` (đang tắt trong build), bỏ qua map đã chọn và thêm 3,5 s chờ giả; lớp phủ đã hiện mẹo trên host, client LAN, Practice và client online | Hwng |
| 2026-11-02 | **Thư mục tài liệu là `docs/` (chữ thường),** không còn là `Docs/`; mọi đường dẫn trong tài liệu, skill và hook đã đổi theo. Hook worklog vẫn đọc `Docs/worklog/` trên các nhánh tạo trước thay đổi này | Nhóm muốn vậy; Unity chỉ cố định tên `Assets`, `Packages` và `ProjectSettings`, nên thư mục tài liệu có thể theo kiểu `docs/` chữ thường phổ biến | Hwng |
| 2026-11-02 | **Quy tắc đặt tên A01:** chương `chN-<chủ-đề>.md` (file `chapters/chN-<chủ-đề>.tex` cùng tên), dàn ý `outline.md`, phụ lục `app-<chữ>-<chủ-đề>.tex`, hình `fig-<N>-<n>-<mô-tả>` (mô tả lấy từ chú thích), ảnh chỉ dùng cho slide `slide-<mô-tả>`, việc của nhóm `COL-/DRW-/WRT-/REP-nn`. Bảng đầy đủ: mục "Naming" trong `docs/report/a01/README.md` | Mã cũ A1–D6 dễ nhầm với Phụ lục A–D và A01/A02; tên hình chỉ có số không cho biết hình gì; mỗi loại file một quy tắc để tham chiếu không bị gãy | Hwng |
| 2026-11-02 | **Đạn nảy tường là Should (O-10, FR-31):** trong code đạn biến mất ở lần va chạm đầu tiên; đạn nảy một lần (`r = d − 2(d·n)n`) và việc bot Hard bắn nảy tường thành Should. Tiêu chí nghiệm thu của Must giữ đúng hành vi hiện tại | Mọi Must phải đạt ở A02; đạn nảy đổi cảm giác chơi và cần playtest, nên chỉ làm nếu còn thời gian | Hwng |
| 2026-11-02 | **Độ khó riêng từng bot là Should (O-11, FR-32):** FR-22 (Must) là một mức chung cho mọi bot trong trận, như code (`Bots.Level`); chọn mức cho từng bot là Should | Một mức chung đã chạy; mức riêng cần đổi dữ liệu phòng và UI, làm sau | Hwng |
| 2026-11-02 | **Đã merge `feature/ios-port` vào `dev`** qua PR #1 (merge commit `f3f280d`); `dev` giờ là bản mobile, `feature/ios-port` và `feature/android-core` không nhận việc mới | Mọi nhánh mới bắt đầu từ bản chạy được trên điện thoại; A01 mô tả `dev` | Hwng |
| 2026-11-02 | **Cấu trúc docs:** tài liệu tiếng Anh chuyển vào `docs/en/` (bản tiếng Việt vẫn ở `docs/vi/`); `docs/worklog/` và các file gốc `game-design.md`, `README_Install_And_Play.md`, `maps/` tạm để ở `docs/` | Mỗi ngôn ngữ một thư mục; worklog không theo ngôn ngữ và đường dẫn của nó được hook SessionStart dùng | Hwng |
| 2026-11-02 | **Tên trong code khớp tài liệu:** `MatchMode.Deathmatch` / `Rounds` đổi thành `MatchMode.QuickMatch` / `Classic` (giữ giá trị 0 và 1, nên tin nhắn mạng, dữ liệu lobby và cài đặt đã lưu vẫn chạy); các tên liên quan như `QuickMatchSeconds`, `ClassicHull`; key lưu thời lượng trận giờ là `Match.QuickMatchSeconds`, key cũ `Match.DeathmatchSeconds` vẫn được đọc khi chưa có key mới | Lập trình viên đọc cùng tên với đặc tả; người chơi không mất cài đặt đã lưu | Hwng |
| 2026-11-02 | **Android tối thiểu: 8.0 (API 26)** (O-9). Đổi Player Settings từ API 25 lên 26 | Khớp NFR-08 đã viết; máy Android 7.1 rất hiếm, và một phiên bản tối thiểu duy nhất dễ test hơn | Hwng |
| 2026-11-02 | **Định danh (O-8):** đăng nhập ẩn danh vào backend lưu player ID của Unity Authentication, nên mỗi thiết bị có một hồ sơ; liên kết email là Could | Lobby/Relay đã dùng player ID của Unity; không cần màn đăng nhập mới chơi được | Hwng |
| 2026-11-02 | **Phạm vi Classic (O-7):** Classic là đúng những gì code đang làm (1 hull, pilot, hồi 4 s, tính điểm, sudden death, đổi map mỗi round, đếm ngược 3 s, bảo vệ 0,5 s khi hồi sinh). Phần chọn tàu/nâng cấp, Armor, xem trận, tinh vân, thiên thạch và bộ map do host chọn trong GDD là Could hoặc Won't | Mọi Must phải qua A02; các phần GDD này chưa làm | Hwng |
| 2026-11-02 | **Số cân bằng (O-6):** số của bot, luật trận, dash và aim assist chuyển vào ScriptableObject (`BotProfileSO`, `MatchRulesSO`, `DashStatsSO`) trước A02; tham số bot theo `ai-features.md` cộng thêm `leadFactor` | Quy tắc `AGENTS.md`; chỉnh không cần sửa code; rubric 2.2 | Hwng |
| 2026-11-02 | **Offline vs Bot (O-5):** Practice dùng lại bảng Match Settings (số bot, độ khó, mode), và Unity Services chỉ khởi động khi mở lobby online | NFR-05 yêu cầu chơi trọn trận ở chế độ máy bay | Hwng |
| 2026-11-02 | **Nhà cung cấp backend (O-4): Supabase** (Postgres, Auth, REST tự sinh, Row Level Security) | Có gói miễn phí, không phải tự dựng server, có sẵn đăng nhập ẩn danh | Hwng |
| 2026-11-02 | **Số người mỗi trận (O-3):** tối đa 8 tàu (người + bot), như trong code (`LobbyManager.MAX_PLAYERS = 8`); NFR-01 đo với 8 tàu | Đã chạy được; không cần sửa code | Hwng |
| 2026-11-02 | **Power-up (O-2):** 7 power-up trong code (Missile, Repair, Shield, Laser, Shockwave, Spread Shot, Black Hole) là Must; Mine và Clone là Won't (thay đổi thiết kế của commit `097be2a`) | Đã làm trong commit `097be2a`; spec theo những gì đã làm | Hwng |
| 2026-11-02 | **Dash (O-1):** dash thẳng 6 đơn vị với 3 lượt năng lượng thay cho bay vòng ArcDash (thay đổi thiết kế của commit `097be2a`; giữ tên class và RPC `ArcDash`) | Khoi Pham làm trong commit `097be2a`; spec theo những gì đã làm. `TODO(team)`: Khoi bổ sung lý do thiết kế gốc | Hwng |
| 2026-11-02 | **Bot AI: code theo spec.** Bot thành FSM rõ ràng với sáu state của `ai-features.md` (Roam, Chase, Attack, Evade, Collect, Reload); AI-01 và AI-02, gồm cả Evade, là **Must**. `BotBrain.Think()` (danh sách ưu tiên, không có Evade) phải viết lại trước A02 | FSM là phần AI giảng viên chấm và nhóm giải thích khi vấn đáp; danh sách ưu tiên không biết né đạn là game AI yếu hơn | Hwng |
| 2026-11-02 | **MoSCoW:** Quick Match, Classic và AI-03 (bot trong phòng LAN/Online) đều là **Must** | Cả ba đã chạy trên `feature/ios-port`, nên qua được nghiệm thu A02 | Hwng |
| 2026-11-02 | **Tên chính thức của hai mode: Quick Match và Classic** (trong code: `MatchMode.Deathmatch`, `MatchMode.Rounds`). Đổi nhãn UI `DEATHMATCH` / `ROUNDS`, và nút `QUICK MATCH` trong lobby (vào nhanh phòng bất kỳ) đổi sang tên khác (gợi ý `QUICK JOIN`) | Giữ tên đã dùng trong mọi tài liệu | Hwng |
| 2026-11-02 | **A01 viết bằng tiếng Anh** | Khớp tài liệu cho agent và thuật ngữ rubric; form khảo sát cho người trả lời vẫn bằng tiếng Việt | Hwng |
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
| Hiện không có đề xuất nào | — |
