# Chia việc A01: cần vẽ gì, cần làm gì

> **Ghi chú đánh số (2026-11-10):** báo cáo đã được rút từ 205 xuống 107 trang để tập trung vào các tiêu chí A01 của CO3043. Số mục, bảng và hình trong file này là số của bản dài (commit `4ea1f41`), nơi vẫn đọc được các phần đã cắt; số hiện hành nằm trong các chương.

> Lập ngày 2026-11-02, sau khi đã viết xong chương 0 và 2; sửa lại cùng ngày sau khi đối chiếu từng việc với rubric CO3043 và các chuẩn bên ngoài; chia lại theo loại việc ngày 2026-11-03. Hạn nộp A01: **thứ Sáu 2026-11-13**.
> Nhóm có **3 thành viên**, chia theo loại việc (chốt ngày 2026-11-03, thay cho vai trò TV1/TV2/TV3 trong `a01-plan.md`): **Huy** thu thập và hỏi (COL), **Khôi** vẽ (DRW), **Hưng** viết (WRT). Phần REP (build báo cáo, usability test, đọc soát, slide, nộp bài) là việc chung của cả nhóm, sẽ chia sau.
> Mã việc: **COL** thu thập và hỏi, **DRW** vẽ, **WRT** viết, **REP** báo cáo, slide và nộp bài (ví dụ DRW-06). Tên file theo mục "Naming" trong `deliverables/a01/report/README.md`.
> "Agent" là một session Claude Code chạy `/a01-chapter N`; Hưng duyệt mọi bản nháp với code. Khi vấn đáp, mỗi người vẫn phải trình bày được phần mình làm: Huy phần bằng chứng (khảo sát, phỏng vấn, số đo), Khôi các hình, mockup và prototype, Hưng lập luận trong các chương. Vì vậy ai đưa dữ liệu hay hình cho chương nào thì cũng đọc lại chương đó.

**Bảng 1 — Ai làm gì** (MSSV của Khôi `TODO(team)`)

| Thành viên | MSSV | Loại việc | Mã việc | Phục vụ chương |
| --- | --- | --- | --- | --- |
| Phạm Ngọc Huy | 2352404 | Thu thập và hỏi (Hưng phụ gói 01): thầy, khảo sát, phỏng vấn, đối thủ, đo trên máy | COL-01–COL-11 | 1, 2, 3 |
| Phạm Lê Minh Khôi | 2352xxx `TODO(team)` | Vẽ: biểu đồ, persona, sơ đồ, mockup và prototype Figma | DRW-01–DRW-25 | 1, 2, 4, 5, 6 |
| Nguyễn Tiến Hưng | 2352441 | Viết: chạy agent cho từng chương, đối chiếu với code, sửa | WRT-01–WRT-07 | 1–7 |
| Cả nhóm | | Build báo cáo, usability test, đọc soát, slide, nộp bài (chia sau) | REP-01–REP-07 | 6.11, toàn bộ |

## Gói việc

Nhóm làm theo gói, không theo từng mã lẻ. Chỉ việc cần thời gian vẽ, nghiên cứu hoặc kiểm chứng mới đứng thành gói riêng; các việc vài phút của mỗi người (một tùy chọn trong Unity Editor, logo, danh sách tên) gom chung vào một gói "làm một lần". Bảng theo dõi trạng thái chung dùng số gói này; các bảng mã việc bên dưới giữ làm chi tiết.

