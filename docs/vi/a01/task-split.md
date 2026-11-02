# Chia việc A01: cần vẽ gì, cần làm gì

> Lập ngày 2026-11-02, sau khi đã viết xong chương 0 và 2; sửa lại cùng ngày sau khi đối chiếu từng việc với rubric CO3043 và các chuẩn bên ngoài. Hạn nộp tạm tính **2026-11-10** (chưa xác nhận; việc COL-01 sẽ xác nhận).
> Nhóm có **3 thành viên**, vai trò theo `a01-plan.md`: **TV1** yêu cầu, **TV2** kiến trúc và dữ liệu, **TV3** UI/UX. Việc chung chia sao cho khối lượng ba người gần bằng nhau: TV3 chỉ làm phần Figma và chương 6, đây là khối việc lớn nhất; TV1 liên lạc với thầy, phụ trách mọi buổi làm việc với người thật (khảo sát, phỏng vấn, usability test) và viết chương 7; TV2 duyệt chương 3–5 do agent viết nháp, chụp màn hình bản build, và lo báo cáo LaTeX, thông tin nhóm, tài liệu tham khảo, slide, nộp bài. Điền tên vào Bảng 1 trước khi gửi nhóm.
> Mã việc: **COL** thu thập và hỏi, **DRW** vẽ, **WRT** viết, **REP** báo cáo, slide và nộp bài (ví dụ DRW-06). Tên file theo mục "Naming" trong `docs/en/a01/latex/README.md`.
> "Agent" là một session Claude Code chạy `/a01-chapter N`; thành viên đứng tên là người duyệt kết quả và là người thuyết trình phần đó.

**Bảng 1 — Ai làm vai nào** (`TODO(team)`)

| Vai trò | Thành viên | MSSV | Phụ trách chương | Việc chung |
| --- | --- | --- | --- | --- |
| TV1 | | | 1, 7 (và kiểm tra chương 2) | Liên lạc với thầy, khảo sát, phỏng vấn, usability test |
| TV2 | | | 3, 4, 5 | Chụp màn hình bản build, báo cáo LaTeX, thông tin nhóm, tài liệu tham khảo, slide, nộp bài |
| TV3 | | | 6 | Figma: design system, mockup, prototype |

## Đường găng

Agent viết được chương 2–5 từ code ngay hôm nay. **Chương 1 (15 điểm) phải chờ dữ liệu khảo sát và phỏng vấn, chương 6 (15 điểm) phải chờ mockup Figma.** Đây là hai chỗ duy nhất có thể mất tới 30 điểm, nên các việc COL-02–COL-04, DRW-17–DRW-20 và DRW-24 phải bắt đầu hôm nay.

Với tiêu chí 1.1, thầy phải thấy chính bằng chứng chứ không chỉ bộ câu hỏi: kết quả khảo sát và ghi chú phỏng vấn được đưa vào Phụ lục E và F (COL-02, COL-03). Thiếu hai phụ lục này thì chương 1 trông như tự giả định, rubric chỉ chấm mức Satisfactory.

## Commit (hệ số cá nhân)

Điểm cá nhân = điểm nhóm × 0.8–1.2, một phần dựa trên đóng góp Git. Mỗi người tự commit phần việc của mình trên nhánh `feat/*` riêng rồi mở PR vào `dev`: hình đã xuất, ảnh mockup, kết quả khảo sát, ghi chú phỏng vấn, và các chỗ sửa sau khi duyệt chương của mình. Không ai commit hộ file của người khác.

## COL: Thu thập và hỏi (bắt đầu hôm nay)

