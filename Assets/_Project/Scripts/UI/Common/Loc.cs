using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// Menu language (Settings > LANGUAGE). The English text in the code is the key; Vietnamese comes from the table
// below. Everything drawn through PixelUI (pixel text, labels, buttons, window titles) is translated
// automatically; other text calls T, F (with {0} placeholders) or Pick (long texts written in both languages).
// Text without a Vietnamese entry simply stays English.
public static class Loc {
	public static bool IsVietnamese => GameSettings.Language == GameLanguage.Vietnamese;

	public static string T(string english) {
		if (!IsVietnamese || string.IsNullOrEmpty(english)) return english;
		return Vietnamese.TryGetValue(english, out string text) ? text : english;
	}

	public static string F(string englishFormat, params object[] args) {
		return string.Format(T(englishFormat), args);
	}

	public static string Pick(string english, string vietnamese) {
		return IsVietnamese ? vietnamese : english;
	}

	// ---- Vietnamese letters in regular text -------------------------------------------------------------------

	// The default TextMeshPro font has no Vietnamese letters beyond the basic Latin ones, so a system font that
	// has them is added as a fallback. Fonts tried in order; the first one this device has is used.
	private static readonly string[] SystemFonts = { "Arial", "Helvetica Neue", "Helvetica", "Roboto", "Noto Sans", "Segoe UI", "Tahoma" };
	private static bool fallbackTried;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void AddVietnameseFallback() {
		if (fallbackTried) return;
		fallbackTried = true;

		TMP_FontAsset main = TMP_Settings.defaultFontAsset;
		if (main == null) return;
		if (main.fallbackFontAssetTable == null) main.fallbackFontAssetTable = new List<TMP_FontAsset>();

		foreach (string family in SystemFonts) {
			try {
				TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(family, "Regular", 90);
				if (font == null) continue;
				font.atlasPopulationMode = AtlasPopulationMode.Dynamic;
				if (!font.HasCharacter('ạ', false, true) || !font.HasCharacter('ơ', false, true)) continue;
				main.fallbackFontAssetTable.Add(font);
				return;
			} catch (System.Exception) {
				// This device does not have that font; try the next one.
			}
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics() {
		fallbackTried = false;
	}

	// ---- Vietnamese text ---------------------------------------------------------------------------------------

	private static readonly Dictionary<string, string> Vietnamese = new Dictionary<string, string> {
		// Title screen
		{ "PLAY", "CHƠI" },
		{ "PRACTICE", "LUYỆN TẬP" },
		{ "TUTORIAL", "HƯỚNG DẪN" },
		{ "SETTINGS", "CÀI ĐẶT" },
		{ "QUIT", "THOÁT" },
		{ "PILOT", "PHI CÔNG" },
		{ "Your name", "Tên của bạn" },
		{ "WELCOME, PILOT!", "CHÀO PHI CÔNG!" },
		{ "What should we call you?", "Bạn muốn được gọi là gì?" },
		{ "New here? A practice match against 3 bots is the best way to learn.", "Lần đầu chơi? Luyện tập với 3 bot là cách học nhanh nhất." },
		{ "PRACTICE FIRST", "LUYỆN TẬP TRƯỚC" },
		{ "LATER", "ĐỂ SAU" },

		// Lobby
		{ "LOBBY", "SẢNH" },
		{ "BACK", "QUAY LẠI" },
		{ "LOADOUT", "TRANG BỊ" },
		{ "SHIP", "TÀU" },
		{ "CHANGE", "ĐỔI" },
		{ "MAP", "BẢN ĐỒ" },
		{ "POWER-UPS", "VẬT PHẨM" },
		{ "LOBBY LIST", "DANH SÁCH PHÒNG" },
		{ "CREATE", "TẠO" },
		{ "REFRESH", "LÀM MỚI" },
		{ "JOIN", "VÀO" },
		{ "Lobby code", "Mã phòng" },
		{ "SHOW", "LỌC" },
		{ "ALL", "TẤT CẢ" },
		{ "NAME", "TÊN" },
		{ "MODE", "CHẾ ĐỘ" },
		{ "PLAYERS", "NGƯỜI CHƠI" },
		{ "QUICK JOIN", "VÀO NHANH" },
		{ "LAN PLAY (SAME WI-FI)", "CHƠI LAN (CÙNG WI-FI)" },
		{ "LAN PLAY", "CHƠI LAN" },
		{ "ROOM", "PHÒNG" },
		{ "CODE", "MÃ" },
		{ "CODE {0}", "MÃ {0}" },
		{ "LEAVE", "RỜI" },
		{ "MATCH SETTINGS", "CÀI ĐẶT TRẬN" },
		{ "VIEW SETTINGS", "XEM CÀI ĐẶT" },
		{ "START", "BẮT ĐẦU" },
		{ "KICK", "ĐUỔI" },
		{ "REMOVE", "XOÁ" },
		{ "Waiting for the host to start...", "Đang chờ chủ phòng bắt đầu..." },
		{ "CREATE LOBBY", "TẠO PHÒNG" },
		{ "Lobby name", "Tên phòng" },
		{ "TYPE", "LOẠI" },
		{ "PUBLIC", "CÔNG KHAI" },
		{ "PRIVATE", "RIÊNG TƯ" },
		{ "CANCEL", "HUỶ" },
		{ "LAUNCHING...", "ĐANG VÀO TRẬN..." },
		{ "CONNECTING...", "ĐANG KẾT NỐI..." },
		{ "HOST IP", "IP CHỦ PHÒNG" },
		{ "PORT", "CỔNG" },
		{ "MATCH", "TRẬN" },
		{ "HOST", "CHỦ PHÒNG" },
		{ "The host picks the map", "Chủ phòng chọn bản đồ" },
		{ "No open lobbies yet. Create one!", "Chưa có phòng nào. Hãy tạo một phòng!" },
		{ "No lobbies with this mode. Try ALL, or create one!", "Không có phòng chế độ này. Chọn TẤT CẢ hoặc tạo phòng mới!" },
		{ "Connecting to online services...", "Đang kết nối dịch vụ trực tuyến..." },
		{ "The game did not start. Check your connection and try again.", "Chưa vào được trận. Kiểm tra kết nối rồi thử lại." },
		{ "Creating the lobby...", "Đang tạo phòng..." },
		{ "Looking for a match...", "Đang tìm trận..." },
		{ "Type a lobby code first.", "Hãy nhập mã phòng trước." },
		{ "Joining...", "Đang vào phòng..." },
		{ "No network manager in this scene.", "Lỗi trò chơi: thiếu bộ kết nối mạng." },
		{ "Could not host. Is the port already in use?", "Không tạo được phòng. Có thể ứng dụng khác đang dùng cổng này." },
		{ "Could not start practice. Try again in a moment.", "Không bắt đầu luyện tập được. Thử lại sau giây lát." },
		{ "Could not start the connection.", "Không bắt đầu kết nối được." },
		{ "Could not reach the host. Check the IP and that both devices are on the same Wi-Fi.", "Không kết nối được tới chủ phòng. Kiểm tra lại IP và chắc chắn hai máy cùng một Wi-Fi." },
		{ "You are no longer in that lobby.", "Bạn không còn ở trong phòng đó." },
		{ "The lobby is no longer available.", "Phòng không còn tồn tại." },
		{ "Could not create the lobby.", "Không tạo được phòng." },
		{ "Could not change the bot level.", "Không đổi được độ khó bot." },
		{ "Could not change the match time.", "Không đổi được thời gian trận." },
		{ "Could not change the mode.", "Không đổi được chế độ." },
		{ "Could not change the bots.", "Không đổi được số bot." },
		{ "Could not change the map.", "Không đổi được bản đồ." },
		{ "Could not load the lobby list.", "Không tải được danh sách phòng." },
		{ "Still connecting to online services. Try again in a moment.", "Vẫn đang kết nối dịch vụ trực tuyến. Thử lại sau giây lát." },
		{ "Could not join with that code.", "Không vào được bằng mã này." },
		{ "Could not join that lobby.", "Không vào được phòng đó." },
		{ "Could not remove that player.", "Không đuổi được người chơi đó." },
		{ "Could not hand over the lobby.", "Không chuyển được chủ phòng." },
		{ "Could not close the lobby.", "Không đóng được phòng." },
		{ "Could not tell the lobby that the game started.", "Không báo được cho phòng là trận đã bắt đầu." },
		{ "Could not update your name in the lobby.", "Không cập nhật được tên của bạn trong phòng." },
		{ "{0}  (you)", "{0}  (bạn)" },
		{ "{0} / {1} players", "{0} / {1} người" },
		{ "{0} + {1} bots / {2}", "{0} + {1} bot / {2}" },
		{ "Map: {0}   -   {1}", "Bản đồ: {0}   -   {1}" },
		{ "This device: {0}", "Máy này: {0}" },
		{ "This device: {0}  -  the host plays the map picked on the left", "Máy này: {0}  -  chủ phòng chơi bản đồ chọn bên trái" },
		{ "Classic", "Cổ điển" },
		{ "Quick Match {0}s", "Trận nhanh {0} giây" },

		// Modes, bots and match settings
		{ "QUICK MATCH", "TRẬN NHANH" },
		{ "CLASSIC", "CỔ ĐIỂN" },
		{ "EASY", "DỄ" },
		{ "NORMAL", "THƯỜNG" },
		{ "HARD", "KHÓ" },
		{ "TIME", "THỜI GIAN" },
		{ "BOTS", "BOT" },
		{ "DONE", "XONG" },
		{ "Only the host can change these.", "Chỉ chủ phòng mới đổi được." },
		{ "No clock: rounds go on until one pilot is left.", "Không giới hạn giờ: vòng đấu kéo dài đến khi còn một phi công." },
		{ "Most kills when time runs out.\n3 health, respawn after 3 s.", "Hết giờ, ai hạ nhiều nhất sẽ thắng.\n3 máu, hồi sinh sau 3 giây." },
		{ "Last pilot standing wins the round.\nFirst to {0} points wins. 1 hull + pilot.", "Phi công trụ lại cuối cùng thắng vòng.\nAi đạt {0} điểm trước sẽ thắng. Tàu 1 máu + phi công." },
		{ "Classic, first to {0}", "Cổ điển, ai đạt {0} điểm trước" },
		{ "no bots", "không bot" },
		{ "{0} {1} bot", "{0} bot {1}" },
		{ "{0} {1} bots", "{0} bot {1}" },
		{ "CHOOSE MAP", "CHỌN BẢN ĐỒ" },
		{ "A wide open arena with a few small pillars. Pure dogfighting with lots of room to dash.", "Đấu trường rộng với vài cột nhỏ. Không chỗ nấp, nhiều chỗ để lướt." },
		{ "Long walls split side rooms from a central chamber. Use the corridors and cover to ambush.", "Tường dài ngăn các phòng hai bên với khu trung tâm. Tận dụng hành lang và chỗ nấp để phục kích." },
		{ "CHOOSE YOUR SHIP", "CHỌN TÀU" },

		// Settings
		{ "MUSIC", "NHẠC" },
		{ "SOUND FX", "ÂM THANH" },
		{ "FPS", "FPS" },
		{ "VIBRATE", "RUNG" },
		{ "MASTER", "ÂM LƯỢNG" },
		{ "AIM HELP", "TRỢ NGẮM" },
		{ "FLIGHT SCHOOL", "TẬP BAY" },
		{ "FLIGHT SCHOOL COMPLETE!", "HOÀN THÀNH TẬP BAY!" },
		{ "ON", "BẬT" },
		{ "OFF", "TẮT" },
		{ "GUIDE", "HƯỚNG DẪN" },
		{ "SHOW CONTROL HINTS", "XEM HƯỚNG DẪN NÚT" },
		{ "TAP ANYWHERE TO CLOSE", "CHẠM ĐỂ ĐÓNG" },
		{ "CLOSE", "ĐÓNG" },
		{ "LANGUAGE", "NGÔN NGỮ" },
		{ "BUTTONS", "CỠ NÚT" },
		{ "HAND", "TAY" },
		{ "LEFT", "TRÁI" },
		{ "RIGHT", "PHẢI" },
		{ "The new language shows from the next screen.", "Ngôn ngữ mới sẽ hiện từ màn hình kế tiếp." },

		// In-match menu
		{ "MENU", "MENU" },
		{ "RESUME", "TIẾP TỤC" },
		{ "CONTROLS LAYOUT", "BỐ CỤC NÚT" },
		{ "Game paused", "Đã tạm dừng" },
		{ "POWER", "DÙNG" },
		{ "EXIT", "THOÁT" },
		{ "Connecting...", "Đang kết nối..." },

		// On-screen controls and the control guide
		{ "FIRE", "BẮN" },
		{ "DASH", "LƯỚT" },
		{ "AIM", "NGẮM" },
		{ "CONTROLS", "ĐIỀU KHIỂN" },
		{ "DRAG THE CONTROLS TO MOVE THEM", "KÉO CÁC NÚT ĐỂ DI CHUYỂN" },
		{ "RESET", "ĐẶT LẠI" },
		{ "CLICK OR PRESS ANY KEY", "BẤM CHUỘT HOẶC PHÍM BẤT KỲ" },
		{ "TAP ANYWHERE TO PLAY", "CHẠM ĐỂ CHƠI" },
		{ "Drag to turn your ship.", "Kéo để xoay tàu." },
		{ "Shoot. The recoil pushes your ship back!", "Bắn. Lực giật sẽ đẩy tàu lùi lại!" },
		{ "Drag to aim the arrow, let go to dash. Tap to dash straight ahead.", "Kéo để chỉnh mũi tên, thả tay để lướt. Chạm nhanh để lướt thẳng về trước." },
		{ "Use the item you picked up. Laser and missile: drag to aim, let go to fire.", "Dùng vật phẩm vừa nhặt. Laser và tên lửa: kéo để ngắm, thả để bắn." },

		// Match HUD
		{ "SUDDEN DEATH", "SINH TỬ" },
		{ "ROUND {0}", "VÒNG {0}" },
		{ "FIGHT!", "CHIẾN!" },
		{ "DOUBLE KILL", "HẠ 2 LIÊN TIẾP" },
		{ "TRIPLE KILL", "HẠ 3 LIÊN TIẾP" },
		{ "{0} IN A ROW", "HẠ {0} LIÊN TIẾP" },
		{ "TIME UP", "HẾT GIỜ" },
		{ "NO SURVIVOR", "KHÔNG AI SỐNG SÓT" },
		{ "DRAW", "HOÀ" },
		{ "ROUND WON!", "THẮNG VÒNG!" },
		{ "YOU WIN!", "BẠN THẮNG!" },
		{ "ROUND LOST", "THUA VÒNG" },
		{ "YOU LOSE", "BẠN THUA" },
		{ "RESULTS", "KẾT QUẢ" },
		{ "PLAY AGAIN", "CHƠI LẠI" },
		{ "NEXT ROUND", "VÒNG SAU" },
		{ "READY", "SẴN SÀNG" },
		{ "Waiting for host...", "Đang chờ chủ phòng..." },
		{ "You are ready. Waiting for the host...", "Bạn đã sẵn sàng. Đang chờ chủ phòng..." },
		{ "{0} of {1} players want a rematch", "{0}/{1} người muốn chơi lại" },
		{ "HOST LEFT", "CHỦ PHÒNG ĐÃ RỜI" },
		{ "LAN ROOM", "PHÒNG LAN" },
		{ "Others tap JOIN and type:  {0}  (tap to copy)", "Người khác bấm VÀO và nhập:  {0}  (chạm để sao chép)" },
		{ "Room at {0}  (tap to copy)", "Phòng tại {0}  (chạm để sao chép)" },
		{ "This device: {0} (tap to copy)  -  the host plays the map picked on the left", "Máy này: {0} (chạm để sao chép)  -  chủ phòng chơi bản đồ chọn bên trái" },
		{ "Copied: {0}", "Đã sao chép: {0}" },
		{ "ROOMS ON THIS WI-FI", "PHÒNG TRONG WI-FI NÀY" },
		{ "Looking for rooms... Ask a friend on the same Wi-Fi to press HOST.", "Đang tìm phòng... Nhờ bạn cùng Wi-Fi bấm TẠO PHÒNG." },
		{ "HOST A ROOM", "TẠO PHÒNG" },
		{ "OR BY ADDRESS", "HOẶC NHẬP ĐỊA CHỈ" },
		{ "{0}'s room   ·   {1}   ·   {2}", "Phòng của {0}   ·   {1}   ·   {2}" },
		{ "{0}'s room", "Phòng của {0}" },
		{ "{0} players", "{0} người" },
		{ "{0} player", "{0} người" },
		{ "{0} + {1} bots", "{0} + {1} bot" },
		{ "Online play is not available right now. LAN PLAY and PRACTICE still work.", "Hiện chưa chơi trực tuyến được. CHƠI LAN và LUYỆN TẬP vẫn hoạt động bình thường." },
		{ "RETRY", "THỬ LẠI" },
		{ "Round {0} went to {1}  -  first to {2} points wins", "{1} thắng vòng {0}  -  ai đạt {2} điểm trước sẽ thắng trận" },
		{ "Others on this Wi-Fi open LAN PLAY and tap JOIN next to this room.", "Người cùng Wi-Fi mở CHƠI LAN và bấm VÀO cạnh phòng này." },
		{ "You are in the room. The host starts the match.", "Bạn đã vào phòng. Chủ phòng sẽ bắt đầu trận." },
		{ "Not showing up? Address {0} (tap to copy)", "Không thấy phòng? Địa chỉ {0} (chạm để sao chép)" },
		{ "Only for JOIN: the address shown in the host's room.", "Chỉ dùng khi VÀO: địa chỉ hiện trong phòng của chủ phòng." },
		{ "Type the host's full address, shown in its LAN room.", "Nhập đầy đủ địa chỉ hiện trong phòng LAN của chủ phòng." },
		{ "  (host)", "  (chủ phòng)" },
		{ "Player {0}", "Người chơi {0}" },
		{ "{0} bot", "{0} bot" },
		{ "{0} bots", "{0} bot" },
		{ "Press START when everyone is in.", "Bấm BẮT ĐẦU khi mọi người đã vào." },
		{ "Waiting for players to join...", "Đang chờ người chơi vào phòng..." },
		{ "Connecting to the host...", "Đang kết nối tới chủ phòng..." },
		{ "The host closed the room.", "Chủ phòng đã đóng phòng." },
		{ "BACK TO LOBBY", "VỀ SẢNH" },
		{ "The host left the match, or the connection dropped.", "Chủ phòng đã rời trận, hoặc mất kết nối." },
		{ "{0} left the match", "{0} đã rời trận" },
		{ "Back to the lobby in {0}...", "Về sảnh sau {0}..." },
		{ "Match won after {0} rounds", "Thắng trận sau {0} vòng" },
		{ "Tied at {0} points  -  SUDDEN DEATH next round, only the tied players fly", "Hoà {0} điểm  -  vòng sau là SINH TỬ, chỉ những người đang hoà được thi đấu" },
		{ "Round {0} over  -  first to {1} points wins", "Hết vòng {0}  -  ai đạt {1} điểm trước sẽ thắng trận" },
		{ "Quick Match  -  most kills wins", "Trận nhanh  -  ai hạ nhiều nhất sẽ thắng" },
		{ "{0} (you)", "{0} (bạn)" },
		{ "kills", "lần hạ" },
		{ "pts", "điểm" },
		{ "{0}: {1} pts", "{0}: {1} điểm" },
		{ "{0}: {1} kills", "{0}: {1} lần hạ" },
		{ "This match", "Trận này" },
		{ "You", "Bạn" },
		{ "{0}:  {1} kills   {2} deaths   {3} accuracy   {4}", "{0}:  hạ {1}   bị hạ {2}   bắn trúng {3}   {4}" },
		{ "no items", "không dùng vật phẩm" },
		{ "Shoot behind you to fly forward - every shot pushes your ship back.", "Bắn ra sau để bay tới - mỗi phát bắn đẩy tàu lùi lại." },
		{ "Drag DASH to aim, let go to dash; tap it to dash straight ahead.", "Kéo LƯỚT để ngắm, thả tay để lướt; chạm để lao thẳng ra trước." },
		{ "Fly over items to pick them up, then press POWER to use them.", "Bay qua vật phẩm để nhặt, rồi bấm nút DÙNG để kích hoạt." },
		{ "SHOT DOWN", "BẮN HẠ" },
		{ "SELF-DESTRUCTED", "TỰ NỔ" },
		{ "WAS DESTROYED", "BỊ PHÁ HUỶ" },
		{ "RESPAWNING", "ĐANG HỒI SINH" },
		{ "SPECTATING", "ĐANG XEM" },
		{ "ELIMINATED", "BỊ LOẠI" },

		// Result titles and item names
		{ "UNTOUCHABLE", "BẤT BẠI" },
		{ "SHARPSHOOTER", "XẠ THỦ" },
		{ "HUNTER", "THỢ SĂN" },
		{ "SURVIVOR", "SỐNG SÓT" },
		{ "GADGETEER", "BẬC THẦY VẬT PHẨM" },
		{ "TRIGGER HAPPY", "BẮN KHÔNG NGỪNG" },
		{ "ACE PILOT", "PHI CÔNG ÁT CHỦ BÀI" },
		{ "ROOKIE", "TÂN BINH" },
		{ "3 or more kills without going down", "hạ từ 3 địch trở lên mà không bị hạ" },
		{ "almost half your shots hit", "gần một nửa số phát bắn trúng" },
		{ "4 or more kills", "hạ từ 4 địch trở lên" },
		{ "nobody took you out", "không ai hạ được bạn" },
		{ "used 3 or more items", "dùng từ 3 vật phẩm trở lên" },
		{ "40 or more shots fired", "bắn từ 40 phát trở lên" },
		{ "more kills than deaths", "hạ nhiều hơn số lần bị hạ" },
		{ "keep flying, it gets easier", "cứ bay tiếp, sẽ dễ dần thôi" },
		{ "Missile", "Tên lửa" },
		{ "Laser", "Laser" },
		{ "Mine", "Mìn" },
		{ "Shield", "Khiên" },
		{ "Repair kit", "Bộ sửa chữa" },
		{ "Clone", "Bản sao" },

		// Tutorial and power-up guide
		{ "HOW TO PLAY", "CÁCH CHƠI" },
		{ "NEXT", "TIẾP" },
		{ "FLY WITH RECOIL", "BAY BẰNG LỰC GIẬT" },
		{ "ARC DASH", "LƯỚT VÒNG" },
		{ "ITEMS", "VẬT PHẨM" },
		{ "GAME MODES", "CHẾ ĐỘ CHƠI" },
		{ "HOMING MISSILE", "TÊN LỬA TỰ DẪN" },
		{ "Homing Missile", "Tên lửa tự dẫn" },
		{ "Shockwave", "Sóng xung kích" },
		{ "Spread Shot", "Bắn chùm" },
		{ "Black Hole", "Hố đen" },
		{ "Repair Kit", "Bộ sửa chữa" },
		{ "MINE", "MÌN" },
		{ "SHIELD", "KHIÊN" },
		{ "REPAIR KIT", "BỘ SỬA CHỮA" },
		{ "CLONE", "BẢN SAO" },
		{ "LASER", "LASER" },
		{ "Fly over an item to take it. Tap POWER to use it; drag POWER to aim.", "Bay qua vật phẩm để nhặt. Chạm nút DÙNG để kích hoạt; kéo nút DÙNG để ngắm." },
		{ "Blocks the next hit completely, then breaks. Works against bullets, missiles, lasers, mines and dashes.",
			"Chặn hoàn toàn đòn trúng kế tiếp rồi vỡ. Chặn được đạn, tên lửa, laser, mìn và cú lướt." },
		{ "Restores 1 health. At full health, pressing POWER throws it away. Not found in Classic mode (1 hull only).",
			"Hồi 1 máu. Khi đầy máu, bấm DÙNG sẽ vứt nó đi. Không có trong chế độ Cổ điển (chỉ 1 vỏ)." },

		// Loading screen tips
		{ "TIP", "MẸO" },

		// Pilot rank (title screen strip, result screen card)
		{ "CADET", "HỌC VIÊN" },
		{ "OFFICER", "SĨ QUAN" },
		{ "ACE", "ÁT CHỦ BÀI" },
		{ "VETERAN", "CỰU BINH" },
		{ "COMMANDER", "CHỈ HUY" },
		{ "LEGEND", "HUYỀN THOẠI" },
		{ "RANK UP!", "LÊN CẤP!" },
		{ "Match complete", "Hoàn thành trận" },
		{ "Takedowns x{0}", "Hạ địch x{0}" },
		{ "Victory", "Chiến thắng" },
		{ "Title: {0}", "Danh hiệu: {0}" },
		{ "First match today", "Trận đầu tiên hôm nay" },
		{ "XP is added when the match ends.", "XP được cộng khi kết thúc trận." },
		{ "{0} XP  ·  top rank", "{0} XP  ·  cấp cao nhất" },
		{ "{0} / {1} XP  ·  {2} XP to {3}", "{0} / {1} XP  ·  còn {2} XP để lên {3}" },
		{ "{0} matches  ·  {1} wins  ·  {2} takedowns", "{0} trận  ·  {1} thắng  ·  {2} lần hạ địch" },
		{ "+{0} XP TODAY", "+{0} XP HÔM NAY" },
	};
}
