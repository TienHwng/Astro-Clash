# CO3043 Mobile App Development — Đề bài và tiêu chí chấm

> Nguồn: trang BK-LMS "Grading Rubric — Mobile Development Course Project" của cô Phan Trần Minh Khuê (đăng 2026-09-29, sửa lần cuối 2026-10-09), đã đối chiếu với file PDF ngày 2026-10-30. Đây là tiêu chí chấm duy nhất của đồ án Astro Clash.
> Môn Game (CO3045) **không** phải tiêu chí chấm của đồ án này.

## Đề bài

Trang BK-LMS "Proposal" (sửa lần cuối 2026-10-09) là toàn bộ đề bài bằng văn bản. Nhóm chọn một trong ba ý tưởng:

1. App giải trí cung cấp các dịch vụ như xem video, nghe nhạc, chơi game.
2. **Một game mobile.** Astro Clash chọn hướng này.
3. App cho trẻ tự kỷ có một số module AI.

- **Game bắt buộc phải tích hợp AI.** Trên văn bản, AI chỉ được nhắc ở hướng 3, nhưng giảng viên yêu cầu mọi game, ở môn này lẫn CO3045, đều phải tích hợp AI. AI trong game như **bot là đủ**; AI sâu hơn (coach dùng LLM, học máy) được phép nhưng không bắt buộc. Astro Clash đáp ứng yêu cầu bằng bot (AI-01 tới AI-03 trong `docs/en/ai-features.md`) và để AI sâu hơn làm hướng phát triển. Mọi tính năng AI ghi Must trong A01 đều bị nghiệm thu ở A02 như các Must khác.
- Đề không ghi số người mỗi nhóm, 2D/3D, hạn nộp hay định dạng tài liệu. "Nhóm 3 người" và "được làm 2D hoặc 3D" là do giảng viên nói, không có trên văn bản.
- Đề không nói gì về công cụ AI, mà rubric cho dùng "trong phạm vi đề bài cho phép", nên không có giới hạn bằng văn bản; vẫn bắt buộc khai báo mọi lần dùng trong `docs/en/ai-usage-log.md`.

## Cách tính điểm

- Điểm đồ án = **50% A01** (tài liệu đặc tả) + **50% A02** (sản phẩm). Mỗi bài chấm thang 100, quy về thang 10.
- **A02 được chấm theo chính A01 của nhóm**, nên A01 phải đủ cụ thể để làm chuẩn nghiệm thu.

| Mức | Tỉ lệ điểm của tiêu chí | Ý nghĩa |
| --- | --- | --- |
| Excellent | 90–100% | Đầy đủ, có lý giải, đạt chuẩn tài liệu/sản phẩm chuyên nghiệp |
| Good | 75–89% | Có đủ các thành phần chính, thiếu sót nhỏ |
| Satisfactory | 60–74% | Có thành phần cơ bản nhưng sơ sài hoặc không lý giải |
| Unsatisfactory | 0–59% | Thiếu thành phần then chốt hoặc sai nghiêm trọng |

Rubric chỉ mô tả mức Excellent, Satisfactory và Unsatisfactory cho từng tiêu chí. Mức Good không có mô tả riêng; dùng ý nghĩa chung ở bảng trên.

## A01 — Tài liệu đặc tả tổng hợp (100 điểm)

Một tài liệu duy nhất, từ thu thập yêu cầu tới kiến trúc hệ thống và mockup.

| # | Tiêu chí | Điểm | Excellent (90–100%) | Satisfactory (60–74%) | Unsatisfactory (<60%) |
| --- | --- | --- | --- | --- | --- |
| 1.1 | Phân tích vấn đề, thu thập yêu cầu | 15 | Problem statement rõ; stakeholder và persona; bằng chứng thu thập thật (phỏng vấn, khảo sát, phân tích app đối thủ) | Có mô tả vấn đề và người dùng nhưng phần lớn là giả định | Vấn đề mơ hồ; không rõ người dùng là ai hay vì sao cần app |
| 1.2 | Đặc tả yêu cầu chức năng | 20 | Use case diagram + đặc tả use case / user story có acceptance criteria kiểm thử được; ưu tiên MoSCoW | Có use case và danh sách tính năng nhưng thiếu acceptance criteria hoặc độ ưu tiên | Các tính năng rời rạc, không kiểm chứng được |
| 1.3 | Yêu cầu phi chức năng, ràng buộc mobile | 10 | NFR đo được: thời gian phản hồi, hành vi offline, bảo mật, quyền, phiên bản nền tảng/OS, pin/mạng | NFR chung chung ("app phải nhanh") | Thiếu hoặc không liên quan tới mobile |
| 1.4 | Thiết kế kiến trúc hệ thống | 20 | Kiến trúc tổng thể (app ↔ backend ↔ dịch vụ ngoài) và kiến trúc trong app (MVVM/Clean...); sequence diagram cho các luồng chính; lý do chọn công nghệ | Có sơ đồ kiến trúc nhưng thiếu lý giải hoặc thiếu chi tiết trong app | Chỉ liệt kê tên công nghệ, không có thiết kế |
| 1.5 | Thiết kế dữ liệu và API | 10 | ERD/data model, chiến lược lưu cục bộ, API contract (endpoint, request/response, mã lỗi) | Có data model, API chỉ phác thảo | Thiếu hoặc không khớp với tính năng |
| 1.6 | UI/UX và mockup | 15 | User flow đầy đủ; mockup hi-fi nhất quán theo Material/HIG; trạng thái loading/empty/error; prototype bấm được; có xét accessibility | Có các màn hình chính, còn chỗ không nhất quán hoặc thiếu trạng thái phụ | Wireframe sơ sài, thiếu màn hình quan trọng |
| 1.7 | Truy vết, chất lượng tài liệu | 10 | Ma trận Requirement → Use case → Screen → Architecture component; trình bày nhất quán, chuyên nghiệp | Bố cục hợp lý nhưng các phần không truy vết được sang nhau | Rời rạc, nhiều chỗ mâu thuẫn |