| ID | Việc | Kết quả | Cho | Người làm | Hạn |
| --- | --- | --- | --- | --- | --- |
| COL-01 | Hỏi thầy: định dạng file, giới hạn số trang, hạn nộp, có thuyết trình không, bao nhiêu phút, ngày nào, có bắt buộc template không. Xin luôn slide các chương sau (mẫu use case, kiến trúc, API, bảo mật), vì hiện mới tóm tắt được chương 1–2 | Ghi vào mục "Gaps to Verify" của `course/CO3043-rubric.md`; tóm tắt slide vào `course/CO3043-lecture-notes.md` | Cả A01 | TV1 | 03/11 |
| COL-02 | Gửi Google Form, thu **≥ 30** phản hồi, xuất CSV | `a01/survey/results.md`: thời gian thu và số người n, mỗi câu một bảng (số lượng và %), câu trả lời mở gom theo chủ đề; thành Phụ lục E | 1.1 | TV1 | 05/11 |
| COL-03 | Phỏng vấn 5 người kèm playtest theo kịch bản | `a01/survey/interview-notes.md`: mỗi người một mục P1–P5 (không ghi tên thật) gồm hồ sơ, đồng ý tham gia, câu trả lời, trích dẫn, kết quả và thời gian từng việc playtest; thành Phụ lục F | 1.1 (và mục 6.11) | TV1 | 06/11 |
| COL-04 | Chơi Astro Party, Mini Militia, Brawl Stars mỗi game 30 phút; chụp menu, phòng chờ, HUD | `figures/competitors/` | 1.1 | TV1 | 06/11 |
| COL-05 | Số liệu thị trường có nguồn (GSMA Mobile Economy, DataReportal Digital 2025 Việt Nam) | Số liệu + URL | 1.1 | TV1 | 06/11 |
| COL-06 | Máy test: model, phiên bản Android, RAM; ít nhất một máy hoặc emulator Android 8.x | Bảng cho chương 3 | 1.3 | TV2 | 05/11 |
| COL-07 | Họ tên, MSSV, vai trò, % đóng góp của từng người | `latex/frontmatter/team.tex`, `latex/frontmatter/cover.tex` | Bìa, hệ số cá nhân | TV2 | 04/11 |
| COL-08 | Đọc tiêu chí nghiệm thu chương 2 cho phần code mình viết; báo lại số nào sai | Góp ý cho TV1 | 1.2, A02 | Cả nhóm | 05/11 |
| COL-09 | Đo bản build hiện tại trên các máy COL-06: thời gian khởi động nguội (`adb shell am start -S -W`), FPS trong trận có 4 bot, dung lượng APK, thời gian từ lúc bấm tới khi vào trận, độ trễ khứ hồi qua Relay, mức tụt pin sau 10 phút chơi | Bảng cho chương 3 (số đo hiện tại đặt cạnh ngưỡng của từng NFR) | 1.3 | TV2 | 06/11 |
| COL-10 | Trong Unity Editor, kiểm tra Player Settings đặt được Minimum API Level 26 và Target API Level 36 (Google Play bắt buộc API 36 với app mới và bản cập nhật từ 31/08/2026) với Unity 6000.3 và Android SDK đã cài | Được/không và phiên bản SDK, cho NFR-08 | 1.3 | TV2 | 04/11 |
| COL-11 | Liệt kê mọi loại dữ liệu mà từng dịch vụ Unity đang dùng (Authentication, Lobby, Relay) và backend gửi ra khỏi máy, theo các trang "Data safety requirements" của Unity | Bảng cho chương 3 (NFR-19, Google Play Data safety) | 1.3 | TV2 | 05/11 |

## DRW: Cần vẽ

Sơ đồ có mã nguồn dạng chữ (PlantUML, Mermaid) do agent viết sẵn trong chương; người phụ trách kiểm tra lại với code rồi xuất ảnh. Xuất ở độ phân giải 2× hoặc PDF, lưu thành `docs/en/a01/latex/figures/fig-<chương>-<số>-<mô-tả>.png` (hoặc `.pdf`) để báo cáo tự lấy. Tên chính là tên file mã nguồn trong `figures/src/` (`<mô-tả>` = vài chữ đầu của chú thích hình, tiếng Anh, không dấu); hình không có mã nguồn thì lấy chú thích theo cùng cách, ví dụ Hình 1.3 "SWOT of Astro Clash" → `fig-1-3-swot.png`.