| Gói | Người làm | Hạn | Việc | Mã việc |
| --- | --- | --- | --- | --- |
| 01 | Huy | 03/11 | Việc nhanh, làm một buổi: hỏi thầy, Target API 36, danh sách máy test, thông tin nhóm | COL-01, COL-10, COL-06, COL-07 |
| 02 | Huy | 06/11 | Khảo sát và phỏng vấn (Phụ lục E, F) | COL-02, COL-03 |
| 03 | Huy | 06/11 | Đối thủ và số liệu thị trường | COL-04, COL-05 |
| 04 | Huy | 05/11 | Rà tiêu chí nghiệm thu chương 2 với từng người đã viết code; gửi danh sách số sai cho Hưng | COL-08 |
| 05 | Huy | 06/11 | Số đo và bảng Data safety cho chương 3 | COL-09, COL-11 |
| 06 | Khôi | 04/11 | Việc nhanh, làm một buổi: chụp màn hình bản build, xuất Hình 2.1–2.2, logo | DRW-24, DRW-06, DRW-07, DRW-22 |
| 07 | Khôi | 05/11 | Nền UI: wireframe lo-fi, user flow, design system | DRW-17, DRW-16, DRW-18 |
| 08 | Khôi | 07/11 | Hình chương 1: biểu đồ khảo sát, persona, ảnh màn hình đối thủ, SWOT, USP, hai hình Mermaid | DRW-01–DRW-05, DRW-25 |
| 09 | Khôi | 07/11 | Sơ đồ chương 4, 5, 6: đối chiếu Mermaid của agent với code, xuất ảnh | DRW-08–DRW-15 |
| 10 | Khôi | 08/11 | Mockup hi-fi, prototype, kiểm tra accessibility | DRW-19, DRW-20, DRW-21 |
| 11 | Hưng | 05/11 | Chốt chương 2 (danh sách của gói 04, INVEST) | WRT-07 |
| 12 | Hưng | 07/11 | Chương 3, 4, 5 (viết nháp chương 4 và 5 trước để Khôi có mã sơ đồ) | WRT-01, WRT-02, WRT-03 |
| 13 | Hưng | 06/11 | Chương 6, đặc tả màn hình | WRT-04 |
| 14 | Hưng | 08/11 | Chương 1 | WRT-05 |
| 15 | Hưng | 09/11 | Chương 7 và chấm thử | WRT-06 |
| 16 | Cả nhóm, chia sau | 09/11 | Usability test prototype | REP-02 |
| 17 | Cả nhóm, chia sau | 10/11 | Build báo cáo, tài liệu tham khảo, đọc chéo, điền tên nhật ký AI, nộp bài | REP-01, REP-04, REP-07, REP-03, REP-06 |
| 18 | Cả nhóm, chia sau | 10/11 | Slide và tập thuyết trình (chỉ khi có thuyết trình) | REP-05, DRW-23 |

## Đường găng

Agent viết được chương 2–5 từ code ngay hôm nay. **Chương 1 (15 điểm) phải chờ dữ liệu khảo sát và phỏng vấn, chương 6 (15 điểm) phải chờ mockup Figma.** Đây là hai chỗ duy nhất có thể mất tới 30 điểm, nên các việc COL-02–COL-04, DRW-17–DRW-20 và DRW-24 phải bắt đầu hôm nay.

Với tiêu chí 1.1, thầy phải thấy chính bằng chứng chứ không chỉ bộ câu hỏi: kết quả khảo sát và ghi chú phỏng vấn được đưa vào Phụ lục E và F (COL-02, COL-03). Thiếu hai phụ lục này thì chương 1 trông như tự giả định, rubric chỉ chấm mức Satisfactory.

## Commit (hệ số cá nhân)

Điểm cá nhân = điểm nhóm × 0.8–1.2, một phần dựa trên đóng góp Git. Mỗi người tự commit phần việc của mình trên nhánh `feat/*` riêng rồi mở PR vào `dev`: hình đã xuất, ảnh mockup, kết quả khảo sát, ghi chú phỏng vấn, và các chỗ sửa sau khi duyệt chương của mình. Không ai commit hộ file của người khác.

## COL: Thu thập và hỏi (bắt đầu hôm nay)

