# Hiện trạng code (tính đến 2026-11-02)

> Ảnh chụp tình trạng repo để agent không phải đoán. Cập nhật file này khi merge nhánh lớn.
> Lần kiểm tra cuối: commit `f3f280d` trên `dev` (PR #1, đưa `feature/ios-port` tới `13f3ede` vào `dev`), cộng phần đổi tên mode trên `feat/a01-outline`.

## Nhánh

| Nhánh | Vai trò | Ghi chú |
| --- | --- | --- |
| `main` | Bản ổn định | Chỉ merge từ `dev` sau khi test |
| `dev` | Nhánh làm việc chính | Mọi nhánh mới tách từ đây. Đã chứa `feature/ios-port` từ PR #1 (merge ngày 2026-11-02) |
| `feature/ios-port` | Nhánh bản mobile trước đây | Đã merge hết vào `dev`; không làm việc mới ở đây |
| `feature/android-core` | 3 commit đầu của `feature/ios-port` | Đã vào `dev` qua ios-port; có thể xóa |
| `feature/sound-effects` | Âm thanh bắn, trúng đạn, bom | Đã merge vào `feature/ios-port` |
| Các `feature/*` khác | Tính năng cũ | Phần lớn đã merge vào `dev` |

Quy ước tên nhánh cho việc mới: `feat/<tên>`, `fix/<tên>`, `chore/<tên>` (README cũ ghi `feature/*`).

## Trên `dev` (từ khi merge `feature/ios-port` ngày 2026-11-02)

`dev` cũ (Unity 6000.3.10f1, NGO 2.9.2, chuột và bàn phím trên PC, khoảng 60 file) không còn đúng; toàn bộ nội dung dưới đây giờ đã có trên `dev`.

Khoảng 101 file C#, ~15.600 dòng trong `Assets/_Project/Scripts`.

**Nền tảng và phiên bản**
- Unity **6000.3.26f1**, Netcode **2.13.3**, Input System 1.20.0, Multiplayer Services 2.3.3. Cả nhóm phải dùng cùng phiên bản.
- Build profile Android, package `com.astroclash.mobile`, phiên bản 1.1 (code 2), icon app pixel art, màn hình ngang, quyền INTERNET. iOS có post-build script và plugin rung (`Assets/Plugins/iOS/AstroHaptics.mm`) nhưng chưa test trên iPhone thật.
- Scene trong build theo thứ tự: `LobbyScene` (mở đầu), `GameScene_Quang`, `GameScene_AstroStation`. `LoadingScene` và `LoadingSceneControl` đã bị gỡ ngày 2026-11-03 (O-13); lớp phủ khởi chạy của `LobbyScreen` lo phần tải map.

**Điều khiển và UI**
- Điều khiển cảm ứng (`UI/Mobile/MobileControls.cs`): joystick ngắm bên trái; FIRE, DASH, POWER bên phải; chỉnh vị trí nút được; xử lý safe area.
  - DASH: giữ và kéo để ngắm (mũi tên pixel hiện đường đi, đỏ khi sắp đâm trúng địch, xám khi hết năng lượng), thả ra để dash, chạm nhanh để dash thẳng về phía trước. Kéo ngược về dấu X giữa nút DASH hoặc POWER để huỷ.
  - POWER ngắm laser, tên lửa, Spread Shot và Black Hole như joystick, có đường ngắm dừng ở tường (hiện cả trên mini map).
  - Hỗ trợ ngắm (bật/tắt trong Settings, mặc định bật) kéo hướng ngắm về phía tàu trong một hình nón hẹp; chỉ đổi điểm ngắm, host vẫn quyết định trúng hay trượt. Đường ngắm chấm chấm cho thấy hướng bắn (`ShipAimGuide.cs`).
  - Hướng dẫn điều khiển trên màn hình (`ControlHintOverlay.cs`).
- UI pixel vẽ bằng code (`UI/Common/PixelUI.cs`, `PixelFont.cs`) với font VT323 giấy phép mở (`Resources/Fonts/VT323-OFL.txt`).
- Ngôn ngữ menu Anh/Việt (`UI/Common/Loc.cs`, Settings > LANGUAGE); chữ chưa có bản dịch thì giữ tiếng Anh.
- Cài đặt (`Core/GameSettings.cs`: ngôn ngữ, âm lượng tổng, hỗ trợ ngắm, cỡ nút), rung (`Core/Haptics.cs`), bảng tên người chơi.
- Cảm giác chơi (`Effects/GameEffects.cs`, `LaserFlash.cs`, `ShipFx.cs`, `ScreenFx.cs`): dấu trúng đạn, viền đỏ chỉ hướng bị bắn (`UI/Match/HitDirectionIndicator.cs`), chữ "+1" khi hạ địch, vệt đạn, sóng nổ, hiệu ứng xuất hiện, bóng mờ khi dash.

**Bộ luật** (`Core/Match/MatchRules.cs`, `MatchManager.cs`). Từ ngày 2026-11-02 code dùng đúng tên trong tài liệu (`MatchMode.QuickMatch`, `MatchMode.Classic`; thời lượng trận đã lưu chuyển sang key PlayerPrefs `Match.QuickMatchSeconds`, key cũ vẫn được đọc), UI hiện Quick Match / Classic (tiếng Việt TRẬN NHANH / CỔ ĐIỂN), và nút vào nhanh phòng bất kỳ trong lobby là QUICK JOIN:

| Tài liệu | Code (`MatchMode`) | Tình trạng |
| --- | --- | --- |
| Quick Match | `QuickMatch` | 3 HP, hồi sinh sau 3 giây, trận 120 giây, nhiều kill nhất thắng, màn kết quả, bỏ phiếu đấu lại (`RematchVotes.cs`) |
| Classic | `Classic` | 1 hull, tàu nổ thì bật ra pilot, sống 4 giây thì dựng lại tàu, chỉ giết pilot mới tính điểm, tự sát trừ 1 điểm, còn 1 pilot thì hết round, ai đạt 5 điểm trước thắng, hoà thì sudden death, mỗi round đổi map (`MapCatalog.cs`) |

Thống kê trận được thu trong `MatchStats.cs` (có thể làm đầu vào cho AI Coach, một hướng phát triển).

**Cách kết nối**

| Cách | Tình trạng |
| --- | --- |
| Offline đấu bot | Nút **LUYỆN TẬP** ở màn hình chính mở một trận riêng trên `127.0.0.1` với 3 bot (`LobbyScreen.HostPractice`). Chưa kiểm chứng khi điện thoại tắt hẳn mạng (`NetworkBootstrap` khởi tạo Unity Services lúc mở app). |
| LAN | Từ commit `60f1dfa` trên `feature/ios-port` (04/11/2026, chưa vào `dev`): HOST A ROOM mở phòng chờ LAN (`LanRoom`: tên người chơi, bot, luật, START, LEAVE), còn LAN PLAY tự liệt kê các phòng cùng Wi-Fi (`LanDiscovery`, gửi gói UDP tới cả mạng /24 qua cổng 47777, unicast nên iOS chỉ cần quyền Local Network). Vào bằng địa chỉ vẫn còn làm đường dự phòng (cổng cố định 7777, tự điền phần mạng, địa chỉ thiếu bị chặn); Tailscale vẫn dùng được qua địa chỉ. Host thêm được bot (`Bots.SavedLanCount`). |
| Online | Unity Lobby + Relay trong bản mobile (`LobbyManager`, `RelayManager`); host chọn số bot và mức bot trong lobby. |

**Bot AI** (`Ships/Bots/BotBrain.cs`, `Bots.cs`)
- Chạy trên host, điều khiển tàu qua đúng các lệnh server mà người chơi dùng, nên tuân theo recoil, đạn, ArcDash và item.
- Ra quyết định mỗi `thinkInterval` giây theo thứ tự ưu tiên: sắp đâm tường thì bắn vào tường để bật ra → thấy địch trong tầm thì ngắm đón đầu và bắn → không thì di chuyển tới item hoặc địch gần nhất bằng cách bắn ngược hướng đích. Khi là pilot thì bỏ chạy. Có dùng item và ArcDash.
- Dash: bot dash thẳng vào mục tiêu.
- 3 mức Easy / Normal / Hard (`BotProfile`: thời gian phản ứng, sai số ngắm, mức đón đầu, độ trễ bắn, tầm giao chiến, xác suất dash). Tối đa 7 bot; bot dùng id từ `Bots.BotIdBase` để tính điểm.

**Khác**
- **Dash giờ là cú lao thẳng 6 đơn vị, không còn bay vòng cung ArcDash** (`ShipArcDash`; giữ nguyên tên class và RPC để prefab và tin nhắn mạng không phải đổi). Thanh năng lượng đủ cho 3 lần dash (thanh trên HUD chia 3 phần), hồi đầy sau `arcDashCooldown`. Dash dừng lại ở tường.
- Màn mất kết nối, thông báo người chơi rời trận, `NetworkManagerGuard`.
- Map Astro Station (trang trí pixel art, `ArenaBounds.cs`), skin tàu, hướng dẫn power-up.
- Power-up trong `ItemSystem.cs`: Missile, Repair, Shield, Laser, và mới thêm Shockwave (đẩy địch ra xa, xoá đạn của chúng), Spread Shot (bắn 5 viên hình quạt, giật mạnh), Black Hole (`BlackHoleView.cs`, hút địch vào). Mine và Clone không còn xuất hiện trên map; mìn to gấp 5 và nổ theo vùng, laser bắn xuyên cả map. Tin nhắn mạng `ItemState` đã đổi, nên mọi người chơi chung trận phải dùng cùng bản build.
- Tài liệu: `docs/README_Install_And_Play.md` (bản nháp, có known issues).

## Còn thiếu so với kế hoạch

- **Backend riêng** và API client (đăng nhập, hồ sơ, lịch sử trận, bảng xếp hạng).
- **Unit test**: chưa có script test nào (mới có package Test Framework).
- **Thời gian phát hiện mất kết nối**: disconnect timeout của Unity Transport là 30 000 ms trong mọi scene, nên khi Wi-Fi mất im lặng thì bảng HOST LEFT chỉ hiện sau 30 s; FR-24 và NFR-04 yêu cầu 5 s (O-12 trong `a01/outline.md`).
- Bot lệch so với `ai-features.md`: bot dùng danh sách ưu tiên trong `Think()`, không phải FSM có trạng thái đặt tên, và không có trạng thái Evade dự đoán đạn bay tới (chỉ dash ngẫu nhiên khi địch ở gần). Phải sửa code hoặc sửa đặc tả trước khi chốt A01.
- Số cân bằng của bot (`Bots.Profile`, hằng số trong `BotBrain`), `MatchRules`, thanh năng lượng dash (`ShipArcDash`) và hỗ trợ ngắm (`ShipInputHandler`) đang ghi cứng trong code, chưa đưa vào ScriptableObject như `AGENTS.md` yêu cầu.
- Các thay đổi thiết kế của `097be2a` (dash thẳng thay cho bay vòng ArcDash; Shockwave/Spread Shot/Black Hole thay cho Mine/Clone) đã ghi vào `decisions.md` ngày 2026-11-02. `game-design.md` (GDD 1.0) vẫn mô tả kiểu bay vòng và các power-up cũ; đặc tả A01 trong `docs/en/a01/` thay thế nó ở những chỗ khác nhau.
- `AGENTS.md`, `CLAUDE.md` và bộ tài liệu `docs/` cho agent chưa được commit.

## Rủi ro kỹ thuật đã thấy

- Script quá lớn: `ItemSystem.cs` 1.457 dòng, `MobileControls.cs` 863, `LobbyManager.cs` 670, `PixelUI.cs` 634, `MatchManager.cs` 577. Rubric 2.2 chấm phân lớp và code sạch.
- Trên GitHub chưa có pull request nào; rubric 2.2 kiểm tra nhánh và PR.
- Việc dọn nhỏ: `ShipArcDash.SetDirectionServerRpc` không còn chỗ nào gọi; `ShipArcDash.HitsWall` tạo mảng mới bằng `CircleCastAll` ở mỗi bước vật lý khi đang dash.
- Tài nguyên theo người vẫn còn trong build: scene `GameScene_Quang` (có trong Build Settings) và prefab `Striker_Quang`. Cần chốt một scene chính.
- Cảnh báo Rigidbody2D không có NetworkRigidbody2D trên prefab tàu (đã ghi trong known issues; chưa kiểm tra lại).
- `README.md` chính vẫn chỉ hướng dẫn build Windows và còn ghi `GameScene_Huy` (scene này không còn): vi phạm gate "build được từ README" nếu không sửa trước A02.
