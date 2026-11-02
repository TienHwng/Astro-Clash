# CO3045 Game Programming — Kiến thức tham khảo (KHÔNG phải tiêu chí chấm)

> **Đọc kỹ:** Astro Clash chỉ nộp cho môn **CO3043 Mobile App** (xem `AGENTS.md` và `PROJECT_BRIEF.md`). File này tóm tắt tài liệu môn Game Programming (cùng giảng viên) chỉ để **lồng kiến thức game vào A01/A02 cho ấn tượng**. Không dùng rubric hay cấu trúc GDD của môn đó làm khung cho bài nộp CO3043.
> Đã đối chiếu ngày 2026-10-31 với: trang BK-LMS "Proposal and Grading Rubric" (sửa lần cuối 2026-10-07), template Game Design Document, slide Chapter 1 "Introduction" và slide Chapter 1* "Game Design Document and How to Implement the Game". Bản PDF gốc nằm ngoài repo (project files `course/game-dev/`).

## Tổng quan môn Game

**Điểm môn:** thi cuối kỳ 40% (trắc nghiệm và tự luận, 60 phút) + bài tập lớn 60%. Không có kiểm tra giữa kỳ hay thực hành tính điểm.

**Chuẩn đầu ra:**
- L.O.1: áp dụng kiến thức cơ bản, toán và vật lý vào lập trình game.
- L.O.2: làm một game có AI và chế độ chơi qua mạng.
- L.O.3: làm một game 3D.

**Ràng buộc của đồ án** (còn lại tự do): có xử lý vật lý, có module AI, có networking, dùng game engine hiện đại.

**Sách:** giáo trình Sanjay Madhav, *Game Programming Algorithms and Techniques* (2014). Tham khảo: Al Sweigart, *Making Games with Python & Pygame*; Mat Buckland, *Programming Game AI By Example*; Paul V. Craven, *Program Arcade Games With Python and Pygame*; Michael Sellers, *Thiết kế game nâng cao* (bản dịch, 2024).

Astro Clash đã có vật lý (recoil, đạn nảy), module AI (bot chạy trên host), networking (Netcode, LAN, Relay) và Unity 6. Game là 2D nên không đáp ứng L.O.3.

## Rubric đồ án CO3045 (chỉ để tham khảo)

> Ghi lại để nhóm biết giảng viên coi trọng gì ở một game. Astro Clash **không** phải đồ án CO3045 của nhóm (quyết định 2026-10-31 trong `docs/en/decisions.md`), nên không mục nào ở đây là yêu cầu của repo này.

- Điểm đồ án = **60% A01 (Game Design Document)** + **40% A02 (làm game)**; mỗi bài thang 100, quy về thang 10. A02 được nghiệm thu theo chính GDD của nhóm.
- Các mức chấm giống CO3043: Excellent 90–100%, Good 75–89%, Satisfactory 60–74%, Unsatisfactory 0–59%.

**A01 — Game Design Document (100 điểm)**, một GDD duy nhất từ ý tưởng tới kế hoạch sản xuất:

| # | Tiêu chí | Điểm | Excellent | Satisfactory | Unsatisfactory |
| --- | --- | --- | --- | --- | --- |
| 1.1 | Ý tưởng và tầm nhìn | 15 | High concept rõ; thể loại, nền tảng, người chơi mục tiêu, USP; game tham khảo có phân tích vì sao | Có ý tưởng và thể loại, người chơi mục tiêu hoặc USP mơ hồ | Ý tưởng mơ hồ; không rõ game dành cho ai |
| 1.2 | Gameplay lõi và cơ chế | 20 | Core loop có sơ đồ; luật, điều khiển, hành động người chơi, điều kiện thắng/thua rõ và kiểm chứng được | Có mô tả gameplay, core loop hoặc luật thiếu chi tiết | Chỉ có danh sách tính năng |
| 1.3 | Hệ thống game và cân bằng | 15 | Tiến trình, kinh tế/tài nguyên, đường cong độ khó; bảng cân bằng (máu, sát thương, tốc độ...) có công thức | Có mô tả hệ thống, thiếu số hoặc công thức | Không có hệ thống, không có số |
| 1.4 | Thiết kế màn chơi và nội dung | 15 | Bản đồ/phác thảo màn, nhịp độ, cơ chế được giới thiệu dần; danh sách nội dung (màn, kẻ địch, vật phẩm) | Có danh sách màn, không có phác thảo hay nhịp độ | Không mô tả màn chơi |
| 1.5 | Cốt truyện, nhân vật và thế giới | 10 | Bối cảnh, nhân vật, cốt truyện gắn với gameplay; xác định cách kể chuyện trong game | Cốt truyện tách rời gameplay | Thiếu hoặc mâu thuẫn |
| 1.6 | Định hướng hình ảnh, âm thanh và UI/UX | 10 | Mood board, style guide, bảng màu; mockup HUD/menu và luồng màn hình; danh sách hiệu ứng âm thanh và nhạc | Có hình tham khảo, thiếu mockup UI hoặc kế hoạch âm thanh | Không có định hướng hình ảnh hay âm thanh |
| 1.7 | Kế hoạch kỹ thuật và phạm vi sản xuất | 10 | Engine và lý do chọn; kiến trúc/thành phần chính; danh sách asset; phạm vi MVP rõ; mốc và phân vai | Phạm vi quá rộng hoặc thiếu phân vai | Không có kế hoạch kỹ thuật |
| 1.8 | Chất lượng và tính nhất quán của GDD | 5 | Cấu trúc rõ, thuật ngữ nhất quán, có hình minh hoạ, không mâu thuẫn | Có vài chỗ mâu thuẫn | Rời rạc, khó theo dõi |

**A02 — Làm game (100 điểm)**, nghiệm thu theo core loop, phạm vi MVP và kế hoạch kỹ thuật trong GDD:

| # | Tiêu chí | Điểm | Excellent | Satisfactory | Unsatisfactory |
| --- | --- | --- | --- | --- | --- |
| 2.1 | Bám GDD và đầy đủ | 20 | Core loop chơi trọn vẹn; làm đủ toàn bộ phạm vi MVP | Chơi được core loop, thiếu vài tính năng MVP | Không hoàn thành được một vòng chơi |
| 2.2 | Gameplay và cảm giác chơi | 20 | Điều khiển nhạy, phản hồi rõ (hiệu ứng, âm thanh, rung màn hình), mục tiêu rõ; người chơi muốn chơi tiếp | Điều khiển hoặc phản hồi còn cứng | Điều khiển khó chịu; người chơi không biết phải làm gì |
| 2.3 | Màn chơi và cân bằng | 10 | Đường cong độ khó hợp lý, có hướng dẫn/onboarding, nội dung như GDD, cân bằng qua playtest | Độ khó không đều | Quá dễ hoặc quá khó, rất ít nội dung |
| 2.4 | Hình ảnh, âm thanh và UI | 10 | Phong cách hình ảnh khớp GDD; có nhạc và hiệu ứng âm thanh; đủ HUD, menu, màn thắng/thua | Hình ảnh và UI cơ bản, âm thanh sơ sài | Thiếu UI cơ bản, không có âm thanh |
| 2.5 | Hiện thực kỹ thuật và chất lượng code | 15 | Kiến trúc rõ (component, state machine, quản lý scene); toán và vật lý đúng (vector, va chạm, chuyển động); code sạch; lịch sử Git đều | Code dồn vào vài script lớn | Code rối hoặc chép mà nhóm không hiểu; dồn commit vào cuối |
| 2.6 | Ổn định và hiệu năng | 10 | Không crash, không kẹt; FPS ổn định trên thiết bị mục tiêu | Lỗi nhỏ không chặn việc chơi | Crash hoặc lỗi phá game |
| 2.7 | Build và tài liệu | 5 | Build chạy được (PC/WebGL/mobile); README; ghi nguồn và giấy phép cho mọi asset bên ngoài | Thiếu hướng dẫn hoặc ghi nguồn asset | Không có build chạy được |
| 2.8 | Playtest, demo và vấn đáp | 10 | Báo cáo playtest với người ngoài nhóm và các thay đổi đã làm; demo trơn tru; mỗi thành viên giải thích phần mình làm | Chỉ playtest nội bộ; trả lời lúng túng | Không playtest; không giải thích được code |