| ID | Việc | Kết quả | Cho | Người làm | Hạn |
| --- | --- | --- | --- | --- | --- |
| COL-01 | Hỏi thầy: định dạng file, giới hạn số trang, hạn nộp, có thuyết trình không, bao nhiêu phút, ngày nào, có bắt buộc template không. Xin luôn slide các chương sau (mẫu use case, kiến trúc, API, bảo mật), vì hiện mới tóm tắt được chương 1–2 | Ghi vào mục "Gaps to Verify" của `course/CO3043-rubric.md`; tóm tắt slide vào `course/CO3043-lecture-notes.md` | Cả A01 | Huy | 03/11 |
| COL-02 | **Xong 2026-11-10: 35 phản hồi.** Gửi Google Form, thu **≥ 30** phản hồi, xuất CSV | `a01/survey/results.md`: thời gian thu và số người n, mỗi câu một bảng (số lượng và %), câu trả lời mở gom theo chủ đề; thành Phụ lục E | 1.1 | Huy | 05/11 |
| COL-03 | Phỏng vấn 5 người kèm playtest theo kịch bản | `a01/survey/interview-notes.md`: mỗi người một mục P1–P5 (không ghi tên thật) gồm hồ sơ, đồng ý tham gia, câu trả lời, trích dẫn, kết quả và thời gian từng việc playtest; thành Phụ lục F | 1.1 (và mục 6.11) | Huy | 06/11 |
| COL-04 | **Xong phần nghiên cứu tài liệu; còn phiên chơi, kiểm tra lại Google Play và đếm đánh giá.** Chơi Astro Party, Mini Militia, Brawl Stars và bản build Astro Clash hiện tại, mỗi game 30 phút trên cùng một máy Android, bắt đầu từ lúc mới cài; chụp menu đầu tiên, màn hình phòng và HUD. Điền Bảng 1.23 của chương 1 (dung lượng, thời gian và số lần chạm từ biểu tượng tới trận đầu tiên, có bắt đăng nhập không, quảng cáo, chơi cùng phòng không cần Internet, đấu bot ở chế độ máy bay). Kiểm tra lại mọi ô † của Bảng 1.20 trên Google Play; đếm chủ đề trong 30 đánh giá 1–3 sao mới nhất trên Google Play của mỗi đối thủ (Bảng 1.22); ghi ngày truy cập các mục cửa hàng trong `deliverables/a01/report/bib/references.bib` | `figures/competitors/`; Bảng 1.20, 1.22, 1.23 | 1.1 | Huy | 06/11 |
| COL-05 | **Xong 2026-11-11 (Hưng, có AI hỗ trợ):** cả 5 số đã đối chiếu với nguồn, thêm số liệu game mobile Việt Nam (Gamota), ghi ngày truy cập. Đối chiếu số liệu thị trường ở Bảng 1.1 của chương 1 (DataReportal Digital 2026 Việt Nam, GSMA Mobile Economy Asia Pacific 2025, Newzoo 2025 qua PocketGamer.biz) với trang gốc, thêm một số liệu về game di động ở Việt Nam có nguồn, ghi ngày truy cập trong `deliverables/a01/report/bib/references.bib` | Bảng 1.1 đã kiểm tra; ngày truy cập | 1.1 | Huy | 06/11 |
| COL-06 | Máy test: model, hệ điều hành, chip, RAM, màn hình; ít nhất một máy hoặc emulator Android 8.x. Đang có: iPhone 17 của Hưng và máy của ba người bạn (2 Android, 1 iOS) | `a01/test-devices.md`, bảng cho chương 3 | 1.3 | Huy | 05/11 |
| COL-07 | **Xong 2026-11-10.** Họ tên, MSSV, vai trò, % đóng góp của từng người | `deliverables/a01/report/config/metadata.tex` | Bìa, hệ số cá nhân | Huy | 04/11 |
| COL-08 | **Xong 2026-11-11 (Hwng, có AI hỗ trợ):** đã đối chiếu cả 134 tiêu chí với code; 4 chỗ lệch: chữ ở AC-19.1 (code hiện "1 of 2 players want a rematch" ở chủ phòng và "You are ready. Waiting for the host..." ở máy khách), số liệu bot ở Bảng 2.28 (code: chu kỳ 0,25/0,12/0,07 s, trễ bắn 0,8-1,3/0,4-0,8/0,28-0,5 s, sai số ngắm Hard 3 độ, lead Easy 0,2, chưa có xác suất né), trạng thái FR-04 (số bot Practice nay chọn được 1-7), AC-23.1 cần phòng 8 người. Đọc tiêu chí nghiệm thu chương 2 cho phần code mình viết; báo lại số nào sai | Danh sách gửi Hưng (gói 04) | 1.2, A02 | Huy | 05/11 |
| COL-09 | Đo bản build hiện tại trên các máy COL-06: thời gian khởi động nguội (`adb shell am start -S -W`), FPS trong trận có 4 bot, dung lượng APK, thời gian từ lúc bấm tới khi vào trận, độ trễ khứ hồi qua Relay, mức tụt pin sau 10 phút chơi | Bảng cho chương 3 (số đo hiện tại đặt cạnh ngưỡng của từng NFR) | 1.3 | Huy | 06/11 |
| COL-10 | Trong Unity Editor, kiểm tra Player Settings đặt được Minimum API Level 26 và Target API Level 36 (Google Play bắt buộc API 36 với app mới và bản cập nhật từ 31/08/2026) với Unity 6000.3 và Android SDK đã cài | Được/không và phiên bản SDK, cho NFR-08, ghi vào `a01/test-devices.md`. Khôi build thử | 1.3 | Huy | 04/11 |
| COL-11 | Liệt kê mọi loại dữ liệu mà từng dịch vụ Unity đang dùng (Authentication, Lobby, Relay) và backend gửi ra khỏi máy, theo các trang "Data safety requirements" của Unity; xem thêm tùy chọn "HW statistics" trong Player Settings và engine diagnostics gửi gì (hiện cả hai đang bật), và license có cho tắt không | Các dòng TODO(team) trong Bảng 3.9 chương 3 (NFR-19, Google Play Data safety) | 1.3 | Huy | 05/11 |

