# Astro Clash — Project Brief (nguồn sự thật cho người và AI agent)

> **Trạng thái:** Bản nháp v0.1, 2026-10-27, chờ nhóm duyệt.
> **Vị trí đề xuất:** `docs/en/PROJECT_BRIEF.md` trong repo, được `AGENTS.md` trỏ tới (`CLAUDE.md` import `AGENTS.md`).
> **Quy tắc:** Mọi agent đọc file này TRƯỚC khi làm bất kỳ việc gì. Nếu file này mâu thuẫn với tài liệu khác, file này thắng; nếu nó mâu thuẫn với chỉ thị trực tiếp của người dùng, người dùng thắng và file này phải được cập nhật.

---

## 1. Bối cảnh đồ án

| Mục | Giá trị |
| --- | --- |
| Môn nộp | **CO3043 Mobile App Development** (HCMUT). Chỉ nộp môn này. |
| Đề bài | Hướng 2 của đề: **một game mobile**, giảng viên yêu cầu phải **tích hợp AI**; có bot là đủ (xem `docs/en/course/CO3043-rubric.md`). |
| Nhóm | 3 người. |
| Bài nộp | **A01** = tài liệu đặc tả phần mềm (50%), hạn khoảng 2026-11-10. **A02** = sản phẩm (50%), chấm theo đúng A01. |
| Mục tiêu | **Full điểm:** A01 100/100 và A02 100/100 (đồ án 10/10). Mọi tiêu chí đều nhắm mức Excellent. |
| Rubric | `docs/en/course/CO3043-rubric.md` (tóm tắt trong repo); bản gốc PDF ở project files `course/app-dev/`. |
| Môn Game (CO3045) | **Không phải tiêu chí chấm.** Tài liệu và báo cáo chỉ theo CO3043, không theo template GDD hay tiêu chí của CO3045. Kiến thức game (game AI, FSM, game loop, toán vật lý, netcode, playtest) được thêm làm chiều sâu bên trong các phần CO3043 của A01 và A02, sau khi mỗi tiêu chí CO3043 đã được đáp ứng đầy đủ. |

**Hệ quả cho agent:**
- Mọi tài liệu phải bám rubric CO3043 (use case, MoSCoW, NFR đo được, kiến trúc, sequence diagram, ERD, API contract, mockup, ma trận truy vết).
- Mọi thứ ghi là **Must** trong spec sẽ bị chấm ở A02. Không thêm Must mà nhóm không chắc làm xong.
- Mọi thay đổi so với spec sau khi nộp A01 phải ghi vào change log kèm lý do.
- Việc dùng công cụ AI phải được khai báo; mỗi thành viên phải giải thích được code của mình.

## 2. Game là gì

**Astro Clash** là game PvP bắn súng không gian 2D, góc nhìn từ trên xuống, cho 2–8 tàu mỗi trận (người chơi và bot), chạy trên Android (iOS là mục tiêu phụ).

Điểm đặc trưng: **tàu không có nút di chuyển.** Mỗi phát bắn đẩy tàu ngược hướng đạn (recoil), nên bắn, di chuyển, né và quản lý đạn là cùng một quyết định. Cách di chuyển thứ hai là **dash** (trong code là `ArcDash`): lao thẳng 6 đơn vị, có 3 lượt năng lượng tự hồi theo thời gian. Nó thay cho kiểu bay vòng quanh một điểm trước đây (chốt ngày 2026-11-02).

**Trụ cột thiết kế:**
- Mỗi phát bắn là một cam kết: tấn công, tốn đạn, đổi vị trí.
- Di chuyển bằng kỹ năng: recoil và ArcDash thay cho phím hướng.
- Đối kháng đọc được: đòn mạnh vẫn né được nếu đoán và phản xạ tốt.
- Trận ngắn, hợp chơi trên điện thoại.

**Phong cách đồ họa:** pixel art, phong cách indie (xem mục 9 và `art-direction.md`).

## 3. Chế độ chơi

Game có **2 bộ luật** và **3 cách kết nối**. Hai trục này độc lập: mọi bộ luật chơi được với mọi cách kết nối.

### 3.1 Hai bộ luật

Tên chính thức (chốt ngày 2026-11-02): **Quick Match** và **Classic**. Trong code là `MatchMode.QuickMatch` và `MatchMode.Classic`.

| | **Quick Match** (luật từ nhánh `feature/ios-port`) | **Classic** (luật GDD) |
| --- | --- | --- |
| Máu | 3 HP mỗi tàu | 1 Hull + Armor theo nâng cấp |
| Khi tàu nổ | Hồi sinh sau ~3 giây | Thành phi công nhỏ; sống đủ 4 giây thì tàu được dựng lại, bị bắn thì bị loại khỏi round |
| Tính điểm | +1 kill khi hạ đối thủ | +1 khi giết phi công; −1 khi tự sát; điểm không âm |
| Kết thúc | Hết **120 giây**; nhiều kill nhất thắng; bằng nhau là hòa | Nhiều round; round hết khi còn 1 người; ai đạt **Target Score 5** trước thắng; hòa thì sudden death |
| Độ dài | ~2 phút | Nhiều phút |
| Trạng thái code | **Đã chạy** trên `dev` | **Đã chạy** trên `dev` (pilot, nhiều round, sudden death); phần chọn nâng cấp, Armor và xem trận của GDD chưa làm (O-7) |