**Quy định thêm:** change log so với GDD (thay đổi không giải thích bị trừ ở 2.1); gate: không có bản build chơi được theo README thì A02 tối đa 40/100; được dùng asset miễn phí hoặc có giấy phép nhưng phải ghi nguồn, asset mua hoặc tải về không tính là công sức của nhóm (vi phạm bản quyền bị xử lý gian lận); hệ số cá nhân ×0,8–1,2 theo đánh giá chéo, Git contribution và vấn đáp; dùng AI, **kể cả asset do AI tạo**, phải khai báo; nộp trễ đề xuất trừ 10%/ngày, tối đa 3 ngày; buổi playtest giữa kỳ không chấm điểm, nhóm mang prototype core loop cho cả lớp chơi thử.

## Template GDD (của môn)

Phần đầu: tên game, thể loại, game elements (người chơi làm gì cho vui), số người chơi. Thông số kỹ thuật: 2D hay 3D, góc camera, nền tảng, ngôn ngữ, thiết bị. Gameplay: một đoạn văn sinh động dùng tên cụ thể ("Lazarus Fighter có giáp dày hơn Apollo Fighter", không viết "enemy_1 nhiều máu hơn"), rồi dàn ý (mở app, tuỳ chọn, tóm tắt cốt truyện, chế độ chơi, game elements, màn chơi, điều khiển, thắng, thua, kết thúc, vì sao vui) và các tính năng chính. Design document (phần cơ chế): nguyên tắc thiết kế, định nghĩa gameplay (thắng, thua, chuyển màn, trọng tâm), game flowchart (menu → tóm tắt → gameplay → điều khiển → game over) có đánh số đối tượng, thuộc tính và hành động để tham chiếu từ phần cơ chế; định nghĩa người chơi (máu, vũ khí, hành động), thuộc tính người chơi (mỗi thay đổi đều có phản hồi), phần thưởng (power-up và vật phẩm nhặt); UI: gắn nút của thiết bị với hành động trong game và kiểm tra bố cục tệ nhất vẫn chơi được.

## Kiến thức nên thể hiện trong tài liệu

### Chapter 1 — Giới thiệu

**Lịch sử:** thập niên 1970 mạch logic arcade (Pong, Space Invaders) → 1980 CPU 8/16-bit và chip sprite (NES, SNES) → 1990 card đồ hoạ 3D, OpenGL, DirectX (Doom, Quake) → 2000 trở đi engine (Unity, Unreal, Godot) với ngôn ngữ bậc cao. Game thời đầu vật lộn với bộ nhớ nhỏ và phụ thuộc phần cứng; engine hiện đại trừu tượng hoá render, vật lý, âm thanh, đa luồng và build cho nhiều nền tảng.

**Xu hướng hiện đại:** Entity Component System thay cho kế thừa sâu; lõi C++ kết hợp script C#/Python; lập trình shader và GPU.

**Game loop:** Process Input (bàn phím, chuột, gamepad, chạm) → Update trạng thái game (vị trí, va chạm, AI, bộ đếm thời gian, thắng/thua) → Render (xoá và vẽ lại khung hình bằng double buffering). Cả ba bước phải nằm trong ngân sách mỗi khung hình: 30 FPS tối thiểu = 33,3 ms, 60 FPS (chuẩn 2D) = 16,6 ms, ~120 FPS (mượt) = 8 ms, 144 FPS (esports) = 6,9 ms. Dùng **deltaTime** = thời điểm hiện tại − thời điểm trước, để tốc độ không phụ thuộc FPS.

**Sprite:** sprite là ảnh 2D đại diện cho một đối tượng (nhân vật, vật phẩm, viên đạn), gồm ảnh và hình chữ nhật bao. Sprite sheet gom các khung hình động thành lưới để giảm số lần đọc đĩa và đổi texture.

