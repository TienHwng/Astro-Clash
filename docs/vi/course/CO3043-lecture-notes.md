# CO3043 Mobile App Development — Ghi chú bài giảng

> Tóm tắt Chapter 1 và Chapter 2 của môn (giảng viên Phan Trần Minh Khuê), đã đối chiếu với file PDF slide ngày 2026-10-30, gồm cả những slide chỉ có hình. Đây là **môn được chấm**.
> Dùng file này để viết A01 đúng ngôn ngữ và khung lý thuyết mà giảng viên dạy. Bản PDF gốc nằm ngoài repo (project files `course/app-dev/`).

## Chapter 1 — Giới thiệu phát triển ứng dụng mobile

**Mục tiêu chương:** phạm vi của phát triển mobile, các ví dụ dùng thực tế, native và cross-platform, kiến trúc 3 lớp, vòng đời sản phẩm theo MVP.

**Vì sao mobile là nền tảng then chốt:** thiết bị cá nhân, luôn bật; phần cứng phong phú (GPS, camera, cảm biến) mở ra dịch vụ mới; mobile là kênh chính để tiếp cận khách hàng (App Store và Google Play từ 2008).

**Mobile app, web app và website** (bảng trong slide, nguồn designli.co):

| | Mobile app | Web app | Website |
| --- | --- | --- | --- |
| Truy cập | Cài từ App Store / Google Play | Chạy trong trình duyệt | Chạy trong trình duyệt |
| Tính năng thiết bị | Dùng đầy đủ (camera, GPS, cảm biến chuyển động) | Hạn chế | Chủ yếu nội dung tĩnh |
| Internet | Chạy được offline | Cần mạng, một phần nội dung được cache | Bắt buộc |
| Trải nghiệm | Làm riêng cho OS, tải nhanh, có cử chỉ | Giống app, đăng nhập để dùng | Thông tin và hình ảnh thương hiệu |
| Phù hợp cho | App tiêu dùng, tương tác hoặc dựa trên vị trí | SaaS, công cụ làm việc, dashboard | Marketing, blog, nội dung SEO |

**Đặc điểm của app mobile** (dùng làm căn cứ cho NFR và thiết kế):
- **Phiên dùng ngắn, mục đích tập trung:** tương tác thường xuyên nhưng ngắn; app nên giải quyết một vấn đề rõ ràng hoặc một nhóm tính năng gắn chặt với nhau.
- **Phản hồi tức thì:** luôn có phản hồi trực quan (loading indicator) thay vì đứng hình.
- **Mạng không ổn định:** 3G/4G/5G có thể chập chờn hoặc bị giới hạn dung lượng; cần tối ưu payload, cache, tải nhanh.
- **Giới hạn pin và tài nguyên:** quản lý CPU, RAM, GPS, cảm biến để tránh nóng máy và hao pin.

**Native và cross-platform:** Android (hệ sinh thái mở, nhiều thiết bị, Kotlin/Java, Google Play), iOS (hệ sinh thái đóng, Apple kiểm soát cả phần cứng lẫn phần mềm, Swift/Objective-C, App Store). Cross-platform là một codebase cho cả hai: Flutter (Google, Dart), React Native (Meta, JavaScript/TypeScript), Kotlin Multiplatform (chia sẻ business logic). Một slide so sánh Ionic, React Native, Xamarin và Flutter theo ngôn ngữ, hiệu năng, UI, cộng đồng, nền tảng hỗ trợ và mức tái sử dụng code. Astro Clash dùng Unity, một engine cross-platform không có trong slide; A01 phải lý giải lựa chọn này theo cùng kiểu tiêu chí.

**Kiến trúc 3 lớp (Three-Layer Architecture):** tách trách nhiệm để từng lớp dễ bảo trì và kiểm thử. Sơ đồ trong slide là ví dụ three-tier chung (Presentation tier → Business tier → Data tier → cơ sở dữ liệu).
- **Presentation (UI):** màn hình và component (Jetpack Compose/XML, SwiftUI, component React Native).
- **Business Logic (Domain):** xác thực và phân quyền, validate form, quản lý state của ứng dụng.
- **Data:** lưu cục bộ (SQLite, Room, Realm) và nguồn từ xa (REST API, GraphQL, Firebase, PostgreSQL).