## A02 — Sản phẩm (100 điểm)

Nghiệm thu theo acceptance criteria và kiến trúc nhóm đã viết trong A01.

| # | Tiêu chí | Điểm | Excellent (90–100%) | Satisfactory (60–74%) | Unsatisfactory (<60%) |
| --- | --- | --- | --- | --- | --- |
| 2.1 | Đủ tính năng theo spec | 25 | 100% Must và phần lớn Should qua acceptance criteria của A01 | Phần lớn Must đã làm; một số chưa xong | Thiếu nhiều tính năng lõi |
| 2.2 | Tuân thủ kiến trúc, chất lượng code | 20 | Đúng kiến trúc đã thiết kế, phân lớp rõ, quản lý state tốt; code sạch; lịch sử Git đều với nhánh/PR | Lệch nhẹ so với thiết kế; chạy được nhưng có code lặp | Code dồn một chỗ, bỏ qua thiết kế; dồn commit vào cuối |
| 2.3 | UI/UX đã làm | 15 | Giống mockup; xử lý loading/empty/error; chạy tốt trên nhiều kích thước màn hình | Màn hình chính giống mockup, có lỗi hiển thị nhỏ | Lệch xa mockup, layout bị vỡ |
| 2.4 | Dữ liệu, tích hợp, xử lý lỗi | 10 | Tích hợp backend/API thật; xử lý mất mạng, validate input, cache/offline như spec | Có tích hợp nhưng xử lý lỗi sơ sài | Dữ liệu ghi cứng, crash khi lỗi mạng |
| 2.5 | Kiểm thử | 10 | Unit test cho logic lõi + test case thủ công gắn với acceptance criteria, có báo cáo kết quả | Có vài test nhưng không gắn với spec | Không kiểm thử |
| 2.6 | Bảo mật, hiệu năng | 5 | Token/key lưu an toàn, xin quyền đúng lúc, không có secret trong repo; tương tác mượt | Có phòng ngừa cơ bản | Lộ API key, xin quá nhiều quyền |
| 2.7 | Build, triển khai, tài liệu | 5 | Build cài được (APK/TestFlight/Expo); README hướng dẫn chạy rõ ràng | Chạy được nhưng phải sửa cấu hình thủ công | Không build được từ repo |
| 2.8 | Demo, vấn đáp | 10 | Demo có kịch bản, trơn tru; mọi thành viên giải thích được code mình viết | Demo chạy được, trả lời còn lúng túng | Nhóm không giải thích được code của mình |

## Quy định thêm

| Quy định | Hệ quả |
| --- | --- |
| Change log so với spec: mọi thay đổi thiết kế trong A02 phải ghi lại kèm lý do | Thay đổi không giải thích bị trừ ở 2.1 và 2.2 |
| **Gate:** app phải build và chạy được từ repo theo README | Không build được → A02 tối đa 40/100 |
| Hệ số cá nhân theo đánh giá chéo, Git contribution và vấn đáp | Điểm cá nhân = điểm nhóm × 0,8–1,2 |
| Được dùng công cụ AI trong phạm vi đề bài cho phép, và phải khai báo | Không khai báo hoặc không giải thích được code → xét ở 2.8 và hệ số cá nhân |
| Nộp trễ | Đề xuất trừ 10%/ngày, tối đa 3 ngày |
| Review giữa kỳ A02: nhóm trình bày tiến độ và bản build sơ bộ | Không chấm điểm; dùng để góp ý sớm |

## Hệ quả cho người và agent làm việc trên repo

- Chỉ ghi **Must** cho những gì chắc chắn làm xong; mọi Must đều bị nghiệm thu ở A02.
- Mỗi tính năng phải truy vết được: FR → Use case → Màn hình → Thành phần kiến trúc.
- Không bao giờ đưa API key hay secret vào app hoặc repo.
- Commit nhỏ, đều, qua nhánh và PR; mỗi người tự commit phần mình làm. Dồn commit vào cuối là mức Unsatisfactory của 2.2.
- Giữ README build Android luôn đúng.
- Mọi thay đổi thiết kế sau A01 (ví dụ dash thẳng thay cho bay vòng ArcDash) phải ghi vào `docs/en/decisions.md` kèm lý do; file đó chính là change log mà rubric yêu cầu.

## Cần xác minh (chưa có trong tài liệu môn học hiện có)

> Agent: không tự điền các mục này bằng kiến thức chung. Hỏi người dùng tài liệu chính thức, rồi cập nhật file này và xoá mục đó.

- Định dạng A01: loại file, giới hạn số trang hoặc số chữ, ngôn ngữ (Anh hay Việt), mẫu hoặc thứ tự chương bắt buộc, nơi nộp.
- Ngày chính xác: hạn A01 (nhóm đang giả định khoảng 2026-11-10, chưa xác nhận), buổi review giữa kỳ A02, hạn A02, demo và vấn đáp.
- Nội dung nộp A02: APK, link source, video demo, định dạng báo cáo test.
- Cách đánh giá chéo (peer review) để tính hệ số cá nhân.
- Mức trừ nộp trễ (10% mỗi ngày) đã chốt hay vẫn là đề xuất.
