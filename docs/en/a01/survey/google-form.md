# Survey Form (Google Form)

> Elicitation tool for A01 chapter 1 (criterion 1.1). Owner: Huy. Target: **≥ 30 responses by 2026-11-05**.
> Copy the Vietnamese questions into Google Forms as written. The English copy goes into Appendix C of A01; the results go into Appendix E (`results.md`, task COL-02).
> Do not change a question after the form is sent; if a change is needed, note it in the results file with the date.

## How to Run It

1. Create the form with the settings below, one section per part (A–D). Mark only the questions with * as required.
2. Do **not** collect email addresses automatically. Question 18 is the only contact field and it is optional.
3. Share it in class groups, game clubs and friends' chats; note every channel used and its date in `survey/results.md`.
4. When the form closes, export the responses to CSV and keep the file outside the repo if anyone left contact details. Put only counts and anonymous quotes into `survey/results.md`.

## Form Header (Vietnamese)

**Khảo sát thói quen chơi game PvP trên điện thoại**
Nhóm sinh viên HCMUT môn Phát triển ứng dụng di động đang thiết kế một game bắn tàu vũ trụ 2D chơi cùng bạn bè. Khảo sát mất khoảng 3 phút và ẩn danh. Kết quả chỉ dùng cho bài tập của môn học.

## Questions

Each question lists the requirement it helps to confirm or change, so the results can be traced into chapter 1 (section 1.11).

### A. Về bạn

| # | Vietnamese (in the form) | Type and options | English | Informs |
| --- | --- | --- | --- | --- |
| 1* | Bạn bao nhiêu tuổi? | One choice: Dưới 18 / 18–22 / 23–27 / 28 trở lên | Age group | Personas |
| 2* | Bạn đang là? | One choice: Học sinh / Sinh viên / Đi làm / Khác | Occupation | Personas, stakeholders |
| 3* | Điện thoại chính của bạn chạy hệ điều hành nào? | One choice: Android / iOS / Cả hai | Main phone OS | NFR-08, Could: iOS |
| 4* | Điện thoại của bạn khoảng bao nhiêu tiền khi mua? | One choice: Dưới 5 triệu / 5–10 triệu / 10–20 triệu / Trên 20 triệu / Không nhớ | Phone price range | NFR-01 reference device, NFR-10 |

### B. Thói quen chơi game

| # | Vietnamese (in the form) | Type and options | English | Informs |
| --- | --- | --- | --- | --- |
| 5* | Bạn chơi game trên điện thoại bao lâu một lần? | One choice: Hằng ngày / Vài lần một tuần / Mỗi tuần một lần / Hiếm khi / Không chơi | How often you play | Problem statement |
| 6* | Một lần chơi của bạn thường kéo dài bao lâu? | One choice: Dưới 5 phút / 5–15 phút / 15–30 phút / Trên 30 phút | Typical session length | FR-15 match length, NFR-10 |
| 7 | Bạn hay chơi game điện thoại vào lúc nào? | Multiple choice: Lúc di chuyển / Giờ nghỉ giữa giờ học, làm / Ở nhà / Khi ngồi cùng bạn bè / Khác | When you play | Personas, problem statement |
| 8 | Bạn thường chơi thể loại nào? | Multiple choice: Bắn súng / MOBA / Battle royale / Party game nhiều người / Giải đố, casual / Khác | Genres you play | Competitor analysis |
| 9 | Game nào bạn hay chơi cùng bạn bè nhất? | Short text | Game you play most with friends | Competitor analysis |

### C. Chơi cùng bạn bè

| # | Vietnamese (in the form) | Type and options | English | Informs |
| --- | --- | --- | --- | --- |
| 10* | Bạn thường chơi game cùng bạn bè theo cách nào? | One choice: Ngồi cùng một chỗ / Online mỗi người một nơi / Cả hai / Không chơi cùng bạn bè | How you play with friends | FR-05, FR-06 (LAN) vs FR-07–FR-09 (online) |
| 11 | Những điều gì làm bạn khó chịu khi rủ bạn bè vào chơi? | Multiple choice: Phải tạo tài khoản, đăng nhập / Ghép trận lâu / Lag, mạng yếu / Game nặng, tải lâu / Trận quá dài / Nạp tiền mới mạnh / Bạn dùng hệ điều hành khác / Không đủ người chơi / Khác | Pain points when playing with friends | Problem statement, FR-03, FR-04, NFR-03, NFR-04 |
| 12* | Mức độ quan trọng với bạn (1 = không quan trọng, 5 = rất quan trọng) | Grid 1–5, one row each: Trận ngắn khoảng 2 phút / Không cần đăng nhập vẫn chơi được / Chơi được khi không có mạng / Chơi chung qua cùng Wi-Fi / Vào phòng bằng mã / Có bot khi thiếu người / Tự chỉnh vị trí, cỡ nút / Có tiếng Việt | Importance of candidate features | MoSCoW (chapter 2), USP |

### D. Ý tưởng game

> Short description shown above this section: *"Trong Astro Clash, tàu không có nút di chuyển. Mỗi phát bắn đẩy tàu lùi lại theo hướng ngược với viên đạn, nên bắn cũng chính là cách di chuyển và né đạn. Ngoài ra tàu có thể lướt nhanh (dash) 3 lần rồi phải chờ hồi."*

| # | Vietnamese (in the form) | Type and options | English | Informs |
| --- | --- | --- | --- | --- |
| 13* | Bạn thấy ý tưởng di chuyển bằng lực giật này thế nào? | Scale 1–5 (1 = không hứng thú, 5 = rất muốn thử) | Interest in recoil-only movement | USP, FR-12 |
| 14* | Bạn thích điều khiển kiểu nào trên điện thoại? | One choice: Joystick ảo và nút bấm / Chạm vào màn hình / Nghiêng máy / Tay cầm rời; plus checkbox "Tôi thuận tay trái" | Preferred controls; left-handed | FR-12, FR-28, NFR-09 |
| 15* | Dung lượng tải game tối đa bạn chấp nhận? | One choice: Dưới 50 MB / 50–150 MB / 150–300 MB / Bao nhiêu cũng được | Maximum download size | NFR-03 |
| 16 | Bạn đã từng bỏ một game vì máy nóng hoặc tốn pin chưa? | One choice: Có / Không | Quit a game because of heat or battery | NFR-01, NFR-10 |
| 17 | Một tính năng sẽ làm bạn rủ bạn bè chơi game này là gì? | Paragraph | One feature that would make you invite friends | USP, Could items |
| 18 | Bạn có muốn tham gia một buổi phỏng vấn và chơi thử 15 phút không? Nếu có, để lại tên hoặc liên hệ. | Short text, optional | Contact for an interview (optional) | Interview recruitment |

## After Closing

Fill in `survey/results.md` (created by Huy when the form closes) with:

- Number of responses, collection dates and channels.
- A count table and a chart for every question; the mean and the distribution for each row of question 12 and for question 13.
- Up to 10 short anonymous quotes from questions 9, 11 and 17.
- Three to five findings, each with the FR or NFR it confirms or changes (copied into A01 section 1.11).