**Chiến lược sản phẩm và MVP:** nhắm đúng người dùng và nỗi đau; xác thực giả thuyết trước khi đầu tư lớn. MVP là phiên bản nhỏ nhất có đủ tính năng lõi để người dùng đầu tiên góp ý. Vòng đời: Idea → Prototype → MVP → User feedback → Improvement và refinement → Production release.

**Tài liệu thêm được liệt kê:** video về cách game miễn phí được thiết kế để kiếm tiền (hữu ích cho trụ Business Goals của một game), báo cáo GSMA Mobile Economy và báo cáo Digital 2025 (nguồn số liệu thị trường cho 1.1).

## Chapter 2 — Quy trình thiết kế ứng dụng mobile

**Ba trụ cột đánh giá chất lượng app:** User Experience (dễ dùng, UI trực quan, hiệu năng ổn định, có giá trị thật); Security & Privacy (bảo vệ dữ liệu, quyền minh bạch, tuân thủ quyền riêng tư); Business Goals (tầm nhìn sản phẩm, chiến lược marketing, kế hoạch tài chính bền vững). Yếu một trụ là kéo cả sản phẩm xuống: UI đẹp mà lộ dữ liệu thì vẫn thất bại.

**Vòng đời phát triển sản phẩm** (một vòng lặp): Concept và design → Development → Production và launch → Service và support → Retirement. Thiết kế không dừng ở lúc ra mắt; mỗi lần đề xuất tính năng mới lại quay về đầu vòng.

**Khởi tạo ý tưởng** (mọi câu trả lời phải cụ thể, kiểm chứng được, không phải "chúng tôi muốn giúp mọi người"):
- Problem statement, target users, app category (Social, Utility, On-Demand, E-commerce, FinTech...), USP.
- Ví dụ mẫu FreshCart: "Người trẻ đi làm ở đô thị không có thời gian đi chợ, app hiện có giao mất hơn 2 giờ" → USP "giao dưới 30 phút, trễ thì hoàn phí giao".
- **Các vùng USP** (sơ đồ Venn giữa điều thương hiệu mình làm tốt, điều người dùng muốn, điều đối thủ làm tốt):
  - **Winning zone:** mình làm tốt, người dùng muốn, đối thủ chưa theo kịp. Cần mở rộng; đây chính là USP.
  - **Losing zone:** người dùng muốn và đối thủ làm tốt hơn mình.
  - **Risky:** cả ba giao nhau; chiến trường cạnh tranh, thắng nhờ cảm xúc, đổi mới hoặc thực thi tốt.
  - **Who cares:** mình và đối thủ tranh nhau thứ người dùng không quan tâm.

**Nghiên cứu người dùng và thị trường:** khảo sát và phỏng vấn (định lượng + định tính); đối thủ trực tiếp và gián tiếp (với FreshCart, đối thủ gián tiếp là đi bộ ra tiệm đầu ngõ); SWOT. Ví dụ mẫu dùng khảo sát n = 150 và 10 phỏng vấn, biến một insight (tốc độ là nỗi đau lớn nhất) thành USP.

**SWOT:** Strengths và Weaknesses là yếu tố bên trong (tính năng, hiệu năng, thương hiệu / hao pin, onboarding phức tạp, UI kém); Opportunities và Threats là yếu tố bên ngoài (công nghệ mới như AI/5G, nhóm người dùng chưa khai thác / đối thủ mới, chính sách store khắt khe). Ví dụ mẫu kết thúc bằng một nước đi chiến lược: dùng điểm mạnh để nắm cơ hội trước khi mối đe doạ tới.

**Ưu tiên tính năng — ma trận Impact/Effort:** Quick wins (tác động cao, công sức thấp: làm trước), Major projects (cao/cao: lên lịch sau), Fill-ins (thấp/thấp: chỉ làm nếu dư thời gian), Thankless tasks (tác động thấp, công sức cao: tránh). Nguyên tắc: làm xong hết Quick Wins rồi mới đụng tới Major Projects. Slide liệt kê từng tính năng kèm mức Impact và Effort.

