# Thuyết trình A01: hướng dẫn tập

Bộ slide: `index.html`, gồm 16 slide chính và các slide backup B0–B13 nằm sau slide cảm ơn. Khi tập, bấm **S** để mở presenter view: có notes EN/VI, đồng hồ so với kế hoạch 15:25 và các chỗ `[bấm]`. Lúc hỏi đáp, bấm **O** để thấy và nhảy tới các backup B0–B13.

## Thời gian từng người

| Người | Slide | Thời gian |
| --- | --- | --- |
| Hưng | 1–2, 12–16 | 4:20 |
| Huy | 3–5, 11 | 3:55 |
| Khôi | 6–10 | 4:10, cộng 3:00 demo |
| **Tổng** | | **15:25** (nói khoảng 12:25) |

## Câu mở đầu và câu nối

Câu đầy đủ nằm trong notes của từng slide. Cột phải là câu cuối, dẫn sang slide sau.

| Slide | Người | Mở đầu | Câu nối sang slide sau |
| --- | --- | --- | --- |
| 1 | Hưng | "Chào cô và các bạn." | "…nhớ lại lần gần nhất rủ bạn bè chơi game trong giờ giải lao." |
| 2 | Hưng | "Đây là Minh…" | "Huy đã hỏi người chơi thật xem vấn đề của Minh có thật không." |
| 3 | Huy | "Cảm ơn Hưng." | "…điều gì sẽ khiến họ đồng ý chơi." |
| 4 | Huy | "Nhóm hỏi luôn câu đó…" | "Vậy tại sao cần thêm một game nữa?" |
| 5 | Huy | "Nhóm so sánh với 3 game…" | "Khôi sẽ cho thấy Astro Clash làm gì ở chỗ đó." |
| 6 | Khôi | "Cảm ơn Huy." | "…'bắn là di chuyển' thì xem dễ hiểu hơn nghe." |
| 7 | Khôi | "Đây là bản build trên nhánh dev…" | Quay lại slide, bấm → |
| 8 | Khôi | "…điện thoại của Khôi chính là server." | "Vậy bạn ở xa vào phòng bằng cách nào?" |
| 9 | Khôi | "Các máy gặp nhau qua hai dịch vụ đám mây…" | "Ai lấp chỗ trống?" |
| 10 | Khôi | "Là bot." | "Huy sẽ cho thấy chuyện gì xảy ra khi có sự cố." |
| 11 | Huy | "Cảm ơn Khôi." | "Hưng sẽ trình bày các màn hình khi cầm trên tay." |
| 12 | Hưng | "Cảm ơn Huy." | "…đủ rõ để người khác nghiệm thu, hoặc bác bỏ, chưa?" |
| 13 | Hưng | "Đó là việc của tài liệu đặc tả." | "Hôm nay thực sự chạy được bao nhiêu?" |
| 14 | Hưng | "21 trên 29 tính năng bắt buộc…" | "Giờ quay lại với Minh…" |
| 15 | Hưng | "Nhớ lại Minh…" | "…mỗi phát bắn là một bước đi." |
| 16 | Hưng | "Cảm ơn cô và các bạn đã lắng nghe." | Mời đặt câu hỏi |

## Kịch bản demo (slide 7, 3:00)

Khôi điều khiển **máy A**, máy đang chiếu lên màn hình. Huy cầm **máy B**.

| Thời điểm | Làm gì |
| --- | --- |
| 0:00–0:20 | Máy A: LAN → Host |
| 0:20–0:45 | Máy B: thấy phòng → Join |
| 0:45–1:00 | Máy A: thêm 2 bot, chọn Quick Match ngắn → Start |
| 1:00–2:00 | Chơi: bắn để thấy tàu lùi, dash, nhặt vật phẩm, chỉ vào kill feed, hồi sinh |
| 2:00–2:30 | Màn hình kết quả → Rematch |
| 2:30–3:00 | Chỉ làm khi có Internet: tạo phòng Online, cho xem mã |

**Nếu có lỗi:**

- Máy B không thấy phòng sau 20 giây: chơi tiếp một mình trên máy A với bot.
- App hoặc máy chiếu hỏng: bấm **End** rồi **→** để sang slide **B0** (video dự phòng).

## Cần thử trên bản build trước buổi thuyết trình

- [ ] LAN chạy được qua hotspot điện thoại, vì Wi-Fi của trường thường chặn các máy thấy nhau.
- [ ] Đổi được thời lượng trận ngay trong phòng LAN.
- [ ] Thêm được bot trong phòng LAN.
- [ ] Hai máy đã sạc đầy, đã tắt thông báo, chiếu màn hình được.
- [ ] Ghi sẵn video `assets/demo-fallback.mp4`, dưới 15 MB. Khi chưa có video, slide B0 hiện ô TODO và 3 ảnh chụp màn hình.