Luật chi tiết của Classic: `docs/game-design.md` (GDD 1.0). Luật chi tiết của Quick Match: `docs/README_Install_And_Play.md` và code `MatchManager.cs`.

### 3.2 Ba cách kết nối

| Cách | Mô tả | Cần mạng | Trạng thái code |
| --- | --- | --- | --- |
| **Offline vs Bot** | Chơi một mình với 1–5 bot AI. Không cần đăng nhập, không cần mạng. | Không | PRACTICE với 3 bot trên `dev`; chưa thử khi điện thoại tắt hẳn mạng (O-5) |
| **LAN** | Cùng Wi-Fi; host hiện IP, người khác nhập IP để vào. | Wi-Fi nội bộ | Đã có trên `dev` |
| **Online (Lobby + Relay)** | Host tạo phòng có mã; người chơi ở mạng bất kỳ nhập mã để vào, qua dịch vụ Unity Lobby + Relay. | Internet | Đã chạy trên `dev` (`LobbyManager`, `RelayManager`) |

**Bot trong phòng:** ở cả LAN và Online, host được **thêm bot vào phòng** để chơi chung với người. Bot chạy trên máy host (host-authoritative).

## 4. Tích hợp AI (bắt buộc với game; có bot là đủ)

| Mã | Tính năng | Loại AI | MoSCoW đề xuất |
| --- | --- | --- | --- |
| AI-01 | Bot đối thủ cho chế độ Offline | Game AI: máy trạng thái hữu hạn (Roam, Chase, Attack, Evade, Collect, Reload), ngắm có dự đoán, dùng recoil và ArcDash để di chuyển | Must |
| AI-02 | 3 mức độ khó (Easy, Normal, Hard) | Tham số: chu kỳ quyết định, sai số ngắm, hệ số ngắm đón, khoảng nghỉ giữa hai phát bắn, tầm giao chiến, xác suất dash (chương 2, Bảng 2.28) | Must |
| AI-03 | Thêm bot vào phòng LAN/Online | Bot chạy trên host, đồng bộ như người chơi thường | Must (chốt ngày 2026-11-02; đã chạy trong code) |
| AI-04 | AI Coach sau trận | App gửi thống kê trận lên backend; backend gọi LLM; trả về 3 lời khuyên. Không có mạng thì hiện lời khuyên dựng sẵn | Won't (bản này; hướng phát triển) |
| AI-05 | Bot học máy (ML-Agents) | Reinforcement learning | Won't (bản này) |

Bot (AI-01 tới AI-03) đáp ứng yêu cầu AI. AI sâu hơn (AI-04 AI Coach, AI-05 bot học máy) được ghi là **hướng phát triển** và chưa làm bây giờ.

Đặc tả chi tiết (FSM, tham số độ khó, API của AI Coach sau này): `ai-features.md`.

**Quy tắc bắt buộc (nếu sau này thêm LLM):** API key của LLM chỉ nằm trên backend, không bao giờ nằm trong app hay trong repo.

## 5. Backend riêng

Nhóm đã chọn **có backend riêng**. Nhà cung cấp: **Supabase** (Postgres + Auth + Edge Functions), gọi bằng REST từ Unity (chốt ngày 2026-11-02).

Backend dùng cho:
- **Tài khoản và hồ sơ:** đăng nhập (ẩn danh hoặc email), tên hiển thị, skin, cài đặt.
- **Lịch sử trận và thống kê:** số trận, kill, tỉ lệ thắng theo từng mode.
- **Bảng xếp hạng.**
- **AI Coach (hướng phát triển, chưa làm bây giờ):** endpoint nhận thống kê trận, gọi LLM, trả lời khuyên.

Relay **không** thay thế backend: Relay chỉ chuyển dữ liệu trong lúc đánh; backend lưu dữ liệu lâu dài.

**Offline-first:** trận Offline và LAN vẫn chơi được khi không có Internet. Kết quả trận được lưu cục bộ và đồng bộ lên backend khi có mạng lại.

## 6. Kiến trúc (tổng quan)

```
[App Unity trên điện thoại]
   ├── Presentation: màn hình, HUD, điều khiển cảm ứng
   ├── Domain: luật trận (Quick Match / Classic), bot AI (FSM), tính điểm
   └── Data: lưu cục bộ (PlayerPrefs, JSON), API client, kết nối mạng
        │
        ├── Netcode for GameObjects ── LAN (Unity Transport, IP trực tiếp)
        ├── Netcode for GameObjects ── Unity Lobby + Relay (Internet)
        └── HTTPS/REST ── Backend (Supabase) ── LLM (AI Coach, sau này)
```

