# Astro Clash

> Bản dịch tiếng Việt của `AGENTS.md` ở gốc repo, chỉ để người đọc. Agent làm theo bản tiếng Anh; khi sửa `AGENTS.md`, cập nhật file này trong cùng commit.

Trước khi làm bất kỳ việc gì, đọc (mục lục đầy đủ ở `Docs/en/README.md`):
1. `Docs/en/PROJECT_BRIEF.md`: nguồn sự thật về đồ án, chế độ chơi, tính năng AI, backend, phạm vi và quy trình.
2. `Docs/en/course/CO3043-rubric.md`: đề bài và tiêu chí chấm của môn. Mọi tài liệu và code phải phục vụ các tiêu chí này.
3. `Docs/en/current-state.md` và `Docs/en/decisions.md`: hiện trạng code và các quyết định đã chốt.

## Tóm tắt
- Game mobile PvP bắn súng không gian 2D, pixel art, có tích hợp AI. Đồ án môn CO3043 Mobile App Development.
- **Mục tiêu: full điểm.** A01 100/100 và A02 100/100 (đồ án 10/10). Mọi tài liệu và mọi thay đổi đều nhắm mức Excellent của từng tiêu chí CO3043, và báo ngay chỗ nào có thể bị trừ điểm.
- Unity 6000.3.26f1, URP 2D, Input System, Netcode for GameObjects (host-authoritative), Unity Lobby + Relay, backend REST riêng.
- 2 bộ luật (Quick Match, Classic) × 3 cách kết nối (Offline vs Bot, LAN, Online).

## Quy tắc
- Làm trên nhánh `feat/*` hoặc `fix/*` tách từ `dev`; PR vào `dev`. Không commit thẳng `dev` hoặc `main`. Không push khi chưa được yêu cầu.
- Không đưa API key hay secret vào code hoặc repo.
- Không sửa tay `.unity`, `.prefab`, `.asset`; không đụng `Library/`, `Temp/`, file `.meta`.
- Số liệu cân bằng để trong ScriptableObject, không hard-code.
- Prefab có NetworkObject mới phải thêm vào `MainNetworkPrefabsList`.
- Tuân theo `.editorconfig`.
- Sau mỗi thay đổi, liệt kê các bước test trong Unity Editor và trên điện thoại.
- Commit và PR không ghi tên AI (cài trong `.claude/settings.json`), nên `Docs/en/ai-usage-log.md` là nơi duy nhất khai báo việc dùng AI, và rubric bắt buộc điều này. Khi tạo ra phần đáng kể (code, tài liệu, sơ đồ, asset), tự thêm một dòng vào đó, mới nhất ở trên cùng, và vào bản trong `Docs/vi/`. Để cột "Người đã kiểm tra và hiểu" là `pending`; chỉ thành viên điền sau khi đã xem lại phần việc.
- CO3043 Mobile App là môn duy nhất được chấm. Mọi tài liệu, báo cáo và cấu trúc A01/A02 theo rubric và thuật ngữ bài giảng CO3043 (mỗi chương A01 ứng với một tiêu chí 1.1–1.7; use case, MoSCoW, NFR đo được, kiến trúc, ERD/API, mockup, truy vết). Không dùng template GDD, tiêu chí hay các chương chỉ có ở game (cốt truyện, thiết kế màn) của CO3045 làm khung.
- Kiến thức CO3045 Game Programming chỉ dùng để thêm chiều sâu bên trong các phần của CO3043, giúp game trọn vẹn hơn và gây ấn tượng với giảng viên (`Docs/en/course/CO3045-game-knowledge.md`, mục "Lồng kiến thức game vào CO3043"). Nó không bao giờ thay thế thứ mà một tiêu chí CO3043 yêu cầu.
- Giải thích code bạn viết đủ rõ để thành viên nhóm trình bày lại được khi vấn đáp.

## Tiến độ của nhóm
- Khi bắt đầu phiên, Claude Code hiện các mục mới nhất của `Docs/worklog/` trên mọi nhánh đã push (hook `.claude/hooks/session-start.sh`). Đọc chúng trước khi làm, và báo người dùng nếu việc đang làm trùng với việc của người khác. Không có hook thì tự đọc các file mới nhất trong `Docs/worklog/`.
- Sau khi xong hoặc tạm dừng một việc lớn (định nghĩa trong `Docs/worklog/README.md`), viết một mục nhật ký; trong Claude Code thì chạy `/handoff`. Không ghi việc lặt vặt.