| ID | Hình | Công cụ | Nguồn | Cho | Người làm | Hạn |
| --- | --- | --- | --- | --- | --- | --- |
| DRW-01 | Biểu đồ khảo sát, mỗi câu quan trọng một biểu đồ (8–10 cái) | Google Forms / Sheets | COL-02 | 1.1 | TV1 | 06/11 |
| DRW-02 | 2–3 thẻ persona (ảnh đại diện, nhân khẩu học, mục tiêu, nỗi đau, thói quen dùng điện thoại) | Figma hoặc Canva | COL-02, COL-03 | 1.1 | TV1 | 07/11 |
| DRW-03 | Bảng so sánh đối thủ kèm ảnh chụp | Bảng trong báo cáo + ảnh COL-04 | COL-04 | 1.1 | TV1 | 07/11 |
| DRW-04 | SWOT 2×2, kết thúc bằng một nước đi chiến lược | Figma / draw.io | Chương 1 | 1.1 | TV1 | 07/11 |
| DRW-05 | Venn USP (điểm mạnh của mình, điều người chơi muốn, điểm mạnh đối thủ; vùng thắng) | Figma / draw.io | Chương 1 | 1.1 | TV1 | 07/11 |
| DRW-06 | Hình 2.1 sơ đồ use case | PlantUML (đã có mã) | `figures/src/fig-2-1-use-case-diagram.puml` | 1.2 | TV2 | 04/11 |
| DRW-07 | Hình 2.2 ma trận Impact/Effort | Mermaid (đã có mã) | `figures/src/fig-2-2-impact-effort-remaining-work.mmd` | 1.2 | TV2 | 04/11 |
| DRW-08 | Kiến trúc tổng thể theo các cấp C4: system context, rồi container (app điện thoại, Unity Lobby/Relay, host LAN, Supabase, LLM nét đứt) | draw.io hoặc Mermaid | Chương 4 | 1.4 | TV2 | 06/11 |
| DRW-09 | Kiến trúc 3 lớp trong app, gắn với thư mục thật (CMP-01–CMP-23), tức cấp component của app trong C4 | draw.io | Chương 4 | 1.4 | TV2 | 06/11 |
| DRW-10 | Mô hình mạng host-authoritative (ai quyết định cái gì) | Mermaid | Chương 4 | 1.4 | TV2 | 06/11 |
| DRW-11 | 5 sơ đồ tuần tự SD-1–SD-5 (phòng qua Relay, một phát bắn, chu kỳ bot, đồng bộ offline, mất kết nối) | Mermaid | Chương 4 | 1.4 | TV2 | 06/11 |
| DRW-12 | 3 sơ đồ trạng thái ST-1 FSM bot, ST-2 các pha trận, ST-3 tàu → phi công | Mermaid | Chương 4 | 1.4 | TV2 | 06/11 |
| DRW-13 | ERD có khóa và bội số quan hệ | Mermaid / dbdiagram.io | Chương 5 | 1.5 | TV2 | 07/11 |
| DRW-14 | Luồng đồng bộ offline-first của một bản ghi trận | Mermaid | Chương 5 | 1.5 | TV2 | 07/11 |
| DRW-15 | Bản đồ điều hướng SCR-01–SCR-18 | Mermaid (agent viết sẵn trong chương 6) | Chương 6 | 1.6 | TV2 | 07/11 |
| DRW-16 | User flow: mở app → đặt tên → Practice/LAN/Online → phòng → trận → kết quả, có nhánh lỗi | Figma / draw.io | Dàn ý chương 6 | 1.6 | TV3 | 05/11 |
| DRW-17 | Wireframe lo-fi vẽ tay trên giấy, chụp ảnh | Giấy | — | 1.6 | TV3 | 04/11 |
| DRW-18 | Design system: bảng màu, cỡ chữ VT323, lưới 8 đơn vị, trạng thái nút (default, pressed, disabled, error, empty) | Figma | Màu trong `PixelUI.cs` | 1.6 | TV3 | 05/11 |
| DRW-19 | **Mockup hi-fi SCR-01–SCR-18**, kèm trạng thái loading, empty, error. Dựng lại từng ảnh chụp DRW-24 thành frame Figma, rồi vẽ thêm các trạng thái còn thiếu và SCR-17/SCR-18 | Figma | DRW-24 | 1.6 | TV3 | 08/11 |
| DRW-20 | **Prototype bấm được**, nối các frame DRW-19 theo luồng DRW-16. Chia sẻ ở chế độ "Anyone with the link can view" và mở link bằng trình duyệt chưa đăng nhập để chắc chắn thầy xem được | Figma prototype | DRW-19 | 1.6 | TV3 | 08/11 |
| DRW-21 | Bằng chứng accessibility và Material/HIG: tương phản chữ ≥ 4.5:1 và tương phản thành phần phi văn bản ≥ 3:1 (icon, HUD, joystick, viền nút; WCAG 2.2), mô phỏng mù màu cho 8 màu người chơi, và kiểm tra các frame DRW-19 về vùng chạm ≥ 48 dp và bố cục cho người thuận tay trái. Chỗ nào không đạt thì sửa trên frame, hoặc ghi vào chương 6 như một điểm lệch có lý do | WebAIM contrast checker, plugin Figma | DRW-18, DRW-19 | 1.6 | TV3 | 08/11 |
| DRW-22 | Logo HCMUT cho trang bìa, lưu thành `figures/logo-hcmut.png` | PNG | — | Bìa | TV2 | 04/11 |
| DRW-23 | Hình cho slide: 3–4 ảnh gameplay, lưu thành `figures/slide-gameplay.png` và các file của slide mockup | Lấy từ DRW-24 | Bản build | Slide | TV2 | 09/11 |
| DRW-24 | Chụp mọi màn hình đang có trong bản build, trên điện thoại để ngang, cùng 3–4 khoảnh khắc gameplay | Ảnh chụp điện thoại | Bản build | 1.6, slide | TV2 | 04/11 |