**Va chạm:** AABB (hai hộp không xoay chỉ chạm khi chồng nhau trên cả hai trục: `Amin.x ≤ Bmax.x ∧ Amax.x ≥ Bmin.x ∧ Amin.y ≤ Bmax.y ∧ Amax.y ≥ Bmin.y`); hộp xoay được kiểm tra bằng cách chiếu lên các trục phân tách (sơ đồ trong slide); va chạm hình tròn so khoảng cách hai tâm với tổng bán kính; pixel-perfect dùng mask, chính xác nhưng tốn kém.

**Pygame:** framework ví dụ của chương (Sprite có `image` và `rect`, Group với `update()`/`draw()`, Clock để giới hạn FPS, `groupcollide`, mixer). Astro Clash dùng Unity nên chỉ mang theo khái niệm.

### Chapter 1* — GDD và cách hiện thực game

**Mục đích GDD:** một nguồn tham chiếu chung giúp thiết kế, code, hình ảnh và âm thanh cùng hướng, giảm mơ hồ, hỗ trợ ước lượng phạm vi, ưu tiên và tiêu chí kiểm thử. Ví dụ: "Hạ địch: +10 điểm, rung màn hình, rơi xu" cho lập trình viên, hoạ sĩ và người làm âm thanh biết phải làm gì. Bốn trụ: high concept (thể loại, nền tảng, người chơi mục tiêu, USP); core loop, luật, điều khiển, tiến trình, cân bằng; thế giới, cốt truyện, nhân vật, màn chơi, nội dung; hình ảnh/âm thanh, yêu cầu kỹ thuật, phạm vi, kế hoạch kiểm thử.

**Từ thiết kế sang code:** danh từ → entity, component, asset, dữ liệu; động từ → hành vi, sự kiện, thuật toán, state machine; tham số → cấu hình chỉnh được, tách khỏi logic (ScriptableObject); ràng buộc → ngân sách CPU/GPU, bộ nhớ, mạng, thiết bị. Ví dụ: "người chơi nhặt xu" → prefab Coin có collider, `OnTriggerEnter2D`, trường `coinValue`, tối đa 100 xu trên màn hình.

**Tài liệu sống:** mỗi phần có người phụ trách và ngày cập nhật; ghi lý do, ảnh hưởng và quyết định của mỗi thay đổi quan trọng; liên kết backlog, mockup, build và Definition of Done thay vì chép lại. Ví dụ: playtest cho thấy double jump bị trễ, jump buffer tăng lên 0,15 s, và phần Movement có thêm một mục ghi ngày.

**2D:** camera orthographic (vật ở xa không nhỏ đi); mặt phẳng X-Y, trục Z chỉ để sắp thứ tự vẽ hoặc tạo 2.5D; tính đến độ phân giải, tỉ lệ màn hình và mật độ điểm ảnh. Sorting Layer theo vai trò (Background, World, Character, FX, UI) cùng Order in Layer (ví dụ 0 / 10 / 20 / 30 / 100); parallax tạo chiều sâu. Rigidbody2D lo chuyển động, Collider2D lo hình dạng (Box, Circle, Capsule, Polygon, Edge); trigger phát hiện chồng lấn mà không phản ứng vật lý; phát hiện va chạm tìm điểm chạm, xử lý va chạm sửa vận tốc và vị trí; dùng fixed timestep và layer mask. Hoạt hình: frame-by-frame bằng sprite sheet (hợp pixel art, tốn bộ nhớ texture hơn) hoặc skeletal (mượt, tái sử dụng được, cần rigging); Animator state machine quản lý chuyển trạng thái Idle/Run/Attack. Tối ưu: Sprite Atlas (50 icon → khoảng một draw call), nén texture theo GPU, kiểm soát overdraw và số material, **object pooling** cho đạn và hạt hiệu ứng.

