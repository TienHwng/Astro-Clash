# Máy test và API level Android

> Kết quả việc COL-06 (máy test) và COL-10 (Minimum và Target API Level) trong `task-split.md`, dùng cho mục 3.4 của A01 và NFR-08. Người làm: Huy, Hưng phụ. Bắt đầu ngày 2026-11-03.
> Bạn cho mượn máy chỉ ghi bằng chữ cái (A, B, C); không đưa tên thật vào A01.

## Máy test (COL-06)

| ID | Chủ máy | Model | Hệ điều hành | Chip | RAM | Màn hình | Đại diện cho |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-01 | Hưng | Apple iPhone 17 (2025) | iOS 26 (bản đi kèm máy) | Apple A19, 3 nm, CPU 6 nhân, GPU 5 nhân | 8 GB | OLED 6.3", 2622 × 1206, ProMotion tới 120 Hz | iOS, cao cấp |
| DEV-02 | Bạn A | Samsung Galaxy S23+ (2023) | Xuất xưởng với Android 13; One UI 8 (Android 16) đã về dòng S23. Phiên bản chính xác `TODO(team)` | Snapdragon 8 Gen 2 for Galaxy, 4 nm, CPU 8 nhân, GPU Adreno 740 | 8 GB | Dynamic AMOLED 2X 6.6", 2340 × 1080, 48–120 Hz | Android, cao cấp |
| DEV-03 | Bạn B | `TODO(team)` | Android `TODO(team)` | | | | Android |
| DEV-04 | Bạn C | `TODO(team)` | iOS `TODO(team)` | | | | iOS |
| DEV-05 | Emulator (Android Studio) | Android Virtual Device (cấu hình đề xuất) | Android 8.0 (API 26) | image x86_64 | 2 GB | 1920 × 1080 | Bản Android thấp nhất game hỗ trợ (O-9, NFR-08) |

Nguồn cho DEV-01: [AppleInsider, 2025-09-09](https://appleinsider.com/articles/25/09/09/apples-base-iphone-17-grows-up-with-a-better-screen-improved-cameras), [Engadget](https://www.engadget.com/mobile/smartphones/the-iphone-17-boasts-a-larger-display-with-promotion-support-and-a-120hz-refresh-rate-173429663.html). Cho DEV-02: [Tom's Guide](https://www.tomsguide.com/news/samsung-galaxy-s23-plus-specs), [GSMArena](https://m.gsmarena.com/_galaxy_s23+-12083.php), [Notebookcheck về One UI 8](https://www.notebookcheck.net/Samsung-Galaxy-S23-including-the-S23-FE-gets-the-One-UI-8-update.1127288.0.html). Trước khi đo, xem đúng phiên bản hệ điều hành trên từng máy (iPhone: Cài đặt > Cài đặt chung > Giới thiệu; Samsung: Cài đặt > Thông tin điện thoại > Thông tin phần mềm), vì nó đổi theo bản cập nhật.

Cần kiểm tra khi đã biết model của DEV-02–DEV-04:

- NFR-01 đo "trên một máy Android tầm trung (RAM 4 GB)". DEV-02 là máy cao cấp (8 GB), nên DEV-03 nên thuộc nhóm này; nếu nó cũng cao cấp thì thêm emulator hoặc mượn một máy 4 GB, và ghi rõ trong mục 3.4.
- DEV-05 chỉ chứng minh game cài và mở được trên API 26. Emulator không nói được gì về FPS hay pin, nên COL-09 chỉ đo trên DEV-01–DEV-04.
- iOS trên máy thật đang là Could trong outline (mục 2). Giờ có hai iPhone nên nhóm test được; có nâng mức ưu tiên hay không là một quyết định cần ghi vào `decisions.md`.

## Minimum và Target API Level (COL-10)

Kiểm tra trên máy của Hưng ngày 2026-11-03; Player Settings đã sửa trong Unity Editor ngày 2026-11-04.

| Mục | Giá trị | Ghi chú |
| --- | --- | --- |
| Unity Editor | 6000.3.26f1 | |
| Android SDK platform cài kèm Unity | android-34, 35, 36, 37.0 | Thư mục `PlaybackEngines/AndroidPlayer/SDK/platforms` của Editor |
| Android build-tools | 36.0.0 | |
| Minimum API Level cần đặt | 26 (Android 8.0) | Quyết định O-9 |
| Target API Level cần đặt | 36 (Android 16) | Google Play bắt buộc từ 31/08/2026 (NFR-08) |
| Minimum API Level trong Player Settings | 26 (`AndroidMinSdkVersion: 26`) | Đặt ngày 2026-11-04. Ngày 2026-11-03 bị đặt nhầm thành 36 (chỉ máy Android 16 cài được) |
| Target API Level trong Player Settings | 36 (`AndroidTargetSdkVersion: 36`) | Đặt ngày 2026-11-04. Ngày 2026-11-03 còn để "Automatic", trên máy này build ra API 37 |
| Build thử | Chưa làm | Khôi build và cài lên DEV-02, DEV-03 và DEV-05 |

Đã sửa trong Unity Editor (không sửa tay `ProjectSettings.asset`) ngày 2026-11-04: Edit > Project Settings > Player > Android > Other Settings > Identification:

- Minimum API Level: **Android 8.0 'Oreo' (API level 26)**.
- Target API Level: **Android 16.0 (API level 36)**, chọn đúng số chứ không để Automatic, để máy nào build cũng ra cùng một target dù cài SDK nào.

Còn lại trong lần build thử của Khôi: xem merged manifest của bản build `minSdkVersion 26`, `targetSdkVersion 36`.
