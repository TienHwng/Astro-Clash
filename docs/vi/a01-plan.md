# Kế hoạch viết A01 (tài liệu đặc tả, CO3043)

> Mục tiêu: 100/100 (thuộc mục tiêu full điểm cho cả A01 và A02), hạn khoảng 2026-11-10 (chưa xác nhận ngày chính xác).
> Bản cộng tác có thể tick checklist: https://claude.ai/artifact/GX2gzHyvQJ195FQunpmaV5
> Tiêu chí gốc: `course/CO3043-rubric.md`.
> Trong Claude Code, viết từng chương bằng `/a01-chapter N` (0 = dàn ý và bảng ID, 1–7 = các chương; mỗi phiên một chương). Kết quả nằm trong `docs/en/a01/`.

A01 là **một tài liệu duy nhất**. Mỗi chương khớp đúng một tiêu chí để giảng viên chấm tới đâu tìm thấy tới đó. Mọi mục có mã riêng từ đầu: FR-xx, NFR-xx, UC-xx, US-xx, SCR-xx, CMP-xx, API-xx.

## Chương 1 — Phân tích vấn đề và yêu cầu (1.1, 15 điểm)

- [ ] Problem statement cụ thể, kiểm chứng được
- [ ] Stakeholders: người chơi casual, người chơi cùng bạn bè, host phòng, nhóm phát triển, nhà cung cấp dịch vụ (Unity Gaming Services, backend)
- [ ] 2–3 persona đủ 4 phần: nhân khẩu học, mục tiêu, nỗi đau, hành vi dùng mobile
- [ ] Khảo sát thật: Google Form ≥ 30 người, 5 phỏng vấn ngắn; số liệu và trích dẫn trong tài liệu, link form ở phụ lục
- [ ] Phân tích đối thủ: Astro Party, Brawl Stars, thêm một game PvP mobile; bảng so sánh, SWOT
- [ ] USP rút ra từ winning zone

## Chương 2 — Yêu cầu chức năng (1.2, 20 điểm)

- [ ] Use case diagram (actor: Player, Host, AI Bot, Backend, Unity Relay)
- [ ] Đặc tả use case: tiền điều kiện, luồng chính, luồng thay thế, luồng lỗi, hậu điều kiện
- [ ] User story theo mẫu "As a…, I want…, so that…"
- [ ] Acceptance criteria Given/When/Then có số cụ thể
- [ ] Bảng MoSCoW đầy đủ, có cả Won't; AI-04 AI Coach và AI-05 bot học máy ghi là hướng phát triển

## Chương 3 — Yêu cầu phi chức năng (1.3, 10 điểm)

- [ ] Hiệu năng (FPS, thời gian khởi động, kích thước APK)
- [ ] Mạng (độ trễ chịu được, thời gian phát hiện mất kết nối)
- [ ] Offline (Offline vs Bot không cần mạng)
- [ ] Pin, bảo mật, quyền, phiên bản Android/iOS
- [ ] Mỗi NFR có cách đo

## Chương 4 — Kiến trúc hệ thống (1.4, 20 điểm)

- [ ] Sơ đồ tổng thể: App ↔ Unity Lobby/Relay ↔ Host; App ↔ LAN; App ↔ Backend (LLM vẽ nét đứt, là hướng phát triển)
- [ ] Kiến trúc trong app theo 3 lớp (Presentation, Domain, Data) áp vào Unity
- [ ] Sequence diagram: tạo/vào phòng qua Relay; một lượt bắn đồng bộ qua host; vòng quyết định của bot
- [ ] State diagram của bot và của trận
- [ ] Bảng lựa chọn công nghệ có phương án bị loại và lý do

## Chương 5 — Dữ liệu và API (1.5, 10 điểm)

- [ ] ERD: Player, PlayerSettings, Match, MatchParticipant, ShipSkin
- [ ] Chiến lược lưu cục bộ: PlayerPrefs (cài đặt, bố cục nút), JSON (lịch sử trận, hàng đợi đồng bộ)
- [ ] API contract: method, URL, request, response mẫu, mã lỗi 400/401/429/500/503 và cách app xử lý
- [ ] Thông điệp mạng trong game (RPC, NetworkVariable) như "API nội bộ"

## Chương 6 — UI/UX và mockup (1.6, 15 điểm)

- [ ] User flow đầy đủ từ mở app tới hết trận
- [ ] Mockup hi-fi Figma mọi màn hình, pixel art nhưng giữ nguyên tắc Material
- [ ] Mỗi màn có loading, empty, error
- [ ] Prototype Figma bấm được, link trong tài liệu
- [ ] Accessibility: tương phản, màu an toàn cho người mù màu, đổi vị trí nút cho người thuận tay trái
- [ ] Design token

## Chương 7 — Truy vết và chất lượng (1.7, 10 điểm)

- [ ] Ma trận FR → UC → SCR → CMP, không dòng trống
- [ ] Glossary, đánh số hình và bảng
- [ ] Phụ lục: khai báo dùng AI, change log, kết quả khảo sát

## Kiến thức môn Game lồng vào

Xem `course/CO3045-game-knowledge.md`, mục "Lồng kiến thức game vào CO3043". Kiến thức game đặt bên trong chương của tiêu chí mà nó hỗ trợ, sau khi tiêu chí đó đã được đáp ứng đầy đủ; không bao giờ tách thành chương riêng.

## Lịch 2 tuần

> Đã thay ngày 2026-11-03: nhóm chia A01 theo loại việc (Huy thu thập, Khôi vẽ, Hưng viết, phần báo cáo cả nhóm làm chung); việc theo ngày nằm trong `a01/task-split.md`. Bảng dưới là kế hoạch ban đầu, giữ lại để đối chiếu.

| Ngày | TV1 (yêu cầu) | TV2 (kiến trúc, dữ liệu) | TV3 (UI/UX) |
| --- | --- | --- | --- |
| 28/10 – 29/10 | Viết và phát Google Form | Sơ đồ tổng thể, bảng lựa chọn công nghệ | User flow, wireframe lo-fi |
| 30/10 – 1/11 | Phỏng vấn, phân tích đối thủ, SWOT, persona | Kiến trúc trong app, state diagram | Design token, palette, mood board |
| 2/11 – 4/11 | Use case diagram, đặc tả use case, user story, MoSCoW | Sequence diagram, ERD | Mockup hi-fi |
| 5/11 – 7/11 | Acceptance criteria, NFR | API contract, lưu cục bộ | Trạng thái lỗi, prototype, accessibility |
| 8/11 – 9/11 | Ma trận truy vết (cả nhóm) | Rà chéo | Dàn trang |
| 10/11 | Chấm thử theo rubric, xuất PDF, nộp | | |

## Bẫy làm mất điểm

- Ghi quá nhiều Must (A02 2.1 đòi 100% Must đạt).
- Khảo sát giả hoặc giả định người dùng.
- NFR chung chung không có số.
- Kiến trúc chỉ có tên công nghệ, thiếu lý do và sequence diagram.
- Mockup thiếu trạng thái lỗi.
- Các chương không truy vết được sang nhau.
- Không khai báo dùng AI.