## DRW: Cần vẽ

Sơ đồ có mã nguồn dạng chữ (PlantUML, Mermaid) do agent viết sẵn trong chương; Khôi kiểm tra lại với code rồi xuất ảnh. Xuất ở độ phân giải 2× hoặc PDF, lưu thành `deliverables/a01/figures/fig-<chương>-<số>-<mô-tả>.png` (hoặc `.pdf`) để báo cáo tự lấy. Tên chính là tên file mã nguồn trong `figures/src/` (`<mô-tả>` = vài chữ đầu của chú thích hình, tiếng Anh, không dấu); hình không có mã nguồn thì lấy chú thích theo cùng cách, ví dụ Hình 1.3 "SWOT of Astro Clash" → `fig-1-3-swot.png`.

| ID | Hình | Công cụ | Nguồn | Cho | Người làm | Hạn |
| --- | --- | --- | --- | --- | --- | --- |
| DRW-01 | Hình 1.2: biểu đồ khảo sát trên một bảng, mỗi câu quan trọng một biểu đồ (Q3, Q6, Q10, Q11, Q12, Q13, Q15), lưu thành `figures/fig-1-1-survey-results-key-questions.png` | Google Forms / Sheets | COL-02 | 1.1 | Khôi | 06/11 |
| DRW-02 | Hình 1.3: ba thẻ persona PA–PC từ Bảng 1.16–1.18 của chương 1 sau khi khảo sát xác nhận (dùng biểu tượng, không dùng ảnh người thật; nhân khẩu học, mục tiêu, nỗi đau, thói quen dùng điện thoại), lưu thành `figures/fig-1-3-persona-cards.png` | Figma hoặc Canva | COL-02, COL-03 | 1.1 | Khôi | 07/11 |
| DRW-03 | Hình 1.4: ảnh màn hình đối thủ (menu đầu tiên, màn hình phòng, HUD của từng đối thủ cạnh Astro Clash), lưu thành `figures/fig-1-2-competitor-screens-from-play.png` (bảng so sánh là Bảng 1.20 trong báo cáo) | Figma / trình chỉnh ảnh bất kỳ | Ảnh COL-04 | 1.1 | Khôi | 07/11 |
| DRW-04 | SWOT 2×2 từ Bảng 1.24 của chương 1, kết thúc bằng nước đi M1 của Bảng 1.25; chỉ dùng cho slide (báo cáo giữ dạng bảng), lưu thành `figures/slide-swot.png` | Figma / draw.io | Chương 1 | Slide | Khôi | 07/11 |
| DRW-05 | Hình 1.6: Venn USP (điểm mạnh của mình, điều người chơi muốn, điểm mạnh đối thủ) với các tính năng của Bảng 1.26 chương 1 đặt vào từng vùng, tô nổi vùng thắng, lưu thành `figures/fig-1-6-usp-zones.png` | Figma / draw.io | Chương 1 | 1.1 | Khôi | 07/11 |
| DRW-06 | Hình 2.1 sơ đồ use case | PlantUML (đã có mã) | `figures/src/fig-2-1-use-case-diagram.puml` | 1.2 | Khôi | 04/11 |
| DRW-07 | Hình 2.2 ma trận Impact/Effort | Mermaid (đã có mã) | `figures/src/fig-2-2-impact-effort-remaining-work.mmd` | 1.2 | Khôi | 04/11 |
| DRW-08 | Hình 4.1–4.2 sơ đồ C4 system context và container (app điện thoại, host LAN, Unity Authentication/Lobby/Relay, Supabase, LLM nét đứt). Giữ nét đứt ngắn (Planned) và nét đứt dài (tương lai) như trong mã nguồn | Mermaid (đã có mã nguồn) | `figures/src/fig-4-1-c4-system-context-diagram.mmd`, `fig-4-2-c4-container-diagram.mmd` | 1.4 | Khôi | 06/11 |
| DRW-09 | Hình 4.4 sơ đồ C4 component: app chia 3 lớp với CMP-01–CMP-26. Chỉ vẽ lại bằng draw.io (cùng tên file) nếu ảnh xuất từ Mermaid khó đọc | Mermaid (đã có mã nguồn) | `figures/src/fig-4-4-c4-component-diagram-app.mmd` | 1.4 | Khôi | 06/11 |
| DRW-10 | Hình 4.3 mô hình mạng host-authoritative (ai quyết định cái gì) | Mermaid (đã có mã nguồn) | `figures/src/fig-4-3-host-authoritative-network-model.mmd` | 1.4 | Khôi | 06/11 |
| DRW-11 | Hình 4.5–4.10 sơ đồ tuần tự SD-1–SD-6 (phòng qua Relay, một phát bắn, chu kỳ bot, đồng bộ offline, mất kết nối, phòng LAN) | Mermaid (đã có mã nguồn) | `figures/src/fig-4-5-sd-1-create-join.mmd`, `fig-4-6-sd-2-one-shot.mmd`, `fig-4-7-sd-3-bot-decision.mmd`, `fig-4-8-sd-4-match-result.mmd`, `fig-4-9-sd-5-connection-lost.mmd`, `fig-4-10-sd-6-host-join.mmd` | 1.4 | Khôi | 06/11 |
| DRW-12 | Hình 4.11–4.13 sơ đồ trạng thái ST-1 FSM bot, ST-2 các pha trận, ST-3 tàu và phi công | Mermaid (đã có mã nguồn) | `figures/src/fig-4-11-st-1-bot-finite.mmd`, `fig-4-12-st-2-match-phases.mmd`, `fig-4-13-st-3-ship-pilot.mmd` | 1.4 | Khôi | 06/11 |
| DRW-13 | Hình 5.1–5.2 ERD cơ sở dữ liệu backend (PK, FK, bội số kiểu chân chim) và mô hình dữ liệu trên máy. Nếu ảnh xuất từ Mermaid khó đọc, vẽ lại bằng dbdiagram.io cùng tên file | Mermaid (đã có mã nguồn) | `figures/src/fig-5-1-erd-backend-database.mmd`, `fig-5-2-data-model-phone.mmd` | 1.5 | Khôi | 07/11 |
| DRW-14 | Hình 5.3 các trạng thái tải lên của một bản ghi trận (đồng bộ offline-first) | Mermaid (đã có mã nguồn) | `figures/src/fig-5-3-upload-states-match-record.mmd` | 1.5 | Khôi | 07/11 |
| DRW-15 | Hình 6.1 bản đồ điều hướng SCR-01–SCR-19 | Mermaid (đã có nguồn) | `figures/src/fig-6-1-navigation-map-screens.mmd` | 1.6 | Khôi | 07/11 |
| DRW-16 | Hình 6.2–6.6 user flow: luồng chính từ mở app đến hết trận, rồi các luồng online, Practice/LAN, trong trận và hồ sơ/cài đặt/lịch sử/bảng xếp hạng kèm nhánh lỗi. Xuất từ Mermaid; chỉ vẽ lại bằng Figma hoặc draw.io (giữ nguyên tên file) nếu ảnh xuất khó đọc | Mermaid (đã có nguồn) | `figures/src/fig-6-2-main-user-flow-from.mmd`, `fig-6-3-online-room-flow-error.mmd`, `fig-6-4-practice-lan-flow-error.mmd`, `fig-6-5-match-flow-from-countdown.mmd`, `fig-6-6-profile-settings-history-leaderboard.mmd` | 1.6 | Khôi | 05/11 |
| DRW-17 | Hình 6.7 wireframe lo-fi (khung xám, vẽ trên máy với AI hỗ trợ, Khôi duyệt lựa chọn; xong 07/11): SCR-17, SCR-18, màn chuẩn bị Practice, hộp xác nhận xoá dữ liệu, màn hình tiêu đề có hàng HISTORY / LEADERBOARD mới; mỗi màn 2–3 phương án, đánh dấu phương án chọn. Lưu thành `figures/fig-6-7-low-fidelity-wireframes-key.png` | HTML, xuất bằng Chrome | Chương 6 mục 6.3 | 1.6 | Khôi | 04/11 |
| DRW-18 | Hình 6.8 design system: các token trong Bảng 6.5–6.7 chương 6 (màu, thang chữ, khoảng cách, kích thước, chuyển động) làm biến Figma đặt tên giống token, và mọi trạng thái component trong Bảng 6.8. Lưu thành `figures/fig-6-7-design-system-sheet.png` | Figma | Chương 6 mục 6.4 (giá trị từ `PixelUI.cs`) | 1.6 | Khôi | 05/11 |
| DRW-19 | **Hình 6.9–6.27 mockup hi-fi, mỗi màn SCR-01–SCR-19 một bảng** gồm mọi frame trong Bảng 6.29 chương 6 (loading, empty, error và các trạng thái khác, đúng câu chữ ở mục 6.5). Dựng lại từng ảnh chụp DRW-24 thành frame Figma, rồi vẽ thêm các trạng thái còn thiếu và SCR-17/SCR-18. Lưu thành `figures/fig-6-8-mockup-scr-01-title.png` … `fig-6-25-mockup-scr-18-leaderboard.png` (danh sách đủ ở chương 6 mục 6.6) | Figma | DRW-24, DRW-18 | 1.6 | Khôi | 08/11 |
| DRW-20 | **Prototype bấm được**, nối các frame DRW-19 theo các luồng prototype P-1–P-6 (Bảng 6.30 chương 6). Chia sẻ ở chế độ "Anyone with the link can view", mở link bằng trình duyệt chưa đăng nhập để chắc chắn thầy xem được, rồi dán link vào chương 6 mục 6.7 | Figma prototype | DRW-19 | 1.6 | Khôi | 08/11 |
| DRW-21 | Bằng chứng accessibility và Material/HIG: kiểm tra lại trên các frame DRW-19 các tỉ lệ chương 6 đã tính (Bảng 6.33–6.34, chữ ≥ 4.5:1, phi văn bản ≥ 3:1), sáu màu tàu bằng công cụ mô phỏng mù màu (Bảng 6.36), vùng chạm ≥ 48 dp (144 đơn vị tham chiếu, Bảng 6.35) và bố cục thuận tay trái. Chỗ nào không đạt thì sửa trên frame, hoặc ghi vào chương 6 như một điểm lệch có lý do | WebAIM contrast checker, plugin Figma | DRW-18, DRW-19 | 1.6 | Khôi | 08/11 |
| DRW-22 | Logo HCMUT cho trang bìa, lưu thành `figures/logo-hcmut.png` | PNG | — | Bìa | Khôi | 04/11 |
| DRW-23 | Hình cho slide: 3–4 ảnh gameplay, lưu thành `figures/slide-gameplay.png` và các file của slide mockup | Lấy từ DRW-24 | Bản build | Slide | Khôi | 09/11 |
| DRW-24 | Chụp mọi màn hình đang có trong bản build, trên điện thoại để ngang, cùng 3–4 khoảnh khắc gameplay | Ảnh chụp điện thoại | Bản build | 1.6, slide | Khôi | 04/11 |
| DRW-25 | Hình 1.1 và 1.5: quy trình thu thập yêu cầu và vòng lặp cốt lõi | Mermaid (đã có mã nguồn) | `figures/src/fig-1-1-elicitation-process-from-sources.mmd`, `fig-1-5-core-loop-shoot-move.mmd` | 1.1 | Khôi | 07/11 |