Tổng cộng khoảng 30 hình và hơn 18 frame mockup. DRW-08–DRW-15 do agent viết sẵn bằng Mermaid; người phụ trách chỉ cần kiểm tra lại với code và xuất ảnh.

## WRT: Viết (agent viết nháp, người phụ trách duyệt)

| ID | Chương | Lệnh | Chờ | Người phụ trách | Hạn |
| --- | --- | --- | --- | --- | --- |
| WRT-01 | 3 Yêu cầu phi chức năng, kèm các chuẩn bên ngoài (Android vitals, quy định target API của Google Play, WCAG 2.2, OWASP MASVS, ISO/IEC 25010) | `/a01-chapter 3` | COL-06, COL-09, COL-10, COL-11 (số liệu bổ sung sau) | TV2 | 04/11 |
| WRT-02 | 4 Kiến trúc | `/a01-chapter 4` | — | TV2 | 05/11 |
| WRT-03 | 5 Dữ liệu và API | `/a01-chapter 5` | — | TV2 | 06/11 |
| WRT-04 | 6 Nội dung UI/UX và đặc tả màn hình | `/a01-chapter 6` | DRW-16 (ảnh bổ sung sau) | TV3 | 06/11 |
| WRT-05 | 1 Phân tích vấn đề | `/a01-chapter 1` | COL-02–COL-05 | TV1 | 07/11 |
| WRT-06 | 7 Truy vết, kiểm tra nhất quán, chấm thử | `/a01-chapter 7` | Mọi chương, kết quả REP-02 trong mục 6.11 | TV1 | 09/11 |
| WRT-07 | Sửa chương 2: áp dụng góp ý COL-08 và kiểm tra từng user story theo INVEST (Independent, Negotiable, Valuable, Estimable, Small, Testable); tiêu chí nghiệm thu nào không đo được thì viết lại | `/a01-chapter 2` (chế độ duyệt) | COL-08 | TV1 | 05/11 |

REP-02 và WRT-06 cùng hạn một ngày: chậm nhất sáng 09/11 phải chạy xong usability test, để chương 6 chốt trước khi chương 7 ghép báo cáo. Nếu prototype trễ, viết mục 6.11 từ các buổi playtest của COL-03 rồi bổ sung kết quả test prototype sau.

## REP: Báo cáo, slide, nộp bài

