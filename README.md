# 🎮 Astro Clash  
*(Private Unity Project – Team Repository)*

---

## 🧩 Overview

**Astro Clash** là game PvP đấu trường không gian nhiều người chơi (Free-for-All, 2–6 người) xây dựng bằng Unity.

- Người chơi **di chuyển chủ yếu bằng lực giật** của chính viên đạn bắn ra (recoil), kết hợp **ArcDash** quay quanh vị trí chuột.
- Có tàu bất đối xứng (hiện có Striker), power-up, vật thể phá huỷ được, tinh vân che khuất tầm nhìn và bản đồ ngẫu nhiên.
- Multiplayer theo mô hình **host-authoritative listen-server**: người tạo phòng vừa chạy mô phỏng trận đấu vừa tham gia như client.

Luật chơi chi tiết (nguồn sự thật cho gameplay): [Docs/game-design.md](Docs/game-design.md).

---

## ⚙️ Tech Stack
| Thành phần | Mô tả |
|-------------|-------|
| 🎮 **Engine** | Unity 6.3 LTS (6000.3.26f1) |
| 💻 **Ngôn ngữ** | C# |
| 🌐 **Networking** | Netcode for GameObjects + Unity Relay / Lobby (Unity Gaming Services) |
| 🎨 **Rendering / Input** | Universal Render Pipeline (URP), Input System |
| 🔧 **IDE** | Visual Studio / Visual Studio Code / Rider |
| 🔄 **Version Control** | Git + Git LFS (quản lý file nặng) |

---

## 🚀 Quick Start

### 1️⃣ Clone Repository
```bash
git clone https://github.com/TienHwng/Astro-Clash.git
cd Astro-Clash
```

### 2️⃣ Mở Project trong Unity Hub
- Unity Version: **6000.3.26f1** (xem `ProjectSettings/ProjectVersion.txt`)
- Chọn **Add → Existing Project** → trỏ đến thư mục gốc (nơi có `Assets/`, `Packages/`, `ProjectSettings/`)

### 🎨 Code Style & Formatting

Để thống nhất format code cho toàn team, mọi thành viên cần tuân thủ cấu hình dựa theo file **`.editorconfig`** có sẵn trong dự án (C# dùng tab, indent size 4).

**Đối với người dùng VS Code:**

* **Cài đặt Extension:** Cài đặt extension **"EditorConfig for VS Code"** để IDE tự động nhận diện và áp dụng các quy tắc trực tiếp từ file `.editorconfig`.
* **C# Dev Kit:** Đảm bảo đã cài đặt extension **C# Dev Kit** để hỗ trợ tốt nhất cho ngôn ngữ C#.
* **Thiết lập Formatter mặc định:** Chuột phải vào code chọn **Format Document With...** -> **Configure Default Formatter...** -> chọn **C#** làm mặc định để đảm bảo IDE ưu tiên cấu hình của `.editorconfig` thay vì các trình format khác như Prettier.

### 💡 Branch Convention
| Loại nhánh | Quy tắc đặt tên | Ví dụ |
|-------------|------------------|--------|
| Tính năng mới | `feature/<tên>` | `feature/rope-physics` |
| Sửa bug | `fix/<tên>` | `fix/jump-collision` |
| Tối ưu / cấu hình | `chore/<tên>` | `chore/project-cleanup` |
| Thử nghiệm | `test/<tên>` | `test/input-refactor` |

### 🔄 Cách làm việc cơ bản
```bash
# Tạo nhánh mới
git checkout -b feature/rope-physics

# Làm việc và commit
git add .
git commit -m "Implement rope stretching mechanic"

# Đẩy lên GitHub
git push origin feature/rope-physics
```

---

## 🧩 Hướng dẫn cấu hình Git Smart Merge cho Unity

Để tránh lỗi xung đột khi merge các file **`.unity`**, **`.prefab`**, hoặc **`.meta`**,  
mỗi thành viên cần **tự thiết lập UnityYAMLMerge** trên máy của mình.

### ☕ Bước 1. Tìm đường dẫn đến UnityYAMLMerge

Trên Windows, công cụ này thường nằm trong thư mục cài đặt Unity, ví dụ:

```
C:\Program Files\Unity\Hub\Editor\<Phiên_Bản_Unity>\Editor\Data\Tools\UnityYAMLMerge.exe
```

> 🔸 Ví dụ:  
> `C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Data\Tools\UnityYAMLMerge.exe`

### ⚙️ Bước 2. Thiết lập Git

Mở thư mục .git ẩn → truy cập file config rồi thêm những dòng sau:
```bash
[merge]
tool = unityyamlmerge

[mergetool "unityyamlmerge"]
trustExitCode = false
cmd = '<Đường_Dẫn_Tới_UnityYAMLMerge.exe>' merge -p "$BASE" "$REMOTE" "$LOCAL" "$MERGED"
```

### 🧩 Bước 3. Cài đặt Plastic SCM
1. Truy cập https://www.plasticscm.com/download, và tiến hành tải Plastic SCM

2. Kiểm tra hoạt động bằng cách chạy lệnh tại thư mục chứa project, nếu không báo lỗi gì là thành công:

```bash
git mergetool
```
3. Mỗi lần merge gặp conflict có thể gọi lệnh trên để sử dụng mergetool GUI của Plastic SCM.

---

## 📁 Project Folder Structure

```bash
Assets/
├── _Project/                  # Toàn bộ nội dung của game
│   ├── Art/                   # Environment (Tilesets), Projectiles, Ships, Textures
│   ├── Audio/                 # Nhạc nền, sound effects (SFX)
│   ├── Data/                  # ScriptableObject: PowerUps, Projectiles
│   ├── Prefabs/               # Environment, PowerUps, Projectiles, Ships, UI (Common, Lobby)
│   ├── Scenes/                # GameScene, LobbyScene, LoadingScene, TestLoaderScene, ...
│   ├── Scripts/               # Camera, Core, Data, Environment, Interfaces, Networking,
│   │                          # PowerUps, Projectiles, Ships, UI, Utilities
│   └── Settings/              # Input, Network, Rendering, Scenes
│
├── MyInspectorTools/          # Attribute & drawer Inspector tuỳ chỉnh (Editor/, Runtime/)
├── Resources/
├── Settings/                  # Cấu hình URP global
└── TextMesh Pro/

Docs/                          # en/ (tài liệu tiếng Anh, bản chính), vi/ (bản tiếng Việt), worklog/, game-design.md
```

---

## 🧱 Build Instructions
- **Target platform:** Windows x64  
- **Build path:** `/Builds/Windows/` (đã được `.gitignore`)
- **Scenes trong Build Settings:** `GameScene_Quang`, `LobbyScene`, `GameScene`, `GameScene_Huy` (`Assets/_Project/Scenes/`)

**Build steps:**
1. File → Build Settings → kiểm tra danh sách scene
2. Platform: `Windows` (hoặc `WebGL` nếu thử nghiệm online)  
3. Nhấn `Build` hoặc `Build & Run`

---

## 🧑‍🤝‍🧑 Contributors

| Thành viên | Vai trò | Ghi chú |
|-------------|----------|---------|
| **Quang Tran** | 💻 Lead Developer, Game Designer | Project Owner & Core Programmer |


---

## 🔒 Repository Info
> - **Private Repository – For Internal Development Use Only**
> - Unauthorized sharing, reproduction, or distribution of any code, asset, or documentation from this repository is strictly prohibited.
> - © 2025 Inkveil Games. All rights reserved.
> - Maintained by Quang Tran (Lead Developer, Inkveil Games)
