# Astro Clash — Mục lục tài liệu

> Mục lục và thứ tự đọc cho thư mục `docs/`, dành cho thành viên nhóm và AI agent.
>
> **Cấu trúc thư mục:** `docs/en/` chứa tài liệu tiếng Anh (bản agent làm theo, gồm cả mục lục gốc); `docs/vi/` chứa bản tiếng Việt cùng tên file; `docs/worklog/` là nhật ký chung của nhóm (không theo ngôn ngữ, hook SessionStart đọc thư mục này); mọi thứ nộp để chấm nằm ngoài `docs/`, trong `deliverables/` ở gốc repo (`deliverables/a01/` cho A01: `report/`, `figures/`, `mockups/`, `presentation/`). Các file gốc `game-design.md`, `README_Install_And_Play.md` và `maps/` tạm để ở `docs/`.
> `AGENTS.md` ở gốc repo (được `CLAUDE.md` import) trỏ tới đây. Nếu hai tài liệu mâu thuẫn, `PROJECT_BRIEF.md` thắng; chỉ dẫn trực tiếp của người dùng thắng cả hai, và khi đó phải cập nhật tài liệu.

## Thứ tự đọc cho agent

Đọc các file này trước khi làm bất kỳ việc gì:

1. [`PROJECT_BRIEF.md`](PROJECT_BRIEF.md): nguồn sự thật về đồ án, chế độ chơi, tính năng AI, backend, phạm vi và quy trình.
2. [`course/CO3043-rubric.md`](course/CO3043-rubric.md): đề bài và tiêu chí chấm. Mọi tài liệu và code phải phục vụ các tiêu chí này.
3. [`current-state.md`](current-state.md): code hiện làm được gì và còn thiếu gì.
4. [`decisions.md`](decisions.md): quyết định đã chốt, đề xuất chờ duyệt và change log.

Sau đó chỉ đọc những gì việc đang làm cần, theo bảng dưới.

## Tất cả tài liệu

| Tài liệu | Dùng cho | Đọc khi |
| --- | --- | --- |
| [`PROJECT_BRIEF.md`](PROJECT_BRIEF.md) | Bối cảnh đồ án, game, chế độ chơi, AI, backend, kiến trúc, MoSCoW, NFR, quy trình | Luôn luôn |
| [`course/CO3043-rubric.md`](course/CO3043-rubric.md) | Đề bài, cách tính điểm, tiêu chí A01/A02 | Luôn luôn; trước khi viết bất kỳ chương A01 nào |
| [`current-state.md`](current-state.md) | Nhánh, những gì đã làm trên `dev` và `feature/ios-port`, phần còn thiếu, rủi ro kỹ thuật | Luôn luôn; cập nhật sau mỗi lần merge lớn |
| [`decisions.md`](decisions.md) | Nhật ký quyết định và các đề xuất còn mở | Luôn luôn; thêm một dòng cho mỗi quyết định mới |
| [`a01-plan.md`](a01-plan.md) | Checklist viết A01 theo từng chương | Khi viết tài liệu đặc tả |
| [`a01/`](../en/a01/outline.md) | Bản thân tài liệu A01 (tiếng Anh): dàn ý và bảng ID gốc (`outline.md`), mỗi chương một file, công cụ khảo sát trong `a01/survey/`, dữ liệu gốc ở `a01/evidence/`, bảng chia việc `../vi/a01/task-split.md`, máy test `../vi/a01/test-devices.md` | Khi viết bất kỳ chương A01 nào (`/a01-chapter N`) |
| [`deliverables/`](../../deliverables/README.md) | Bài nộp: mỗi bài tập lớn một thư mục (`a01/`, sau này `a02/`) gồm báo cáo LaTeX và slide Beamer (`report/`, sinh từ Markdown của các chương bằng `report/tools/build.mjs`), ảnh dùng chung (`figures/`), mockup HTML và prototype (`mockups/`), bài thuyết trình HTML (`presentation/`); `site/` là trang gốc GitHub Pages | Khi build, thuyết trình hoặc nộp A01/A02 |
| [`ai-features.md`](ai-features.md) | Đặc tả bot AI (FSM, mức độ khó) và AI Coach | Khi làm bot hoặc AI Coach |
| [`game-design.md`](../game-design.md) | GDD 1.0: luật Classic chi tiết (`MatchMode.Classic` trong code; cũ hơn đặc tả A01); chưa có bản tiếng Việt, link tới bản gốc | Khi làm luật Classic, tàu, power-up |
| [`README_Install_And_Play.md`](README_Install_And_Play.md) | Luật Quick Match (`MatchMode.QuickMatch` trong code), cách build, điều khiển, known issues | Khi build, test, làm Quick Match |
| [`art-direction.md`](art-direction.md) | Pixel art, cài đặt sprite trong Unity, UI, âm thanh, bản quyền asset | Khi thêm hình ảnh, UI hoặc âm thanh |
| [`ai-usage-log.md`](ai-usage-log.md) | Khai báo dùng công cụ AI (rubric bắt buộc) | Sau khi tạo ra phần đáng kể bằng AI |
| [`worklog/`](worklog/README.md) | Nhật ký tiến độ của nhóm: mỗi việc lớn một mục, agent đọc khi bắt đầu phiên | Khi bắt đầu phiên; sau khi xong việc lớn (`/handoff`) |
| [`course/CO3043-lecture-notes.md`](course/CO3043-lecture-notes.md) | Lý thuyết môn Mobile App (chương 1–2) | Khi viết A01 theo thuật ngữ của giảng viên |
| [`course/CO3045-game-knowledge.md`](course/CO3045-game-knowledge.md) | Kiến thức môn Game Programming, **chỉ để tham khảo, không phải tiêu chí chấm** | Khi muốn thêm chiều sâu lập trình game vào A01 |
| [`../maps/generate_astro_station.py`](../maps/generate_astro_station.py) | Script sinh bố cục map Astro Station | Khi sửa map |

## Bản tiếng Việt

Thư mục `docs/vi/` là bản dịch tiếng Việt của cùng bộ tài liệu, cùng tên file (thêm `vi/AGENTS.vi.md`, bản dịch của `AGENTS.md` ở gốc repo, đặt tên như vậy để không công cụ nào tự nạp nó làm chỉ dẫn). Agent làm theo bản tiếng Anh trong `docs/en/`. Khi sửa một tài liệu tiếng Anh, cập nhật bản tiếng Việt trong cùng commit.

## Quy tắc giữ tài liệu hữu ích

- Mỗi file một chủ đề; tên file phải khớp với tiêu đề.
- Cập nhật `current-state.md` khi merge nhánh lớn, và ghi commit đã dùng để kiểm tra.
- Mọi thay đổi đặc tả sau khi nộp A01 phải có một dòng trong `decisions.md` kèm lý do.
- Mọi tài liệu và báo cáo viết theo rubric CO3043; kiến thức CO3045 chỉ thêm chiều sâu bên trong các phần CO3043.
