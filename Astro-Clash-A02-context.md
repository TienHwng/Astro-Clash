# Astro Clash: bối cảnh để phát triển tiếp giai đoạn A02

> Viết ngày 2026-12-02, dựa trên nhánh `dev` (commit mới nhất `1c26bb4`, 2026-11-13) và tài liệu A01 đã nộp.
> Dùng file này làm bối cảnh cho người hoặc cho agent (Claude Code, Cursor…) trước khi code tiếp.
> Nguồn sự thật vẫn là repo: `AGENTS.md`, `docs/en/PROJECT_BRIEF.md`, `docs/en/course/CO3043-rubric.md`,
> `docs/en/current-state.md`, `docs/en/decisions.md`, và các chương A01 trong `docs/en/a01/`.

---

## 1. Tóm tắt dự án

- **Game:** Astro Clash, game bắn tàu vũ trụ 2D pixel art, PvP trên điện thoại, xoay ngang.
- **Luật cốt lõi:** không có nút di chuyển. Mỗi phát bắn đẩy tàu lùi lại (recoil), cộng thêm dash.
- **Môn học:** CO3043 Mobile App Development (HCMUT). A01 là tài liệu đặc tả (đã nộp). **A02 là cài đặt ứng dụng**, được nghiệm thu theo đúng acceptance criteria và kiến trúc đã viết trong A01. Mục tiêu nhóm: 100/100.
- **Nhóm:** Nguyễn Tiến Hưng (repo owner, GitHub `TienHwng`), Phạm Ngọc Huy, Phạm Lê Minh Khôi.
- **Stack:** Unity **6000.3.26f1**, URP 2D, Input System 1.20, Netcode for GameObjects **2.13.3** (host-authoritative), Unity Lobby + Relay (Multiplayer Services 2.3.3), backend riêng dự kiến là **Supabase**.
- **2 bộ luật × 3 cách kết nối:** Quick Match và Classic × (Offline vs Bot, LAN, Online).

---

## 2. Điểm A02 được chấm thế nào

| # | Tiêu chí | Điểm | Mức Excellent cần gì |
| --- | --- | --- | --- |
| 2.1 | Hoàn thành so với đặc tả | 25 | **100% Must** và phần lớn Should qua được acceptance criteria của A01 |
| 2.2 | Đúng kiến trúc, chất lượng code | 20 | Theo kiến trúc đã thiết kế, phân lớp rõ, quản lý state tốt; lịch sử Git đều đặn qua branch/PR |
| 2.3 | UI/UX | 15 | Giống mockup; có trạng thái loading/empty/error; chạy tốt nhiều cỡ màn hình |
| 2.4 | Dữ liệu, tích hợp, xử lý lỗi | 10 | **Backend/API thật**; xử lý mất mạng, kiểm tra input, cache/offline như đã đặc tả |
| 2.5 | Kiểm thử | 10 | Unit test cho logic chính + test case thủ công gắn với acceptance criteria, có báo cáo kết quả |
| 2.6 | Bảo mật, hiệu năng | 5 | Token/key lưu an toàn, xin quyền đúng lúc, **không có secret trong repo**; mượt |
| 2.7 | Build, tài liệu | 5 | Có bản cài được (APK); README hướng dẫn chạy rõ ràng |
| 2.8 | Demo, vấn đáp | 10 | Demo trơn tru; **mỗi thành viên giải thích được code mình viết** |

**Luật bắt buộc:**
- **Gate:** app phải build và chạy được từ repo theo README. Không build được thì A02 bị **giới hạn 40/100**.
- Mọi thay đổi thiết kế so với A01 phải ghi vào `docs/en/decisions.md` (và bản `docs/vi/`) kèm lý do. Đổi mà không ghi bị trừ ở 2.1 và 2.2.
- Điểm cá nhân = điểm nhóm × 0,8–1,2, dựa trên peer review, **số commit của từng người** và vấn đáp. Mỗi người tự commit phần của mình.
- Dùng AI phải khai báo trong `docs/en/ai-usage-log.md` và `docs/vi/ai-usage-log.md` (cột "Checked and understood by" do thành viên tự điền sau khi đọc hiểu).
- Ngày A02, demo, nội dung nộp (APK, video, báo cáo test): **chưa có thông tin chính thức**, cần hỏi giảng viên.