**3D (L.O.3, Astro Clash không dùng):** Transform, vector và ma trận 4×4; không gian local, world, view, clip; render pipeline (vertex shader → rasterization → fragment shader → depth test và blending); collider và raycast với layer mask, **dùng truy vấn không cấp phát bộ nhớ khi có nhiều lần kiểm tra mỗi khung hình**; rigging, skinning, blend tree, IK; ngân sách ánh sáng baked và realtime, post-processing; occlusion culling và LOD; profile trước khi tối ưu.

**Mockup và demo:** mỗi prototype kiểm một giả thuyết rõ ràng bằng asset rẻ; vẽ storyboard giấy trước khi mở editor. Greybox kiểm tỉ lệ, đường đi, tầm nhìn và nhịp độ bằng các khối có đặt tên. **Vertical slice** là một phần nhỏ đạt chất lượng gần hoàn chỉnh trên cả gameplay, hình, âm thanh, UI và code, dùng để chứng minh quy trình sản xuất và ước lượng chi phí còn lại; khác với prototype thô. Hình thức demo tuỳ khán giả: WebGL trên itch.io để nhiều người thử, bản native để đo hiệu năng thật; kèm hướng dẫn điều khiển, phạm vi, phiên bản và kênh góp ý. **Playtest quan sát hành vi trước khi hỏi ý kiến:** giao việc thực tế mà không chỉ cách làm, ghi lại chỗ dừng, lỗi, đường đi và thời gian, hỏi câu trung lập ("bạn nghĩ tiếp theo sẽ xảy ra gì?"), xếp ưu tiên lỗi theo mức ảnh hưởng và tần suất, rồi cập nhật GDD và backlog.

**Tổng kết:** viết tài liệu, hiện thực và kiểm chứng chạy thành một vòng lặp.

## Lồng kiến thức game vào CO3043

**Nguyên tắc:**
- Rubric CO3043 quyết định cấu trúc, thứ tự chương và thuật ngữ của mọi tài liệu và báo cáo. Trước hết đáp ứng đầy đủ từng tiêu chí CO3043; sau đó mới thêm kiến thức game làm chiều sâu bên trong phần của tiêu chí đó.
- Không thêm chương chỉ có trong GDD (cốt truyện, nhân vật, thiết kế màn) và không trích số tiêu chí của CO3045. Nội dung game đặt vào chỗ CO3043 đã có sẵn: luật chơi vào use case và acceptance criteria, số cân bằng vào acceptance criteria và NFR, game loop và FSM vào kiến trúc.
- Dùng đúng thuật ngữ của giảng viên khi có ích ("game loop", "delta time", "finite state machine", "object pooling") để chiều sâu hiện rõ khi vấn đáp.

**A01 (tài liệu đặc tả):**

| Tiêu chí CO3043 | CO3043 yêu cầu trước hết | Kiến thức game để thêm chiều sâu |
| --- | --- | --- |
| 1.1 Vấn đề, thu thập yêu cầu | Problem statement, stakeholder, persona, khảo sát và phỏng vấn thật, phân tích đối thủ | Game tham khảo kèm phân tích vì sao chúng hay (Astro Party, Brawl Stars); core loop là một phần của giá trị mang lại |
| 1.2 Yêu cầu chức năng | Use case diagram và đặc tả, user story, acceptance criteria kiểm thử được, MoSCoW | Luật thắng/thua và tính điểm thành acceptance criteria có số; công thức recoil, đạn nảy, dash thẳng thành giá trị kiểm chứng được; hành vi bot theo từng độ khó thành acceptance criteria |
| 1.3 NFR, ràng buộc mobile | Thời gian phản hồi đo được, hành vi offline, bảo mật, quyền, phiên bản OS, pin và mạng | Ngân sách khung hình (60 FPS = 16,6 ms mỗi khung), fixed timestep, object pooling và Sprite Atlas là cách đạt mục tiêu FPS và pin; độ trễ mạng chấp nhận được cho netcode |
| 1.4 Kiến trúc | Kiến trúc tổng thể và trong app, sequence diagram cho luồng chính, lý giải chọn công nghệ | Game loop (Input → Update → Render) đặt vào 3 lớp; state machine của bot và của trận; sequence host-authoritative (input → host → client); lý giải chọn Unity so với Flutter/React Native theo tiêu chí của slide so sánh trong bài giảng |
| 1.5 Dữ liệu và API | ERD, chiến lược lưu cục bộ, API contract có mã lỗi | Tham số cân bằng là dữ liệu ScriptableObject tách khỏi logic (danh từ/động từ/tham số/ràng buộc); thống kê trận là data model cho lịch sử và bảng xếp hạng |
| 1.6 UI/UX và mockup | User flow, mockup hi-fi (Material/HIG), trạng thái loading/empty/error, prototype bấm được, accessibility | Mockup HUD và nút cảm ứng gắn với hành động trong game; cảm giác chơi (phản hồi trúng đạn, rung, rung màn hình) là micro-interaction; storyboard giấy hoặc greybox là giai đoạn lo-fi |
| 1.7 Truy vết, chất lượng | Ma trận yêu cầu → use case → màn hình → thành phần; trình bày nhất quán | Mỗi luật chơi truy vết tới component và trường ScriptableObject hiện thực nó; thay đổi thiết kế ghi ngày trong `docs/en/decisions.md` (thiết kế là tài liệu sống) |