- Mô hình mạng: **host-authoritative** (máy host chạy logic trận và bot; client gửi input).
- Engine: Unity 6000.3.26f1 (bản trên `dev` từ PR #1), URP 2D, Input System, Netcode for GameObjects 2.13.3.
- Điều khiển mobile: joystick ngắm bên trái; nút FIRE, DASH, POWER bên phải; vị trí nút chỉnh được.

## 7. Phạm vi (MoSCoW tạm thời, chờ nhóm chốt trong A01)

> Đề xuất A01 trong `docs/en/a01/outline.md` (Bảng 4.1) chi tiết hơn và thay thế danh sách này ở những chỗ khác nhau.

**Must**
- Build Android cài được (APK), màn hình ngang, chạy tốt trên nhiều kích thước màn hình.
- Điều khiển cảm ứng, recoil, dash thẳng có thanh năng lượng.
- Mode Quick Match và Classic (đều là Must, chốt ngày 2026-11-02).
- 3 cách kết nối: Offline vs Bot, LAN, Online qua Lobby + Relay.
- Bot AI với 3 mức độ khó; thêm bot vào phòng.
- Backend: đăng nhập, hồ sơ, lưu lịch sử trận.
- Xử lý mất mạng (thông báo, quay về menu, không crash).
- Ít nhất 1 map, ít nhất 1 tàu (Striker), các power-up đã có.

**Should**
- Bảng xếp hạng.
- Skin tàu.

**Could**
- Thêm map, map ngẫu nhiên giữa các round.
- Sudden death, nâng cấp trước trận.
- iOS chạy trên máy thật.

**Won't (bản này)**
- Các tàu The Twin, Spectre, Nova; Team mode; host migration; bot học máy.

## 8. Yêu cầu phi chức năng (giá trị mục tiêu, cần đo lại thực tế)

| Mã | Yêu cầu |
| --- | --- |
| NFR-01 | ≥ 30 FPS ổn định (mục tiêu 60) trên Android tầm trung 4 GB RAM |
| NFR-02 | Khởi động tới menu ≤ 5 giây |
| NFR-03 | APK ≤ 150 MB |
| NFR-04 | Chơi ổn với độ trễ mạng ≤ 150 ms; mất kết nối thì báo trong ≤ 5 giây |
| NFR-05 | Offline vs Bot chạy hoàn toàn không cần mạng |
| NFR-06 | Không có secret trong app hay repo; mọi gọi backend qua HTTPS; token lưu an toàn |
| NFR-07 | Quyền: Android chỉ INTERNET; iOS thêm Local Network, xin đúng lúc cần |
| NFR-08 | Android 8.0 (API 26) trở lên |
| NFR-09 | Nút cảm ứng ≥ 48 dp; chữ tương phản ≥ 4,5:1; màu người chơi phân biệt được với người mù màu |

## 9. Phong cách đồ họa và âm thanh

- **Pixel art, indie.** Texture Filter Mode = Point, không nén; dùng Pixel Perfect Camera; cùng Pixels Per Unit cho mọi asset.
- Palette cố định (16–32 màu), mỗi người chơi một màu riêng.
- Font pixel có license mở. SFX kiểu chiptune / 8-bit.
- Asset tải về phải ghi credit và license; asset do AI tạo phải khai báo.

## 10. Quy trình làm việc

- **Nhánh:** `dev` là nhánh làm việc chính. Mọi nhánh mới (`feat/*`, `fix/*`) tách từ `dev` và quay về `dev` qua PR. Chỉ merge `dev` vào `main` sau khi đã test xong trên `dev`.
- **Agent không** commit thẳng vào `dev` hoặc `main`, và không push khi người dùng chưa yêu cầu.
- **Commit nhỏ, đều đặn.** Rubric chấm lịch sử Git; điểm cá nhân phụ thuộc vào Git contribution.
- **Không sửa tay** file `.unity`, `.prefab`, `.asset` trừ khi được yêu cầu; hướng dẫn người dùng thao tác trong Unity Editor.
- Agent không chạy được Unity: sau mỗi thay đổi, liệt kê các bước người dùng cần test.

## 11. Bản đồ tài liệu

Mục lục đầy đủ và thứ tự đọc: [`docs/en/README.md`](README.md). Tóm tắt:

| Tài liệu | Dùng cho |
| --- | --- |
| `course/CO3043-rubric.md` | Đề bài và tiêu chí chấm |
| `current-state.md` | Hiện trạng code, phần còn thiếu |
| `decisions.md` | Quyết định đã chốt, đề xuất chờ chốt, change log |
| `ai-features.md` | Đặc tả bot AI và AI Coach |
| `game-design.md` | Luật chi tiết mode Classic (GDD 1.0) |
| `README_Install_And_Play.md` | Luật Quick Match, build, điều khiển |
| `art-direction.md` | Pixel art, UI, âm thanh |
| `a01-plan.md` | Kế hoạch viết A01 |
| `course/CO3043-lecture-notes.md` | Lý thuyết môn Mobile App |
| `course/CO3045-game-knowledge.md` | Kiến thức môn Game (chỉ tham khảo) |
| `ai-usage-log.md` | Khai báo dùng AI |

## 12. Câu hỏi còn mở

- Ngày nộp A01 chính xác.
