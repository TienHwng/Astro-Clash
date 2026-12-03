# Astro Clash

Game bắn tàu vũ trụ 2D pixel art, chơi PvP trên điện thoại (xoay ngang). **Không có nút di chuyển:** mỗi phát bắn đẩy tàu lùi lại (recoil), cộng thêm dash. Đồ án môn CO3043 Phát triển ứng dụng di động, HCMUT, nhóm 12.

- **2 bộ luật:** Quick Match (3 máu, hồi sinh sau 3 s, ai hạ nhiều nhất trong 30–120 s thắng) và Classic (1 lớp giáp, tàu vỡ thì phi công bật ra và tự dựng lại tàu sau 4 s; hạ phi công mới được điểm; ai đủ 5 điểm trước thắng).
- **3 cách chơi:** đấu bot không cần mạng (PRACTICE), cùng Wi-Fi (LAN PLAY), online với bạn ở xa (Unity Lobby + Relay, vào bằng mã phòng hoặc QUICK JOIN).
- **AI:** tối đa 7 bot trên máy host, 3 mức Easy / Normal / Hard, 6 trạng thái Roam, Chase, Attack, Evade, Collect, Reload; bot né đạn theo xác suất của mức (20 / 50 / 85%).
- **Khác:** 7 power-up, 2 bản đồ, 6 skin tàu, lịch sử trận lưu trên máy (LỊCH SỬ), tiếng Anh / tiếng Việt, bố cục tay trái, chỉnh cỡ nút.

---

## 1. Yêu cầu

| Thành phần | Phiên bản |
| --- | --- |
| Unity | **6000.3.26f1** (đúng bản này, xem `ProjectSettings/ProjectVersion.txt`) |
| Module Unity | Android Build Support (OpenJDK, Android SDK & NDK); iOS Build Support nếu build iPhone |
| Netcode for GameObjects | 2.13.3 (Unity tự cài từ `Packages/manifest.json`) |
| Git + Git LFS | Ảnh và âm thanh trong `Assets/` dùng LFS: chạy `git lfs install` trước khi clone |
| Android | 8.0 trở lên (API 26), target API 36, ARM64 |
| iOS | Xcode, Apple ID (Personal Team là đủ để chạy trên máy của mình) |

## 2. Mở project

```bash
git lfs install
git clone https://github.com/TienHwng/Astro-Clash.git
```

1. Unity Hub → **Add** → chọn thư mục `Astro-Clash` → mở bằng Unity **6000.3.26f1**. Lần đầu import mất vài phút.
2. Mở scene `Assets/_Project/Scenes/LobbyScene.unity` rồi bấm **Play** để chạy thử trong Editor.
3. **Chơi online** cần project được liên kết Unity Cloud: **Edit → Project Settings → Services** phải hiện project *Astro-Clash*. Tài khoản Unity của bạn phải là thành viên của organization chứa project (nhờ chủ project mời). Không có liên kết này thì PRACTICE và LAN vẫn chơi được, chỉ phần online báo offline.

## 3. Build Android (APK)

1. **File → Build Profiles** → chọn **Android** → **Switch Platform** (nếu chưa).
2. Kiểm tra danh sách scene (bật đúng 3 scene, theo thứ tự):
   1. `Assets/_Project/Scenes/LobbyScene.unity`
   2. `Assets/_Project/Scenes/GameScene_Quang.unity`
   3. `Assets/_Project/Scenes/GameScene_AstroStation.unity`
3. Muốn xem log và trạng thái bot trên tên bot (ROAM, ATTACK, EVADE…), bật **Development Build**.
4. Bấm **Build** (ra file `.apk`) hoặc **Build And Run** (cắm điện thoại, bật USB debugging).
5. Xem log trên máy: `adb logcat -s Unity`. Các dòng quan trọng bắt đầu bằng `[Online]`, `[Relay]`, `[Lobby]`, `[Match]`, `[History]`.

## 4. Build iOS

1. **Build Profiles** → **iOS** → **Switch Platform** → **Build**, chọn một thư mục ra.
2. Mở file `Unity-iPhone.xcodeproj` bằng Xcode.
3. **Signing & Capabilities** → tick **Automatically manage signing** → chọn **Team** (Personal Team). Nếu Bundle Identifier bị trùng, đổi thành một tên riêng. **Không commit** bundle ID hay Team ID cá nhân vào `ProjectSettings.asset`.
4. Cắm iPhone, bật **Developer Mode** (Settings → Privacy & Security), bấm **Run**. Lần đầu: Settings → General → VPN & Device Management → **Trust**.
5. Cho phép **Local Network** khi app hỏi (cần cho LAN PLAY).