**MVP và user story:** định nghĩa tính năng lõi không thể thiếu, bỏ phần còn lại khỏi lần ra mắt đầu (FreshCart v1 chỉ có Login, Browse, Cart, Checkout, Track). Mẫu user story: *As a [loại người dùng], I want [hành động/mục tiêu], so that [lợi ích].* Mẫu này không bao giờ đổi.

**User flow:** đường đi tuần tự của người dùng để hoàn thành một việc. Mỗi mũi tên là một chỗ người dùng có thể bối rối hoặc bỏ đi, và đó là điều usability testing kiểm tra.

**Wireframe, Mockup, Prototype:**
- Wireframe (lo-fi): cấu trúc, bố cục, thứ bậc nội dung; không màu, không font.
- Mockup (hi-fi): hình tĩnh với màu, chữ, icon, thương hiệu thật; bấm vào không có gì xảy ra.
- Prototype: mô phỏng luồng tương tác, bấm được, nhưng chưa có backend thật.
- Cùng một màn hình, ba mục đích: cấu trúc → giao diện → cảm giác.

**Wireframe lo-fi và hi-fi:** lo-fi (giấy hoặc khung đơn giản) để thử nhanh, rẻ logic bố cục; hi-fi (lưới và tỉ lệ chính xác) để bàn giao và thống nhất với các bên. Ví dụ mẫu so sánh ba bố cục checkout lo-fi trong 15 phút thay vì ba ngày làm hi-fi, rồi chỉ dựng bản thắng trên Figma.

**User persona:** người dùng bán hư cấu dựa trên nghiên cứu thật. Nhân khẩu học; mục tiêu và động lực; nỗi đau; hành vi dùng mobile (iOS/Android, thời gian dùng, bối cảnh như đang di chuyển hay ở trong nhà). Ví dụ mẫu có tên, tuổi, câu mô tả ngắn, và mọi quyết định thiết kế được thử bằng câu "cô ấy dùng một tay trên tàu đang chạy có được không?".

**Information Architecture:** cấu trúc phân cấp (tab → danh sách → chi tiết); bottom navigation 3–5 mục cho màn hình chính; navigation drawer cho tiện ích phụ; modal sheet cho việc tạm thời; search/filter cho app nhiều nội dung; thao tác quan trọng luôn hiện (icon giỏ hàng ở mọi màn hình).

**Design system và UI kit:** design token (bảng màu có mã hex, thang chữ cố định như 24/16/12 sp, spacing theo lưới 8pt); thư viện component (nút, ô nhập, modal, chip, bottom sheet); tuân theo Material Design (FAB, elevation, ripple) hoặc Human Interface Guidelines (tab bar, thanh điều hướng trong mờ, độ sâu phẳng).

**Accessibility:**
- Touch target tối thiểu 48 × 48 dp (Android) / 44 × 44 pt (iOS).
- Tương phản chữ tối thiểu 4,5:1 (WCAG AA).
- Hỗ trợ phóng chữ hệ thống mà không vỡ bố cục.
- Nhãn cho TalkBack / VoiceOver mô tả hành động, không chỉ ghi "button".
- Ví dụ mẫu có so sánh trước/sau kèm số đo (tỉ lệ bấm nhầm 22% → 3%).

**Micro-interaction:** Trigger → Rules → Feedback (hình, rung) → Loops & Modes. Mục đích: dẫn dắt người dùng, xác nhận thao tác, giảm mệt mỏi. Dưới ~400 ms: đủ nhanh để thấy tức thì, đủ chậm để nhận ra.

**Usability testing:** thử prototype trước khi viết code thật. Có người điều phối (quan sát và hỏi "bạn nghĩ chỗ này sẽ làm gì?"; định tính) và không người điều phối (Maze, Useberry; định lượng: tỉ lệ hoàn thành, thời gian làm, heatmap, tỉ lệ bấm nhầm). Ví dụ mẫu: 8 người thử trực tiếp và 40 người thử từ xa, 82% hoàn thành, trung bình 54 giây, 18% bấm nhầm tập trung ở hai icon và hai icon đó được thiết kế lại trước khi code.