Tổng cộng khoảng 30 hình và hơn 18 frame mockup. DRW-08–DRW-16 do agent viết sẵn bằng Mermaid; Khôi chỉ cần kiểm tra lại với code và xuất ảnh. Chương 6 (viết ngày 04/11) ghi sẵn tên file của mọi hình DRW-15–DRW-19, và slide đã trỏ tới Hình 6.2, 6.10, 6.18 và 6.20.

## WRT: Viết (agent viết nháp, Hưng duyệt)

| ID | Chương | Lệnh | Chờ | Người phụ trách | Hạn |
| --- | --- | --- | --- | --- | --- |
| WRT-01 | 3 Yêu cầu phi chức năng, kèm các chuẩn bên ngoài (Android vitals, quy định target API của Google Play, WCAG 2.2, OWASP MASVS, ISO/IEC 25010) | `/a01-chapter 3` | COL-06, COL-09, COL-10, COL-11 (số liệu bổ sung sau) | Hưng | 04/11 |
| WRT-02 | 4 Kiến trúc | `/a01-chapter 4` | — | Hưng | 05/11 |
| WRT-03 | 5 Dữ liệu và API | `/a01-chapter 5` | — | Hưng | 06/11 |
| WRT-04 | 6 Nội dung UI/UX và đặc tả màn hình | `/a01-chapter 6` | DRW-16 (ảnh bổ sung sau) | Hưng | 06/11 |
| WRT-05 | 1 Phân tích vấn đề: bản nháp viết ngày 04/11 với mọi chỗ chờ dữ liệu đã đánh dấu; điền mục 1.5–1.7, Bảng 1.1, 1.3, 1.20–1.23, 1.29 từ dữ liệu | `/a01-chapter 1` | COL-02–COL-05 | Hưng | 08/11 |
| WRT-06 | 7 Truy vết, kiểm tra nhất quán, chấm thử: bản nháp viết ngày 04/11 (các ma trận, 18 lỗi đã sửa tại chương gốc, bảng thuật ngữ, danh sách việc trước A02, tóm tắt điều hành); chạy lại khi có dữ liệu của nhóm để ma trận, Bảng 7.6 và phần tóm tắt cập nhật kết quả khảo sát, phỏng vấn và usability test | `/a01-chapter 7` | Mọi chương, kết quả REP-02 trong mục 6.11 | Hưng | 09/11 |
| WRT-07 | Sửa chương 2: áp dụng góp ý COL-08 và kiểm tra từng user story theo INVEST (Independent, Negotiable, Valuable, Estimable, Small, Testable); tiêu chí nghiệm thu nào không đo được thì viết lại | `/a01-chapter 2` (chế độ duyệt) | COL-08 | Hưng | 05/11 |

