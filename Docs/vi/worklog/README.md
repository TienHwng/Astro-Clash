# Nhật ký công việc của nhóm

> Nhật ký tiến độ dùng chung để AI agent của mỗi thành viên biết người khác đã làm gì và công việc đang đi về đâu.
> Mỗi mục là một file riêng, commit và push cùng phần việc nó mô tả. Mỗi mục một file nên các mục từ nhiều nhánh không bao giờ conflict khi merge.
> Khi Claude Code khởi động, `.claude/hooks/session-start.sh` tự đưa các mục mới nhất trên mọi nhánh đã push cho agent đọc.
> Đây là bản dịch để người đọc; các mục nhật ký thật nằm ở `Docs/worklog/` và viết bằng tiếng Anh.

## Chỉ ghi việc lớn

Nhật ký thể hiện luồng công việc của dự án, không phải từng lần sửa. Viết một mục khi có một trong các việc sau:

- Hoàn thành một tính năng, hoặc một phần trọn vẹn của tính năng, hoặc nó đạt mức dùng được (ví dụ: trạng thái Evade của bot, đăng nhập backend, sudden death của Classic).
- Một quyết định thiết kế hoặc kiến trúc làm thay đổi cách người khác làm việc (cấu trúc thư mục mới, luồng mạng mới, đổi luật). Ghi thêm vào `decisions.md`.
- Soạn xong hoặc viết lại một chương A01/A02 hay một tài liệu lớn.
- Merge một nhánh lớn, hoặc bàn giao việc cho thành viên khác.
- Dừng việc vì một vướng mắc mà người khác cần biết.
- Đổi hướng: bỏ một kế hoạch, một mục Must thành Should, chia lại task.

**Không** ghi cho: sửa lỗi chính tả hay định dạng, sửa bug nhỏ, đổi tên, chỉnh một con số, trả lời câu hỏi, đọc code mà không ra kết quả. Những việc đó để trong commit message.

Khi phân vân: nếu không biết điều này thì đồng đội bắt đầu làm vào ngày mai có bị bất ngờ hoặc bị kẹt không? Nếu không thì bỏ qua.

## Tên file

`YYYY-MM-DD-<thành-viên>-<chủ-đề>.md`, viết thường, nối từ bằng `-`. Ví dụ: `2026-10-29-hwng-agent-docs.md`.

## Mẫu

Giữ mỗi mục dưới khoảng 25 dòng. Viết bằng tiếng Anh để mọi agent đọc cùng một nội dung. Mẫu đầy đủ ở `Docs/worklog/README.md`, gồm các phần: tiêu đề, Date, Member, Branch, Status (done | in progress | blocked), What Changed, Decisions, Next, AI Use.

## Quy tắc

- Viết mục nhật ký trong cùng commit với phần việc, hoặc ngay sau đó, và push nhánh lên. Agent trên máy khác chỉ thấy những gì đã push.
- Không sửa mục của thành viên khác. Nếu có thay đổi, viết mục mới và nhắc tới tên file cũ.
- Trong Claude Code, chạy `/handoff` để agent tự viết mục từ phiên làm việc.