**Heuristic evaluation (10 nguyên tắc Nielsen, áp dụng cho mobile):** hiển thị trạng thái hệ thống (thanh tiến trình, skeleton loader); nhất quán và chuẩn mực (nút Back và thao tác chính luôn ở cùng chỗ); ngăn và phục hồi lỗi (xác nhận thao tác phá huỷ); linh hoạt và hiệu quả (cử chỉ cho người dùng quen). Mỗi nguyên tắc được đánh đạt hay không đạt, và mỗi chỗ không đạt thành một ticket cho sprint thiết kế sau.

**Bàn giao thiết kế cho lập trình:** spec sheet (padding, margin, cỡ chữ, màu theo dp); asset xuất dạng vector và nhiều mật độ (@1x/@2x/@3x, mdpi/hdpi/xhdpi); trạng thái component (Default, Hover/Pressed, Disabled, Error, Empty); tài liệu thiết kế (flowchart, edge case, xử lý offline, ví dụ "mất mạng giữa lúc checkout thì hiện banner thử lại và giữ nguyên giỏ hàng").

**Tài liệu thêm được liệt kê:** video về quy trình Design Thinking và OpenUP (một quy trình phát triển lặp gọn nhẹ).

## Áp dụng cho A01 của Astro Clash

| Kiến thức bài giảng | Dùng ở tiêu chí |
| --- | --- |
| Problem statement, persona, khảo sát và phỏng vấn, phân tích đối thủ, SWOT, các vùng USP, báo cáo thị trường | 1.1 |
| User story, phạm vi MVP, ma trận Impact/Effort (bản thân MoSCoW không có trong chương 1–2) | 1.2 |
| Đặc điểm mobile (mạng, pin, phiên ngắn, phản hồi tức thì), trụ Security & Privacy | 1.3 |
| Kiến trúc 3 lớp, so sánh native và cross-platform (để lý giải chọn Unity) | 1.4 |
| Data layer (local + remote) | 1.5 |
| User flow, lo-fi/hi-fi, wireframe/mockup/prototype, IA, design token, accessibility, micro-interaction, trạng thái component, usability testing, heuristic evaluation | 1.6 |
| Tài liệu bàn giao, thuật ngữ nhất quán, liên kết giữa các phần | 1.7 |
| Trụ Business Goals, video về kiếm tiền từ game miễn phí | 1.1 (tầm nhìn sản phẩm) |

## Cần xác minh (các chương chưa tóm tắt)

> Phía trên mới tóm tắt chương 1 và 2. Rubric đòi một số thứ mà hai chương này không dạy. Agent: không tự bịa khung lý thuyết của giảng viên cho các chủ đề dưới đây; hỏi người dùng slide, rồi tóm tắt vào đây.

| Chủ đề cần | Cho tiêu chí | Cần gì từ môn học |
| --- | --- | --- |
| Use case diagram, đặc tả use case và acceptance criteria | 1.2, 2.1, 2.5 | Mẫu use case giảng viên dùng; định dạng acceptance criteria (ví dụ Given/When/Then) |
| Ưu tiên theo MoSCoW | 1.2 | Giảng viên có muốn dùng MoSCoW song song với ma trận Impact/Effort dạy ở chương 2 không |
| Kiến trúc trong app (MVVM, MVI, Clean) và quản lý state | 1.4, 2.2 | Dạy những pattern nào, game engine khớp vào ra sao |
| Sơ đồ sequence và component | 1.4 | Ký hiệu và mức chi tiết mong đợi |
| Tầng dữ liệu, ERD, lưu trữ local, offline-first, cache | 1.5, 2.4 | Cách lưu local, đồng bộ và xử lý xung đột được khuyến nghị |
| Thiết kế REST API, mã lỗi, xác thực | 1.5, 2.4, 2.6 | Định dạng API contract, cách xử lý token |
| Bảo mật, quyền riêng tư và permission | 1.3, 2.6 | Thời điểm xin quyền, lưu trữ an toàn, xử lý secret |
| Hiệu năng, pin và ràng buộc mạng | 1.3, 2.6 | Chỉ số và cách đo trên thiết bị thật |
| Kiểm thử (unit, UI, test case thủ công, báo cáo test) | 2.5 | Công cụ và định dạng báo cáo mong đợi |
| Build, phát hành, triển khai (APK, ký app, CI) | 2.7 | "Bản build cài được" phải gồm những gì |
| Ma trận truy vết | 1.7 | Các cột mong đợi |