REP-02 và WRT-06 cùng hạn một ngày: chậm nhất sáng 09/11 phải chạy xong usability test, để chương 6 chốt trước khi chương 7 ghép báo cáo. Nếu prototype trễ, viết mục 6.11 từ các buổi playtest của COL-03 rồi bổ sung kết quả test prototype sau.

## REP: Báo cáo, slide, nộp bài

| ID | Việc | Người làm | Hạn |
| --- | --- | --- | --- |
| REP-01 | Sau mỗi chương: chạy `node deliverables/a01/report/tools/build.mjs`, rồi biên dịch `main.tex` và `slides.tex` bằng pdfLaTeX (TeX Live) | Cả nhóm, chia sau | liên tục |
| REP-02 | Usability test prototype với 5 người: tỉ lệ hoàn thành, thời gian mỗi việc, số lần bấm nhầm, đạt/không đạt theo heuristic Nielsen. Hợp nhất là Huy, vì đã điều phối các buổi COL-03; không phải Khôi, vì người thiết kế không nên tự test thiết kế của mình | Cả nhóm, chia sau | 09/11 |
| REP-03 | Mỗi người điền cột "Checked and understood by" trong `ai-usage-log.md` cho các dòng mình đã duyệt (không còn `pending`) | Cả nhóm | 09/11 |
| REP-04 | Kiểm tra từng tài liệu tham khảo trong `deliverables/a01/report/bib/references.bib` (năm, URL), kể cả các chuẩn trích dẫn ở chương 3 | Cả nhóm, chia sau | 09/11 |
| REP-05 | Slide: mỗi người điền và trình bày các slide của chương mình (một người ghép lại); tập một lần có bấm giờ. Chỉ làm khi COL-01 xác nhận A01 có thuyết trình | Cả nhóm, chia sau | 10/11 |
| REP-06 | Xuất PDF cuối, nộp bài, gắn tag cho commit | Cả nhóm, chia sau | 10/11 |
| REP-07 | Một người (không phải agent) đọc soát tiếng Anh toàn bộ PDF: chính tả, dùng cùng một thuật ngữ ở mọi chỗ (theo bảng thuật ngữ 7.3), mọi hình và bảng đều được nhắc tới trong bài. Đọc chéo: mỗi người đọc phần mình không viết; ai đọc phần nào sẽ chốt khi chia REP | Cả nhóm, chia sau | 10/11 |