| ID | Việc | Người làm | Hạn |
| --- | --- | --- | --- |
| REP-01 | Sau mỗi chương: chạy `node docs/en/a01/latex/tools/build.mjs`, rồi biên dịch `report.tex` và `slides.tex` bằng pdfLaTeX (TeX Live) | TV2 | liên tục |
| REP-02 | Usability test prototype với 5 người: tỉ lệ hoàn thành, thời gian mỗi việc, số lần bấm nhầm, đạt/không đạt theo heuristic Nielsen. TV1 làm vì đã điều phối các buổi COL-03, và người thiết kế không nên tự test thiết kế của mình | TV1 | 09/11 |
| REP-03 | Mỗi người điền cột "Checked and understood by" trong `ai-usage-log.md` cho các dòng mình đã duyệt (không còn `pending`) | Cả nhóm | 09/11 |
| REP-04 | Kiểm tra từng tài liệu tham khảo trong `latex/references.bib` (năm, URL), kể cả các chuẩn trích dẫn ở chương 3 | TV2 | 09/11 |
| REP-05 | Slide: mỗi người điền và trình bày các slide của chương mình (TV2 ghép lại); tập một lần có bấm giờ. Chỉ làm khi COL-01 xác nhận A01 có thuyết trình | Cả nhóm | 10/11 |
| REP-06 | Xuất PDF cuối, nộp bài, gắn tag cho commit | TV2 | 10/11 |
| REP-07 | Một người (không phải agent) đọc soát tiếng Anh toàn bộ PDF: chính tả, dùng cùng một thuật ngữ ở mọi chỗ (theo bảng thuật ngữ 7.3), mọi hình và bảng đều được nhắc tới trong bài. Đọc chéo: TV1 đọc chương 3–6, TV2 đọc chương 1, 2, 7, TV3 đọc phần đầu và các phụ lục | Cả nhóm | 10/11 |

## Việc của từng người, theo ngày

Việc của mỗi người xếp theo hạn. Việc "Cả nhóm" có trong danh sách của cả ba người.

**TV1 — yêu cầu (chương 1, 7; kiểm tra chương 2)**

| Hạn | Việc |
| --- | --- |
| 02/11 (hôm nay) | Gửi Google Form (COL-02), hẹn lịch 5 buổi phỏng vấn (COL-03) |
| 03/11 | COL-01 hỏi thầy |
| 05/11 | COL-02 đủ ≥ 30 phản hồi và `results.md`; COL-08; WRT-07 sửa chương 2 |
| 06/11 | COL-03 5 buổi phỏng vấn và `interview-notes.md`; COL-04 đối thủ; COL-05 số liệu thị trường; DRW-01 biểu đồ khảo sát |
| 07/11 | DRW-02 persona, DRW-03 bảng đối thủ, DRW-04 SWOT, DRW-05 USP; WRT-05 chương 1 |
| 09/11 | REP-02 usability test (buổi sáng); WRT-06 chương 7 và chấm thử; REP-03 |
| 10/11 | REP-07 đọc chương 3–6; REP-05 nếu có thuyết trình |

**TV2 — kiến trúc và dữ liệu (chương 3, 4, 5), báo cáo và nộp bài**

| Hạn | Việc |
| --- | --- |
| 04/11 | DRW-24 chụp màn hình bản build (TV3 cần cho DRW-19); COL-07 thông tin nhóm; COL-10 API level; xuất DRW-06, DRW-07; DRW-22 logo; WRT-01 chương 3 |
| 05/11 | COL-06 máy test; COL-11 bảng data safety; COL-08; WRT-02 chương 4 |
| 06/11 | COL-09 đo hiện trạng; WRT-03 chương 5; xuất DRW-08–DRW-12 |
| 07/11 | Xuất DRW-13, DRW-14, DRW-15 |
| 09/11 | DRW-23 hình cho slide; REP-04 tài liệu tham khảo; REP-03 |
| 10/11 | REP-07 đọc chương 1, 2, 7; REP-05 nếu có thuyết trình; REP-06 xuất PDF cuối và nộp bài |
| liên tục | REP-01 build lại và biên dịch sau mỗi chương |

**TV3 — UI/UX (chương 6)**

| Hạn | Việc |
| --- | --- |
| 04/11 | DRW-17 wireframe vẽ tay |
| 05/11 | DRW-16 user flow; DRW-18 design system; COL-08 |
| 06/11 | WRT-04 nội dung chương 6 và đặc tả màn hình |
| 08/11 | DRW-19 mockup hi-fi đủ trạng thái; DRW-20 prototype bấm được (đã kiểm tra link); DRW-21 kiểm tra accessibility và Material/HIG |
| 09/11 | REP-03 |
| 10/11 | REP-07 đọc phần đầu và các phụ lục; REP-05 nếu có thuyết trình |

Rủi ro lớn nhất: với TV1 là không đủ 30 phản hồi khảo sát (gửi form ngay hôm nay và chia sẻ vào nhiều nhóm); với TV3 là 18 mockup cùng các trạng thái (ảnh chụp DRW-24 ngày 04/11 giúp bớt phần lớn công vẽ). Mỗi người tự commit phần việc của mình (xem mục "Commit").