---

## 3. Quy tắc làm việc trong repo (từ `AGENTS.md`)

- Tạo nhánh `feat/*` hoặc `fix/*` từ `dev`, mở PR vào `dev`. **Không commit thẳng vào `dev` hay `main`.** Đã từng có lần merge nhầm vào `main` phải revert, nên kiểm tra base của PR.
- Không sửa tay `.unity`, `.prefab`, `.asset`, `.meta`; không đụng `Library/`, `Temp/`.
- Số cân bằng game (balance) phải nằm trong **ScriptableObject**, không hard-code.
- Prefab mới có `NetworkObject` phải thêm vào `MainNetworkPrefabsList`.
- Theo `.editorconfig` (C# dùng tab, indent 4).
- Không đưa API key hay secret vào code hoặc repo.
- Làm xong việc lớn thì viết worklog trong `docs/worklog/` (Claude Code: lệnh `/handoff`).
- Sau mỗi thay đổi, ghi các bước test trên Unity Editor và trên điện thoại.
- Editor đang **tắt domain reload**: biến `static` phải reset bằng `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`, nếu không giá trị cũ còn lại giữa các lần Play.
- **Git LFS:** tài khoản repo đã từng hết hạn mức LFS (push PNG bị từ chối). Ảnh trong `docs/report/**` và `deliverables/**` không dùng LFS. Asset Unity (`*.png`, `*.wav`) vẫn dùng LFS: hạn chế thêm file nặng.
- **iOS:** không commit bundle ID cá nhân, `iPhoneSdkVersion` hay define iPhone trong `ProjectSettings.asset`.

---

## 4. Code hiện tại (nhánh `dev`)

Khoảng 100 file C#, ~15.600 dòng trong `Assets/_Project/Scripts`. Scene build: `LobbyScene` (bắt đầu), `GameScene_Quang`, `GameScene_AstroStation`.

| Thư mục | Nội dung chính |
| --- | --- |
| `Core/` | `GameSettings`, `PlayerProfile`, `ShipSkins` (6 skin), `MapCatalog`, `Haptics`, `MobilePerformance`; `Core/Match/`: `MatchManager`, `MatchRules`, `MatchStats`, `RematchVotes`; `Core/Combat/Health` |
| `Networking/` | `NetworkBootstrap` (khởi động Unity Services + đăng nhập ẩn danh), `Lobby/LobbyManager`, `Relay/RelayManager`, `PlayerSpawner`, `NetworkManagerGuard`, `Data/PlayerSnapshot` |
| `Ships/ShipBase/` | Tàu: di chuyển, bắn, `ShipArcDash` (dash thẳng 6 đơn vị, 3 lần/thanh), `ShipNetwork`… |
| `Ships/Bots/` | `Bots.cs` (`BotProfile`, 3 mức, tối đa 7 bot), `BotBrain.cs` (AI bot, chạy trên host) |
| `PowerUps/` | `ItemSystem` (7 power-up: Missile, Laser, Shield, Repair, Shockwave, Spread Shot, Black Hole), `ShipPowerUpInventory` |
| `UI/Lobby/` | `LobbyScreen` (màn hình lobby, hộp thoại LAN), `LanRoom` (phòng chờ LAN), `LanDiscovery` (tìm phòng qua UDP 47777), `LobbyCreateUI`, `LobbyListUI`… |
| `UI/Menu/`, `UI/Match/`, `UI/Mobile/`, `UI/Common/` | Menu, `SettingsPanel`, `MatchSettingsPanel` (Practice setup), HUD, `MobileControls`, `ControlHintOverlay`, `PixelUI` (UI vẽ bằng code), `Loc` (EN/VI), `BackButton` |

**Mô hình mạng:** host-authoritative. Máy host chạy toàn bộ trận (di chuyển, đạn, trúng, máu, điểm, power-up, bot); client chỉ gửi input (ngắm, FIRE, DASH, POWER) và vẽ lại những gì host gửi. Tin nhắn mạng nội bộ là API-20 đến API-31 trong chương 5 (`MatchState`, `KillFeed`, `ItemState`, các RPC bắn/dash, NetworkVariable, `LanHello`/`LanRoster`, UDP tìm phòng).

**Bot (để trả lời vấn đáp):** `BotBrain.Update()` chỉ chạy khi `IsServer`. Mỗi `thinkInterval` gọi `Think()`, chọn hành động theo **danh sách ưu tiên**: sắp đâm tường thì bắn vào tường; thấy địch trong tầm thì ngắm đón đầu và bắn; không thì bay tới vật phẩm hoặc địch. Bot dùng đúng RPC của người chơi nên không gian lận được. 3 mức khác nhau ở 7 thông số trong `Bots.Profile()`:

| Thông số | Easy | Normal | Hard |
| --- | --- | --- | --- |
| `thinkInterval` (phản ứng) | 0,25 s | 0,12 s | 0,07 s |
| `aimError` | ±15° | ±7° | ±3° |
| `leadFactor` (đón đầu) | 0,2 | 0,7 | 0,95 |
| `shotDelay` | 0,8–1,3 s | 0,4–0,8 s | 0,28–0,5 s |
| `engageRange` | 16 | 22 | 26 |
| `dashChance` | 8% | 25% | 40% |
| `itemDelay` | 3 s | 1,2 s | 0,6 s |

---

## 5. Trạng thái từng FR (theo chương 2 A01) và việc cần làm

| FR | Nội dung ngắn | MoSCoW | Trạng thái trong A01 |
| --- | --- | --- | --- |
| FR-01, 02 | Tên phi công, chọn skin | Must | Built |
| **FR-03** | Đăng nhập ẩn danh vào backend, đồng bộ tên/skin | Must | **Planned** |
| **FR-04** | Offline vs Bot không cần mạng | Must | **Partial**: Practice setup đã có, nhưng Unity Services vẫn khởi động lúc mở app (AC-04.4) |
| FR-05, 06 | Tạo phòng LAN, tìm và vào phòng LAN | Must | Built |
| **FR-07, 08, 09** | Tạo phòng online, danh sách phòng, vào bằng mã / QUICK JOIN | Must | A01 ghi **Built**, nhưng **thực tế chưa chạy được trên bản build của nhóm** (xem mục 6) |
| FR-10–20 | Cấu hình trận, bắn, dash, power-up, Quick Match, Classic, kết quả, chơi lại, pause | Must | Built |
| **FR-21** | Bot là FSM 6 trạng thái (Roam, Chase, Attack, Evade, Collect, Reload) | Must | **Partial**: đang là danh sách ưu tiên, chưa có Evade |
| **FR-22** | 3 mức bot, thông số nằm trong ScriptableObject | Must | **Partial**: số đang hard-code |
| FR-23 | Host thêm bot vào phòng LAN/online | Must | Built |
| **FR-24** | Phát hiện mất kết nối trong 5 s | Must | **Partial**: timeout transport đang 30 s |
| **FR-25** | Lưu kết quả trận trên máy, upload khi có mạng, không trùng | Must | **Planned** |
| **FR-26** | Xem lịch sử trận và tổng kết | Must | **Planned** |
| FR-27 | Bảng xếp hạng | Should | Planned |
| FR-28, 29 | Cài đặt, hướng dẫn | Must | Built |
| FR-30 | Liên kết email | Could | Planned |
| FR-31 | Đạn nảy tường | Should | Planned |
| FR-32 | Mỗi bot một mức | Should | Planned |
| **FR-33** | Xoá dữ liệu online | Must | **Planned** |

A01 ghi 21/29 Must đã chạy. Nếu FR-07–09 không tính là Built thì chỉ còn **18/29**. Worklog 2026-11-13 của Hưng ghi cần sửa báo cáo cho khớp (ch2 Bảng 2.20, ch7 Bảng 7.1, ch6 Bảng 6.1, ch4 CMP-20/CMP-24, `outline.md`, `current-state.md`).

**Mọi Must đều bị nghiệm thu ở A02.** Muốn 2.1 đạt Excellent phải xong toàn bộ Must ở trên.

---

## 6. Chơi online (Unity Lobby + Relay): cần làm gì

### 6.1 Code đã có
- `NetworkBootstrap`: `UnityServices.InitializeAsync()` rồi `SignInAnonymouslyAsync()`. Lỗi được bắt lại, ghi log `[Online] Unity Services unavailable: ...`, và lobby hiện trạng thái offline với nút RETRY.
- `LobbyManager`: tạo lobby (tối đa 8), danh sách lobby (refresh 5 s), heartbeat 15 s, poll 1,1 s, các key dữ liệu lobby: `PlayerName`, `Map`, `Mode`, `Time`, `Bots`, `BotLevel` (public), `StartedGame` (chỉ thành viên, chứa **mã join Relay**). Khi `StartedGame != "0"`, client gọi `RelayManager.JoinRelay(code)`.
- `RelayManager`: `CreateAllocationAsync(maxPlayers - 1)`, `GetJoinCodeAsync`, `SetRelayServerData` rồi `StartHost()`; client dùng `JoinAllocationAsync` + `SetClientRelayData` rồi `StartClient()`.
- UI: màn hình Lobby có CREATE, REFRESH, JOIN bằng lobby code, QUICK JOIN, bộ lọc ALL / QUICK MATCH / CLASSIC.

### 6.2 Vì sao chưa chạy (cần kiểm tra theo thứ tự)
Worklog 2026-11-07: "Online play still fails on the team's build: read the `[Online]` log line to find the Unity Cloud setting at fault." Chưa ai ghi lại nguyên nhân cụ thể. Việc đầu tiên:
1. Chạy bản build, xem log (Android: `adb logcat -s Unity`; Editor: Console), tìm dòng `[Online]`.
2. **Project có liên kết Unity Cloud đúng không:** `ProjectSettings.asset` có `cloudProjectId: 247a7503-...`, `organizationId: inkveil-studio`. Người build phải là thành viên của org đó trên Unity Cloud (Edit → Project Settings → Services). Nếu không, nhờ chủ org mời vào, hoặc cả nhóm thống nhất một project Unity Cloud mới (đây là thay đổi phải ghi vào `decisions.md`).
3. Trên **Unity Cloud Dashboard** của project: bật **Authentication** (Anonymous), **Lobby** và **Relay**.
4. Kiểm tra lỗi Relay/Lobby trong log: `RelayServiceException`, `LobbyServiceException` (quota, region, sai mã).
5. Test 2 máy ở **2 mạng khác nhau** (một Wi-Fi, một 4G) để chắc là đi qua Relay chứ không phải LAN.

### 6.3 Việc phải làm cho online (từ A01)
- **W-12:** Relay dùng **DTLS** (`isSecure` trên host và client, tạo server data với connection type `dtls`); không log Unity player ID ở bản release. (NFR-06)
- **W-02:** Unity Services **chỉ khởi động khi mở lobby online** (decision O-5), để Practice không gửi request mạng nào (AC-04.4, NFR-05). Hiện `NetworkBootstrap` chạy ngay lúc mở app.
- **W-01:** timeout ngắt kết nối của Unity Transport 30 s → **5 s** (FR-24, NFR-04).
- **W-20:** trạng thái offline trong lobby sau 10 s không có Internet, có RETRY (đã có một phần từ PR #6, cần đối chiếu AC).
- **W-22:** phòng chỉ có host thì gợi ý chia sẻ mã hoặc thêm bot.
- **W-14:** app vào nền (cuộc gọi đến): client quay lại trong 3 s vẫn còn trong trận; host vắng > 5 s thì mọi client được báo trong 5 s (NFR-22).
- Viết lại test thủ công AC-07.x, AC-08.x, AC-09.x, AC-24.x với 2 máy khác mạng, ghi kết quả vào báo cáo test (2.5).
- Sau khi online chạy: sửa lại các slide/báo cáo đang ghi "online: Soon / next".

---

## 7. Backend Supabase (Must: FR-03, 25, 26, 33)

Thiết kế đầy đủ ở **chương 5** (`docs/en/a01/ch5-data-and-api.md`): ERD mục 5.2, đồng bộ 5.4, REST contract 5.5, mã lỗi 5.6.

- **Bảng:** `profiles`, `ship_skins`, `matches`, `match_participants` (cộng `auth.users` của Supabase). Bật **Row Level Security**.
- **Hàm/View:** `submit_match_result` (`security definer`, insert trực tiếp bị thu hồi), `get_leaderboard`, `delete_my_account`, view `player_totals`.
- **Endpoint (ánh xạ sang Supabase):**

| ID | Endpoint logic | Supabase | FR |
| --- | --- | --- | --- |
| API-01 | `POST /auth/anonymous` | `POST /auth/v1/signup` | FR-03 |
| API-10 | `POST /auth/refresh` | `POST /auth/v1/token?grant_type=refresh_token` | FR-03 |
| API-02 / 03 | `GET` / `PUT /profiles/me` | `/rest/v1/profiles` (upsert theo `id`) | FR-01–03 |
| API-04 | `POST /matches` | `POST /rest/v1/rpc/submit_match_result` | FR-25 |
| API-05 | `GET /matches` | `GET /rest/v1/match_participants` (20/trang) | FR-26 |
| API-11 | `GET /profiles/me/totals` | `GET /rest/v1/player_totals` | FR-26 |
| API-06 | `GET /leaderboard` | `POST /rest/v1/rpc/get_leaderboard` | FR-27 (Should) |
| API-09 | `DELETE /profiles/me` | `POST /rest/v1/rpc/delete_my_account` | FR-33 |

- **Danh tính (O-8):** đăng nhập ẩn danh, lưu Unity player ID, mỗi máy một profile.
- **Match ID chung (O-15, W-08):** host tạo một UUID mỗi trận (Classic: tạo ở round 1, giữ qua các round), gửi trong `MatchState`. Mỗi máy chỉ upload kết quả của chính mình, khoá theo (match ID, player); upload lại thì `on conflict do nothing`, nên không bao giờ bị trùng.
- **Việc cần làm:**
  - **W-05:** tạo project Supabase, bảng, RLS, hàm, seed `ship_skins`.
  - **W-06:** `Backend/ApiClient` (quy ước, chính sách lỗi, refresh token, backoff). `BackendConfig` (URL + anon key) **không đưa vào repo**: dùng file bị `.gitignore` hoặc biến build, và ghi cách cấu hình trong README.
  - **W-07:** `Backend/MatchHistoryStore`: file `match-history.json` vừa là lịch sử vừa là hàng đợi upload, còn nguyên sau khi tắt app (FR-25, NFR-14).
  - **W-09:** màn hình lịch sử SCR-17 (loading, empty, error) + hàng HISTORY / LEADERBOARD ở màn hình tiêu đề.
  - **W-10:** DELETE ONLINE DATA trong Settings, có xác nhận, chỉ hiện ngoài trận (FR-33, O-14).
  - **W-11:** dòng trạng thái đồng bộ ở màn hình kết quả (đã lưu / đang upload / sẽ upload).
  - **W-16:** kiểm tra Android Auto Backup, không backup session backend.
  - Lưu token: dùng nơi an toàn (Android Keystore / iOS Keychain hoặc ít nhất mã hoá), lý do đã ghi ở chương 3 (NFR-06, tiêu chí 2.6).

---

## 8. Các việc còn lại (W-01 đến W-28 trong chương 7, Bảng 7.4)

| ID | Việc | FR/NFR | Cỡ |
| --- | --- | --- | --- |
| W-01 | Timeout transport 30 s → 5 s | FR-24, NFR-04 | Nhỏ |
| W-02 | Unity Services chỉ khởi động ở lobby online | FR-04, NFR-05 | Vừa |
| W-03 | Đưa số bot, luật trận, dash, respawn, aim assist vào `BotProfileSO`, `MatchRulesSO`, `DashStatsSO`, `ShipStatsSO` (O-6) | FR-22, NFR-20 | Vừa |
| W-04 | Viết lại `BotBrain` thành FSM 6 trạng thái có Evade (né 20/50/85% theo mức) + overlay trạng thái | FR-21, 22 | Lớn |
| W-05–W-11 | Backend, xem mục 7 | FR-03, 25, 26, 33 | Lớn |
| W-12 | Relay DTLS, bỏ log player ID | NFR-06 | Nhỏ |
| W-13 | Kiểm tra dữ liệu Unity hardware stats / diagnostics gửi đi, tắt hoặc khai báo | NFR-19 | Nhỏ |
| W-14 | App vào nền: Practice tiếp tục, LAN/online test đường quay lại | NFR-22 | Nhỏ |
| W-15 | EditMode test cho mọi AC ghi "unit test" (ví dụ AC-12.2 công thức recoil `v' = v − d̂·F/m`, F = 8) | NFR-20 | Vừa |
| W-17 | Sprite Atlas nếu máy tầm trung không đạt NFR-01 | NFR-01 | Nhỏ |
| W-18 | **README build đúng (gate A02)** | NFR-08 | Nhỏ |
| W-19 | Viền ô nhập, slider, joystick đạt tương phản 3:1 | NFR-09 | Nhỏ |
| W-20 | Trạng thái offline trong lobby sau 10 s | FR-08, NFR-13 | Nhỏ |
| W-21 | Màn hình kết quả: LEAVE bên trái, âm thanh thắng/thua | FR-18 | Nhỏ |
| W-22 | Gợi ý khi phòng chỉ có host | FR-07, 23 | Nhỏ |
| W-23 | Should: màn hình bảng xếp hạng SCR-18 | FR-27 | Vừa |
| W-24 | Should: đạn nảy tường, bot Hard bắn nảy một lần (O-10) | FR-31 | Vừa |
| W-25 | Should: mỗi bot một mức (O-11) | FR-32 | Nhỏ |
| W-26 | Nút menu ≥ 48 dp (O-16; hiện 21–37 dp) | NFR-09 | Vừa |
| W-27 | 4 sprite tàu và màu tint (O-17) | NFR-09 | Vừa (art) |
| W-28 | Tutorial giới thiệu Classic cho phiên chơi dài (giả thuyết H-1 bị bác) | FR-29 | Nhỏ |

**Gợi ý thứ tự ưu tiên** (theo điểm):
1. **W-18 README + build APK chạy được** (gate 40/100).
2. **Online chạy được** (mục 6) vì 3 Must FR-07–09 phụ thuộc vào nó.
3. **Backend** W-05 → W-06 → W-08 → W-07 → W-11 → W-09 → W-10 (4 Must + tiêu chí 2.4).
4. Các Partial: W-01, W-02, W-03, W-04.
5. **Test** W-15 + test thủ công theo AC, kèm báo cáo kết quả (2.5).
6. UI: W-19, W-21, W-22, W-26 (2.3), rồi Should W-23–W-25.

---

## 9. Kiểm thử và tài liệu cần nộp kèm

- **Unit test:** Unity Test Framework, EditMode, cho logic thuần (recoil, luật điểm Quick Match/Classic, clamp thời gian, chọn mức bot, parse dữ liệu lobby, hàng đợi upload).
- **Test thủ công:** mỗi AC trong chương 2 (132 AC, dạng Given/When/Then) có một dòng kết quả Pass/Fail, máy test (DEV-01…05 trong `docs/en/a01/test-devices.md`), ngày test.
- **Đo NFR:** FPS ≥ 55 (8 tàu, máy 4 GB), mở app < 5 s, APK ≤ 150 MB, độ trễ 150 ms vẫn chơi được, pin ≤ 8%/15 phút. Bảng baseline ở chương 3 (Bảng 3.5) vẫn trống.
- **Change log:** mọi thay đổi so với A01 → `docs/en/decisions.md` + `docs/vi/decisions.md`.
- **Báo cáo A01 cần sửa** cho khớp thực tế (FR-07–09 đang ghi Built).

---

## 10. Build và chạy

- Android: Minimum API 26, Target API 36, ARM64, package `com.astroclash.mobile`. Build Profile Android → Build. Có thể bật Development Build để xem log qua `adb logcat -s Unity`.
- iOS: có `Editor/IOSPostBuild.cs` và plugin haptics. Ký bằng Personal Team trong Xcode (Signing & Capabilities → Automatically manage signing → chọn Team); app tự ký miễn phí chỉ chạy 7 ngày. Quyền **Local Network** cần cho LAN.
- LAN test: 2 máy cùng Wi-Fi; mạng trường hoặc router có "client isolation" sẽ chặn tìm phòng (UDP 47777) và kết nối (UDP 7777). Khi đó dùng hotspot điện thoại.
- README hiện vẫn mô tả bản Windows cũ, "2–6 người", ArcDash và scene `GameScene_Huy` đã không còn. **Phải viết lại trước A02** (W-18).

---

## 11. Tài liệu tham khảo trong repo

| File | Dùng khi |
| --- | --- |
| `AGENTS.md` | Quy tắc chung cho người và agent |
| `docs/en/PROJECT_BRIEF.md` | Phạm vi, chế độ chơi, tính năng AI, backend |
| `docs/en/course/CO3043-rubric.md` | Tiêu chí chấm A01/A02 |
| `docs/en/current-state.md` | Trạng thái code (một số dòng về online đã cũ) |
| `docs/en/decisions.md` | Quyết định thiết kế O-1…O-17, change log |
| `docs/en/a01/ch2-functional-requirements.md` | FR, use case, **acceptance criteria** để nghiệm thu |
| `docs/en/a01/ch3-non-functional-requirements.md` | NFR và cách đo |
| `docs/en/a01/ch4-architecture.md` | Kiến trúc, 26 component CMP-01…26, sơ đồ tuần tự, ST-1 (FSM bot) |
| `docs/en/a01/ch5-data-and-api.md` | ERD, REST contract, tin nhắn mạng |
| `docs/en/a01/ch6-ui-ux.md` + `deliverables/a01/mockups/` | Mockup 19 màn hình, prototype |
| `docs/en/a01/ch7-traceability.md` | Ma trận truy vết, danh sách W-01…W-28 |
| `docs/worklog/` | Ai đang làm gì, tránh làm trùng |

---

## 12. Prompt gợi ý khi đưa cho agent

> Đọc `AGENTS.md`, `docs/en/course/CO3043-rubric.md` (phần A02) và file bối cảnh này. Tôi sẽ làm **[W-xx / FR-xx]**. Trước khi code, đọc acceptance criteria của FR đó trong `docs/en/a01/ch2-functional-requirements.md` và component liên quan trong `ch4-architecture.md`. Làm trên nhánh `feat/<tên>` tách từ `dev`. Không sửa tay `.unity/.prefab/.asset/.meta`; số balance để trong ScriptableObject; không đưa secret vào repo. Xong thì: liệt kê bước test trên Editor và điện thoại, thêm dòng vào `docs/en/ai-usage-log.md` và `docs/vi/ai-usage-log.md` (Checked by = pending), ghi `decisions.md` nếu đổi thiết kế, và giải thích code đủ rõ để tôi trình bày lại khi vấn đáp.