## Việc của từng người, theo ngày

Việc của mỗi người xếp theo hạn. Các việc REP ghi một lần ở cuối cho tới khi được chia.

**Huy — thu thập và hỏi (COL)**

| Hạn | Việc |
| --- | --- |
| 03/11 (hôm nay) | COL-01 hỏi thầy; gửi Google Form (COL-02) và hẹn lịch 5 buổi phỏng vấn (COL-03); COL-10 Target API 36; COL-06 máy test; COL-07 thông tin nhóm |
| 05/11 | COL-02 đủ ≥ 30 phản hồi, gửi CSV cho Khôi, viết `results.md`; COL-08 gom số sai từ từng người, gửi danh sách cho Hưng |
| 06/11 | COL-03 5 buổi phỏng vấn và `interview-notes.md`; COL-04 đối thủ và COL-05 số liệu thị trường (gửi Khôi và Hưng); COL-09 đo bản build; COL-11 bảng Data safety (gửi Hưng) |

**Khôi — vẽ (DRW)**

| Hạn | Việc |
| --- | --- |
| 04/11 | DRW-24 chụp màn hình bản build; DRW-17 wireframe lo-fi; xuất DRW-06, DRW-07; DRW-22 logo |
| 05/11 | DRW-16 user flow; DRW-18 design system (Hưng cần cả hai để viết chương 6) |
| 06/11 | DRW-01 biểu đồ khảo sát; DRW-08–DRW-12 kiểm tra và xuất từ bản nháp chương 4 của Hưng |
| 07/11 | DRW-02 persona, DRW-03 ảnh màn hình đối thủ, DRW-04 slide SWOT, DRW-05 USP; xuất DRW-13, DRW-14, DRW-15, DRW-25 |
| 08/11 | DRW-19 mockup hi-fi đủ trạng thái; DRW-20 prototype bấm được (đã kiểm tra link); DRW-21 kiểm tra accessibility và Material/HIG |
| 09/11 | DRW-23 hình cho slide, chỉ khi có thuyết trình |