**A02 (hiện thực và vấn đáp):**

| Tiêu chí CO3043 | CO3043 yêu cầu trước hết | Kiến thức game để thêm chiều sâu |
| --- | --- | --- |
| 2.1 Đầy đủ | Mọi Must và phần lớn Should qua acceptance criteria của A01 | Core loop chơi trọn vẹn ở mọi cách kết nối |
| 2.2 Kiến trúc, chất lượng code | Đúng kiến trúc đã thiết kế, phân lớp rõ, quản lý state, code sạch, nhánh/PR | Component và state machine thay cho script lớn; số cân bằng nằm trong ScriptableObject |
| 2.3 UI/UX đã làm | Giống mockup, trạng thái loading/empty/error, nhiều kích thước màn hình | Điều khiển nhạy, phản hồi rõ (hiệu ứng, âm thanh, rung), gợi ý hướng dẫn chơi |
| 2.4 Dữ liệu, tích hợp, lỗi | Backend thật, xử lý mất mạng, validate input, offline/cache | Kết thúc trận gọn khi host rời phòng; bot giúp mode Offline chơi được khi không có mạng |
| 2.5 Kiểm thử | Unit test cho logic lõi, test case thủ công gắn acceptance criteria, báo cáo kết quả | Unit test cho toán game (ngắm đón đầu, phản xạ, recoil); playtest bằng quan sát với người ngoài nhóm, viết vào trong báo cáo test |
| 2.6 Bảo mật, hiệu năng | Key an toàn, xin quyền đúng lúc, tương tác mượt | Đo thời gian khung hình trên điện thoại thật; truy vấn vật lý không cấp phát bộ nhớ; pooling cho đạn và hiệu ứng |
| 2.7 Build, tài liệu | APK cài được, README hướng dẫn chạy | Ghi nguồn và giấy phép cho asset và font bên ngoài |
| 2.8 Demo, vấn đáp | Demo có kịch bản; mỗi thành viên giải thích code của mình | Giải thích game loop, FSM của bot và các công thức bằng thuật ngữ của giảng viên |

## Cần xác minh (chưa tóm tắt)

> Phía trên mới tóm tắt Chapter 1 và Chapter 1*. Agent: không tự bịa nội dung bài giảng; hỏi người dùng slide khi cần một chủ đề dưới đây.

- Game AI theo bài giảng: chi tiết FSM, steering behaviors, tìm đường (A*), decision tree hoặc behavior tree. Cần để mô tả bot (AI-01, AI-02) theo thuật ngữ của giảng viên.
- Networking theo bài giảng: client-server và peer-to-peer, authority, độ trễ, interpolation, client-side prediction. Cần cho thiết kế host-authoritative và NFR-04.
- Vật lý và toán trong game ngoài AABB và hình tròn: vector, tích phân chuyển động, phản xạ, xung lực. Cần cho công thức recoil, đạn nảy và dash.
