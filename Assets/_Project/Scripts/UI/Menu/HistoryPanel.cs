using System;
using TMPro;
using UnityEngine;

// Match history screen (SCR-17, FR-26): totals per mode and the latest matches from MatchHistory, with an empty state
// and a sync line. Opened from HISTORY on the title screen. Built from code like the other menus (PixelUI).
public class HistoryPanel : MonoBehaviour {
	private const int SortingOrder = 300;
	private const int RowsShown = 9;
	private const float RowHeight = 58f;
	private static readonly Vector2 WindowSize = new Vector2(1640f, 900f);

	private static HistoryPanel instance;

	private RectTransform window;
	private RectTransform content;

	public static void Show() {
		if (instance == null) instance = new GameObject("HistoryPanel").AddComponent<HistoryPanel>();
		instance.gameObject.SetActive(true);
		instance.Refresh();
	}

	private void Awake() {
		RectTransform screen = PixelUI.CreateScreen(transform, "HistoryCanvas", SortingOrder);
		PixelUI.Fill(screen.parent, "Dim", PixelUI.Dim).transform.SetAsFirstSibling();
		window = PixelUI.Window(screen, "HistoryWindow", "MATCH HISTORY", WindowSize, PixelUI.Cyan);

		PixelButton close = PixelUI.Button(window, "CLOSE", new Vector2(300f, 90f), PixelUI.Blue, () => gameObject.SetActive(false), 5f);
		PixelUI.Place(close.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(300f, 90f));
		close.Rect.pivot = new Vector2(0.5f, 0f);

		BackButton.Register(this, SortingOrder, () => gameObject.activeSelf, () => gameObject.SetActive(false));
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
	}

	private void Refresh() {
		if (content != null) Destroy(content.gameObject);
		content = PixelUI.NewRect(window, "Content");
		PixelUI.Place(content, new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(WindowSize.x - 80f, WindowSize.y - 250f));

		var records = MatchHistory.Records;
		float y = 0f;

		// Totals per mode
		y = AddTotals(y, "QuickMatch", "QUICK MATCH");
		y = AddTotals(y, "Classic", "CLASSIC");
		y -= 16f;

		if (records.Count == 0) {
			// Empty state
			TextMeshProUGUI empty = PixelUI.Label(content, Loc.Pick(
				"No matches yet. Play one and it will show up here.",
				"Chưa có trận nào. Chơi một trận và kết quả sẽ hiện ở đây."), 34f, PixelUI.Muted, TextAlignmentOptions.Center);
			PixelUI.Place(empty.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, y - 120f), new Vector2(WindowSize.x - 120f, 120f));
			return;
		}

		// Header
		AddRow(y, PixelUI.Muted, Loc.Pick("WHEN", "LÚC"), Loc.Pick("MODE", "CHẾ ĐỘ"), Loc.Pick("MAP", "BẢN ĐỒ"),
			Loc.Pick("PLAYED", "CÁCH CHƠI"), Loc.Pick("RESULT", "KẾT QUẢ"), Loc.Pick("SCORE  K / D", "ĐIỂM  HẠ / CHẾT"));
		y -= RowHeight;

		int shown = Mathf.Min(RowsShown, records.Count);
		for (int i = 0; i < shown; i++) {
			MatchHistory.Record r = records[i];
			string when = DateTime.TryParse(r.playedAtUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime t)
				? t.ToLocalTime().ToString("dd/MM HH:mm") : "-";
			string mode = r.mode == "Classic" ? Loc.Pick("Classic", "Cổ điển") : Loc.Pick("Quick Match", "Trận nhanh");
			string result = r.won ? Loc.Pick("WIN", "THẮNG") : $"#{r.placement} / {r.players}";
			AddRow(y, r.won ? PixelUI.Green : PixelUI.Text, when, mode, r.map, r.connection, result, $"{r.score}   {r.kills} / {r.deaths}");
			y -= RowHeight;
		}

		// Sync line (FR-25): records wait in the file until the backend accepts them.
		int pending = MatchHistory.PendingUploads;
		string sync = Loc.Pick(
			$"Showing the latest {shown} of {records.Count}. Saved on this phone; {pending} waiting to upload when online sync is set up.",
			$"Đang hiện {shown} trận gần nhất trên {records.Count}. Đã lưu trên máy; {pending} trận chờ tải lên khi có đồng bộ online.");
		TextMeshProUGUI note = PixelUI.Label(content, sync, 24f, PixelUI.Muted, TextAlignmentOptions.Left);
		PixelUI.Place(note.rectTransform, new Vector2(0f, 1f), new Vector2(0f, y - 8f), new Vector2(WindowSize.x - 80f, 40f));
	}

	private float AddTotals(float y, string mode, string label) {
		MatchHistory.Totals(mode, out int matches, out int wins, out int kills);
		string text = Loc.Pick($"{label}:  {matches} matches  ·  {wins} wins  ·  {kills} kills",
			$"{(mode == "Classic" ? "CỔ ĐIỂN" : "TRẬN NHANH")}:  {matches} trận  ·  {wins} thắng  ·  {kills} hạ gục");
		TextMeshProUGUI totals = PixelUI.Label(content, text, 30f, PixelUI.Yellow, TextAlignmentOptions.Left);
		PixelUI.Place(totals.rectTransform, new Vector2(0f, 1f), new Vector2(0f, y), new Vector2(WindowSize.x - 80f, 44f));
		return y - 48f;
	}

	// Six columns across the window.
	private void AddRow(float y, Color color, params string[] cells) {
		float[] widths = { 220f, 250f, 300f, 230f, 220f, 340f };
		float x = 0f;
		for (int i = 0; i < cells.Length && i < widths.Length; i++) {
			TextMeshProUGUI cell = PixelUI.Label(content, cells[i], 28f, color, TextAlignmentOptions.Left);
			PixelUI.Place(cell.rectTransform, new Vector2(0f, 1f), new Vector2(x, y), new Vector2(widths[i] - 12f, RowHeight - 6f));
			cell.enableWordWrapping = false;
			cell.overflowMode = TextOverflowModes.Ellipsis;
			x += widths[i];
		}
	}
}