## 5. Cách chơi nhanh

| Muốn chơi | Làm thế nào |
| --- | --- |
| Một mình với bot | Màn hình tiêu đề → **PRACTICE** → chọn chế độ, số bot, mức bot → **START** |
| Cùng Wi-Fi | **PLAY** → **LAN PLAY** → một máy **HOST A ROOM**, máy khác thấy phòng và bấm **JOIN** |
| Online, khác mạng | **PLAY** → **CREATE** (ra mã phòng) → máy khác nhập mã + **JOIN**, hoặc **QUICK JOIN** → host bấm **START** |

- Trận online chờ đủ người trong phòng vào trận (tối đa 15 s) rồi mới đếm ngược 3 s.
- Điều khiển: joystick trái để ngắm, **FIRE** bắn (và bị đẩy lùi), **DASH** kéo để chọn hướng rồi thả, **POWER** dùng vật phẩm đang giữ.
- Mạng trường hoặc router bật "client isolation" có thể chặn LAN; khi đó dùng hotspot điện thoại.

## 6. Kiểm thử

- **Unit test:** Unity → **Window → General → Test Runner** → **EditMode** → **Run All** (`Assets/_Project/Tests/Editor/`).
- **Test thủ công:** theo acceptance criteria ở `docs/en/a01/ch2-functional-requirements.md`.

## 7. Cấu trúc thư mục

```
Assets/_Project/
├── Scripts/
│   ├── Core/          GameSettings, PlayerProfile, MatchHistory, Match/ (MatchManager, MatchRules, MatchStats)
│   ├── Networking/    NetworkBootstrap (Unity Services), Lobby/, Relay/, PlayerSpawner
│   ├── Ships/         ShipBase/ (di chuyển, bắn, dash, máu), Bots/ (BotBrain, Bots)
│   ├── PowerUps/      ItemSystem và 7 power-up
│   ├── Projectiles/   Đạn
│   └── UI/            Lobby/ (sảnh, LAN), Menu/ (tiêu đề, cài đặt, lịch sử), Match/ (HUD), Mobile/ (nút cảm ứng), Common/ (PixelUI, Loc)
├── Tests/Editor/      Unit test EditMode
├── Scenes/            LobbyScene, GameScene_Quang, GameScene_AstroStation
└── Prefabs/, Data/, Art/, Audio/
docs/                  Tài liệu (en/ là bản chính, vi/ bản tiếng Việt), worklog/
deliverables/a01/      Báo cáo A01, slide, mockup
```

## 8. Quy ước làm việc

- Làm trên nhánh `feat/<tên>` hoặc `fix/<tên>` tách từ `dev`, mở Pull Request vào `dev`. Không commit thẳng vào `dev` hay `main`.
- Không sửa tay `.unity`, `.prefab`, `.asset`, `.meta`. Không đưa API key hay mật khẩu vào repo.
- Code theo `.editorconfig` (C#: tab, indent 4).
- Thay đổi thiết kế so với A01 ghi vào `docs/en/decisions.md` và `docs/vi/decisions.md`.
- Dùng AI thì ghi vào `docs/en/ai-usage-log.md` và `docs/vi/ai-usage-log.md`.
- Hướng dẫn chi tiết cho người và agent: `AGENTS.md`.

## 9. Nhóm

| Thành viên | MSSV |
| --- | --- |
| Nguyễn Tiến Hưng | 2352441 |
| Phạm Ngọc Huy | 2352404 |
| Phạm Lê Minh Khôi | 2352622 |

Giảng viên: Phan Trần Minh Khuê, Trường Đại học Bách khoa TP.HCM.

Phần gameplay gốc (recoil, ArcDash, bản đồ `GameScene_Quang`) do Quang Tran (Inkveil Games) phát triển trước khi nhóm tiếp tục cho bản mobile.

## 10. Repository Info

> - **Private Repository – For Internal Development Use Only**
> - Unauthorized sharing, reproduction, or distribution of any code, asset, or documentation from this repository is strictly prohibited.
> - © 2025 Inkveil Games. All rights reserved.
