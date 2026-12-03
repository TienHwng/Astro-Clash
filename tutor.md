Bước 1: Kiểm tra các hàm đã tạo
Trong Dashboard, vào Database > Functions (hoặc chạy lệnh sau trong SQL Editor):


select routine_name from information_schema.routines
where routine_schema = 'public' order by routine_name;
Phải thấy delete_my_account, get_leaderboard, submit_match_result.

Bước 2: Bật đăng nhập ẩn danh
Vào Authentication > Sign In / Providers và bật Anonymous sign-ins. Đây là bước bắt buộc cho API-01. Nếu bạn không thấy mục này, báo mình tên màn hình bạn đang thấy.

Bước 3: Kiểm tra bảo mật
Trong Table Editor, mở từng bảng profiles, matches, match_participants, ship_skins và xem mục RLS đã bật (Enabled) chưa. Nếu một bảng chưa bật, báo mình tên bảng.

Bước 4: Kiểm tra API bằng khoá của bạn
Lấy publishable key trong Project Settings > API Keys, rồi chạy trong terminal (thay <KEY> bằng khoá của bạn, không gửi khoá cho mình):


curl -s "https://funrbpdyktbybgymrsrz.supabase.co/rest/v1/ship_skins?select=id,name" -H "apikey: <KEY>"
Kết quả đúng là 6 skin, từ Red đến Grey. Sau đó chạy:


curl -s "https://funrbpdyktbybgymrsrz.supabase.co/auth/v1/settings" -H "apikey: <KEY>"
Tìm "anonymous_users":true trong kết quả. Nếu là false, bước 2 chưa xong.

Sau khi xong
Báo mình hai kết quả: danh sách hàm ở bước 1 và phản hồi ở bước 4 (có thể bỏ khoá ra, chỉ cần id, name và anonymous_users). Khi đó mình sẽ viết tiếp:

File cấu hình mẫu backend/config/backend.example.json và cách đặt file thật ngoài git.
Lớp Backend trong Unity, gọi API-01 (đăng nhập ẩn danh), API-03 (lưu hồ sơ) và API-04 (gửi kết quả trận).