**Hưng — viết (WRT)**

| Hạn | Việc |
| --- | --- |
| 04/11 | WRT-01 nháp chương 3 (số đo điền sau); bắt đầu WRT-02 để Khôi sớm có mã sơ đồ |
| 05/11 | WRT-02 chương 4; WRT-07 sửa chương 2 theo danh sách của Huy |
| 06/11 | WRT-03 chương 5; WRT-04 nội dung chương 6 và đặc tả màn hình |
| 07/11 | WRT-01 điền số đo từ COL-09 và COL-11 |
| 08/11 | WRT-05 chương 1 |
| 09/11 | WRT-06 chương 7 và chấm thử |

**Cả nhóm — REP (chia sau)**

| Hạn | Việc |
| --- | --- |
| liên tục | REP-01 build lại và biên dịch sau mỗi chương |
| 09/11 | REP-02 usability test (buổi sáng; Khôi không chạy, vì người thiết kế không nên tự test thiết kế của mình); REP-03 mỗi người điền tên vào nhật ký AI; REP-04 tài liệu tham khảo |
| 10/11 | REP-07 đọc chéo; REP-05 nếu có thuyết trình; REP-06 xuất PDF cuối và nộp bài |

Rủi ro lớn nhất: với Huy là không đủ 30 phản hồi khảo sát (gửi form ngay hôm nay và chia sẻ vào nhiều nhóm); với Khôi là khối lượng, nặng nhất trong ba người: 25 mã DRW, trong đó có 18 mockup cùng các trạng thái, trong khi hình chương 1 và phần xuất sơ đồ chương 4–6 rơi vào 06/11 và 07/11 (nếu Khôi bị trễ, phần xuất Mermaid DRW-08–DRW-15 dễ giao cho người đang rảnh nhất); với Hưng là chương 1, 6 và 7 phải chờ dữ liệu của Huy và hình của Khôi, nên làm chương 3–5 trước. Mỗi người tự commit phần việc của mình (xem mục "Commit").
