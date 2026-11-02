# Nhật ký sử dụng công cụ AI

> Rubric CO3043 cho phép dùng công cụ AI nhưng **bắt buộc khai báo**. Không khai báo hoặc không giải thích được code sẽ bị trừ ở tiêu chí 2.8 và hệ số cá nhân.
> Mỗi lần dùng AI cho phần đáng kể (code, tài liệu, sơ đồ, asset), thêm một dòng. Mới nhất ở trên cùng.
> Commit và PR không ghi tên AI (`.claude/settings.json` đã tắt), nên file này là nơi duy nhất ghi lại việc dùng AI. Phải giữ nó đầy đủ.
> Agent: khi bạn tạo ra phần đáng kể, tự thêm dòng và để cột "Người đã kiểm tra và hiểu" là `pending`. Thành viên chỉ thay `pending` bằng tên mình sau khi đã xem lại và hiểu phần việc.

| Ngày | Thành viên | Công cụ | Dùng cho việc gì | File / phần bị ảnh hưởng | Người đã kiểm tra và hiểu |
| --- | --- | --- | --- | --- | --- |
| 2026-10-31 | Hwng | Claude (Claude Code) | Skill `/a01-chapter`: hướng dẫn từng bước cho agent viết mỗi chương A01 đạt mức Excellent | `.claude/skills/a01-chapter/SKILL.md`, `Docs/a01-plan.md`, `Docs/vi/a01-plan.md` | pending |
| 2026-10-31 | Hwng | Claude (Claude Code) | Ghi mục tiêu full điểm cho A01 và A02 vào tài liệu cho agent và dự án | `AGENTS.md`, `Docs/PROJECT_BRIEF.md`, `Docs/decisions.md`, `Docs/a01-plan.md`, `Docs/vi/` | pending |
| 2026-10-31 | Hwng | Claude (Claude Code) | Đặt CO3043 làm khung duy nhất cho tài liệu và báo cáo, và gắn kiến thức CO3045 vào từng tiêu chí CO3043 (A01 và A02) | `AGENTS.md`, `Docs/PROJECT_BRIEF.md`, `Docs/README.md`, `Docs/a01-plan.md`, `Docs/course/CO3045-game-knowledge.md`, `Docs/vi/` | pending |
| 2026-10-31 | Hwng | Claude (Claude Code) | Sửa lại yêu cầu AI (game phải tích hợp AI; có bot là đủ) và chuyển AI Coach, bot học máy sang hướng phát triển trong các tài liệu | `Docs/course/CO3043-rubric.md`, `Docs/PROJECT_BRIEF.md`, `Docs/ai-features.md`, `Docs/decisions.md`, `Docs/current-state.md`, `Docs/a01-plan.md`, `Docs/vi/` | pending |
| 2026-10-31 | Hwng | Claude (Claude Code) | Ghi lại đề bài CO3043 (ba hướng; chỉ hướng 3 bắt buộc AI), sửa câu "đề bắt buộc AI", ghi quyết định chỉ dùng cho CO3043 | `Docs/course/CO3043-rubric.md`, `Docs/PROJECT_BRIEF.md`, `Docs/ai-features.md`, `Docs/decisions.md`, `Docs/course/CO3045-game-knowledge.md`, `Docs/vi/` | pending |
| 2026-10-31 | Hwng | Claude (Claude Code) | Tóm tắt rubric CO3045, template GDD và slide Chapter 1/1* vào ghi chú kiến thức game | `Docs/course/CO3045-game-knowledge.md`, `Docs/vi/course/CO3045-game-knowledge.md` | pending |
| 2026-10-30 | Hwng | Claude (Claude Code) | Đối chiếu các file kiến thức môn học với rubric CO3043 chính thức và slide chương 1–2; bổ sung đủ các mức chấm, các ý bài giảng còn sót và mục "Cần xác minh" | `Docs/course/`, `Docs/vi/course/` | pending |
| 2026-10-29 | Hwng | Claude (Claude Code) | Sửa các file `Docs/` bị sai tên, viết lại mục lục và `current-state.md`, chuyển chỉ dẫn agent sang `AGENTS.md`, worklog của nhóm cùng hook SessionStart và lệnh `/handoff`, tắt ghi tên AI trong commit/PR | `AGENTS.md`, `CLAUDE.md`, `.claude/`, `Docs/README.md`, `Docs/current-state.md`, `Docs/worklog/`, `Docs/vi/` | pending |
| 2026-10-29 | Khoi Pham | Claude Opus 5.5 (commit `097be2a`) | Dash thẳng với thanh năng lượng 3 lần dash, item mới Shockwave/Spread Shot/Black Hole, mìn to hơn, laser dài hơn | `Scripts/PowerUps`, `Scripts/Ships`, `Scripts/UI` | pending |
| 2026-10-29 | Khoi Pham | Claude Opus 5.5 (commit `25c2443`) | Điều khiển mobile (joystick DASH, ngắm POWER, hỗ trợ ngắm), thanh năng lượng dash, hiệu ứng trúng đạn/nổ, cài đặt và chỉnh UI | `Scripts/UI`, `Scripts/Ships`, `Scripts/Core`, `Scripts/Projectiles`, `Scripts/Effects` | pending |
| 2026-10-29 | Khoi Pham | Claude Opus 5.5 (commit `ca2b635`) | Mở đầu từ lobby scene, yêu cầu quyền internet trên Android | `ProjectSettings` | pending |
| 2026-10-29 | Khoi Pham | Claude Opus 5.5 (commit `f9c04bf`) | UI pixel, chế độ trận (Deathmatch/Rounds), bot AI, chỉnh cho mobile, tiếng Việt | `Scripts/UI`, `Scripts/Ships` (incl. `Bots/`), `Scripts/Core`, `Scripts/Networking`, `Scripts/Projectiles` | pending |
| 2026-10-27 | AndrewPham3101 | Claude Haiku 5.5 (commit `9895958`) | Merge `origin/feature/ios-port` vào `feature/sound-effects` | `Audio`, `Scripts/UI`, `Scripts/Ships`, `Scripts/PowerUps`, `Scripts/Core` | pending |
| 2026-10-26 | Khoi Pham | Claude Sonnet 5.5 (commit `0f28687`) | Cập nhật cài đặt do Unity sinh ra | `ProjectSettings`, URP global settings | pending |
| 2026-10-26 | Khoi Pham | Claude Sonnet 5.5 (commit `bba208e`) | Hướng dẫn power-up, sửa lỗi phím Enter bấm lại nút | `Scripts/UI`, `Scripts/PowerUps` | pending |
| 2026-10-26 | Khoi Pham | Claude Sonnet 5.5 (commit `79caf71`) | Điều khiển cảm ứng, skin tàu, item trên map | `Scripts/Ships`, `Scripts/PowerUps`, `Scripts/Core`, `Scripts/UI`, `Scripts/Data` | pending |
| 2026-10-26 | Khoi Pham | Claude Sonnet 5.5 (commit `edf25f4`) | Map Astro Station với trang trí pixel art | `Scripts/Environment`, `Scenes`, `ProjectSettings`, `Docs` | pending |
| 2026-10-26 | Khoi Pham | Claude Sonnet 5.5 (commit `72c58a4`) | Màn mất kết nối, thông báo người chơi rời trận | `Scripts/UI` | pending |
| 2026-10-23 | Khoi Pham | Claude Sonnet 5.5 (commit `07cf8ec`) | Bản nháp hướng dẫn cài đặt và chơi, kèm known issues | `Docs/README_Install_And_Play.md` | pending |
| 2026-10-23 | Khoi Pham | Claude Sonnet 5.5 (commit `e95decd`) | Đồng hồ trận 120 giây, màn kết quả, Play Again | `Scripts/UI`, `Scripts/Networking`, `Scripts/Core`, `Prefabs` | pending |
| 2026-10-23 | Khoi Pham | Claude Haiku 5.5 (commit `c868b90`) | Đặt máu tối đa của tàu là 3 | `Data` | pending |
| 2026-10-27 | Hwng | Claude | Đọc repo, tổng hợp rubric, lập kế hoạch A01, soạn bộ tài liệu `Docs/` cho agent | `CLAUDE.md`, `Docs/*.md` | Hwng |
