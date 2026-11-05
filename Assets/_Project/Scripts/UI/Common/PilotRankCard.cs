using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The pilot rank on screen: a badge (wings and the rank number in the rank's colour), the rank name and an XP
// bar. Two layouts share it:
//  - the result screen card, which plays the match reward: the XP lines pop in one by one with a click, the
//    total counts up, then the bar fills; crossing a threshold flashes RANK UP!, buzzes and sets off fireworks;
//  - a compact strip under the pilot name on the title screen.
// All numbers come from PilotCareer; this class only draws them (MatchHud and MainMenu build it).
public class PilotRankCard : MonoBehaviour {
	private const float StartDelay = 0.7f;     // let the result title land first
	private const float LineGap = 0.4f;
	private const float RankUpSeconds = 2.6f;
	private const int MaxLines = 5;

	private RectTransform rect;
	private bool compact;
	private float nameWidth;
	private float nameX;
	private float nameTop;
	private float namePixel;

	private RectTransform badge;
	private Image badgeFrame;
	private Image badgeWings;
	private Image badgeNumber;
	private Image rankName;
	private TextMeshProUGUI rankLine;
	private RectTransform barFill;
	private Image barFillImage;
	private TextMeshProUGUI xpText;

	// Result card only.
	private readonly List<TextMeshProUGUI> lines = new List<TextMeshProUGUI>();
	private readonly float[] linePoppedAt = new float[MaxLines];
	private Image gain;
	private TextMeshProUGUI note;
	private RectTransform rankUp;
	private float rankUpAt = -10f;
	private float badgePoppedAt = -10f;
	private float gainPoppedAt = -10f;

	private PilotCareer.Reward reward;
	private float playStartedAt;
	private int shownLines;
	private int shownGain;
	private bool barDone = true;
	private int shownXp = -1;
	private int shownRank = -1;

	public UiFireworks Fireworks { get; set; }

	// ---- Building -------------------------------------------------------------------------------------------

	// The result screen card. `position` is the card's top centre, anchored to the top centre of `parent`.
	public static PilotRankCard BuildResults(RectTransform parent, Vector2 position, Vector2 size) {
		Image frame = PixelUI.Frame(parent, "PilotRankCard", PixelUI.PanelLight, PixelUI.Border);
		frame.raycastTarget = false;
		PixelUI.Place(frame.rectTransform, new Vector2(0.5f, 1f), position, size);
		PilotRankCard card = frame.gameObject.AddComponent<PilotRankCard>();
		card.Build(size, false);
		return card;
	}

	// The title screen strip. `position` is its top-left corner, anchored to the top-left of `parent`.
	public static PilotRankCard BuildCompact(RectTransform parent, Vector2 position, float width) {
		Vector2 size = new Vector2(width, 128f);
		Image frame = PixelUI.Frame(parent, "CareerStrip", new Color(0.09f, 0.12f, 0.2f, 0.88f), PixelUI.Border);
		frame.raycastTarget = false;
		PixelUI.Place(frame.rectTransform, new Vector2(0f, 1f), position, size);
		PilotRankCard card = frame.gameObject.AddComponent<PilotRankCard>();
		card.Build(size, true);
		return card;
	}

	private void Build(Vector2 size, bool isCompact) {
		rect = (RectTransform)transform;
		compact = isCompact;

		float pad = compact ? 14f : 24f;
		float badgeSize = compact ? 100f : 128f;
		BuildBadge(new Vector2(pad, -pad), badgeSize);

		nameX = pad + badgeSize + (compact ? 16f : 24f);
		nameWidth = size.x - nameX - pad;
		nameTop = compact ? 20f : 40f;
		namePixel = compact ? 4f : 5f;
		rankName = PixelUI.PixelText(rect, "CADET", namePixel, PixelUI.Text);

		float barY = compact ? -60f : -172f;
		float barX = compact ? nameX : pad;
		float barWidth = size.x - barX - pad;
		float barHeight = compact ? 24f : 36f;
		Image bar = PixelUI.Frame(rect, "XpBar", PixelUI.Edge, PixelUI.Border);
		bar.raycastTarget = false;
		PixelUI.Place(bar.rectTransform, new Vector2(0f, 1f), new Vector2(barX, barY), new Vector2(barWidth, barHeight));
		RectTransform inner = PixelUI.NewRect(bar.rectTransform, "Inner");
		PixelUI.Stretch(inner, 4f);
		barFill = PixelUI.NewRect(inner, "Fill");
		barFillImage = barFill.gameObject.AddComponent<Image>();
		barFillImage.raycastTarget = false;
		barFill.anchorMin = Vector2.zero;
		barFill.anchorMax = new Vector2(0f, 1f);
		barFill.offsetMin = barFill.offsetMax = Vector2.zero;
		// A lighter top row gives the fill a little depth, like the buttons.
		Image shine = PixelUI.NewRect(barFill, "Shine").gameObject.AddComponent<Image>();
		shine.raycastTarget = false;
		shine.color = new Color(1f, 1f, 1f, 0.3f);
		shine.rectTransform.anchorMin = new Vector2(0f, 0.6f);
		shine.rectTransform.anchorMax = Vector2.one;
		shine.rectTransform.offsetMin = shine.rectTransform.offsetMax = Vector2.zero;

		xpText = PixelUI.Label(rect, string.Empty, compact ? 22f : 24f, PixelUI.Muted, TextAlignmentOptions.Left);
		PixelUI.Place(xpText.rectTransform, new Vector2(0f, 1f), new Vector2(barX, barY - barHeight - 4f), new Vector2(barWidth, compact ? 28f : 34f));

		if (compact) return;

		rankLine = PixelUI.Label(rect, string.Empty, 24f, PixelUI.Muted, TextAlignmentOptions.TopLeft);
		PixelUI.Place(rankLine.rectTransform, new Vector2(0f, 1f), new Vector2(nameX, -98f), new Vector2(nameWidth, 34f));

		const float linesTop = -258f;
		const float lineHeight = 31f;
		float linesWidth = size.x - pad * 2f - 220f;
		for (int i = 0; i < MaxLines; i++) {
			TextMeshProUGUI line = PixelUI.Label(rect, string.Empty, 24f, PixelUI.Text, TextAlignmentOptions.Left);
			PixelUI.Place(line.rectTransform, new Vector2(0f, 1f), new Vector2(pad, linesTop - i * lineHeight - lineHeight / 2f),
				new Vector2(linesWidth, lineHeight));
			line.rectTransform.pivot = new Vector2(0f, 0.5f);
			line.rectTransform.anchoredPosition = new Vector2(pad, linesTop - i * lineHeight - lineHeight / 2f);
			line.gameObject.SetActive(false);
			lines.Add(line);
		}

		gain = PixelUI.PixelText(rect, "+0 XP", 6f, PixelUI.Green);
		gain.gameObject.SetActive(false);

		note = PixelUI.Label(rect, string.Empty, 26f, PixelUI.Muted, TextAlignmentOptions.TopLeft);
		PixelUI.Place(note.rectTransform, new Vector2(0f, 1f), new Vector2(pad, linesTop), new Vector2(size.x - pad * 2f, 120f));
		note.gameObject.SetActive(false);

		// RANK UP! on a dark plate across the middle of the card.
		Image plate = PixelUI.Frame(rect, "RankUp", PixelUI.Edge, PixelUI.Yellow);
		plate.raycastTarget = false;
		rankUp = plate.rectTransform;
		PixelUI.Place(rankUp, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(size.x - 40f, 120f));
		rankUp.pivot = new Vector2(0.5f, 0.5f);
		rankUp.anchoredPosition = new Vector2(0f, -210f);
		Image rankUpText = PixelUI.PixelText(rankUp, "RANK UP!", 9f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.SetPixelTextFit(rankUpText, "RANK UP!", 9f, size.x - 80f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(rankUpText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, PixelUI.AccentShift("RANK UP!", 9f)),
			rankUpText.rectTransform.sizeDelta);
		rankUp.gameObject.SetActive(false);
	}

	private void BuildBadge(Vector2 topLeft, float size) {
		badgeFrame = PixelUI.Frame(rect, "Badge", PixelUI.Edge, PixelUI.Border);
		badgeFrame.raycastTarget = false;
		badge = badgeFrame.rectTransform;
		PixelUI.Place(badge, new Vector2(0f, 1f), topLeft, new Vector2(size, size));
		// Pivot in the middle so the badge pops around its centre.
		badge.pivot = new Vector2(0.5f, 0.5f);
		badge.anchoredPosition = topLeft + new Vector2(size / 2f, -size / 2f);

		badgeWings = PixelUI.NewRect(badge, "Wings").gameObject.AddComponent<Image>();
		badgeWings.sprite = WingsSprite();
		badgeWings.raycastTarget = false;
		PixelUI.Place(badgeWings.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, size * 0.2f), new Vector2(size * 0.66f, size * 0.66f * 7f / 15f));

		badgeNumber = PixelUI.PixelText(badge, "1", size / 22f, PixelUI.Text);
		PixelUI.Place(badgeNumber.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -size * 0.17f), badgeNumber.rectTransform.sizeDelta);
	}

	// ---- Showing --------------------------------------------------------------------------------------------

	// The career as it is now, no reward (the title screen, or a result card before the match is over).
	public void ShowCurrent() {
		reward = null;
		barDone = true;
		shownRank = -1;
		shownXp = -1;
		SetXp(PilotCareer.Xp);
		RefreshLifetime();
		if (compact) return;
		foreach (TextMeshProUGUI line in lines) line.gameObject.SetActive(false);
		gain.gameObject.SetActive(false);
		rankUp.gameObject.SetActive(false);
		note.gameObject.SetActive(false);
	}

	// Classic between rounds: the XP comes when the whole match is over.
	public void ShowPending(string message) {
		ShowCurrent();
		if (compact) return;
		note.text = message;
		note.gameObject.SetActive(true);
	}

	// Plays the reward of the match that just ended.
	public void Play(PilotCareer.Reward matchReward) {
		ShowCurrent();
		if (compact || matchReward == null) return;
		reward = matchReward;
		playStartedAt = Time.unscaledTime;
		shownLines = 0;
		shownGain = 0;
		barDone = false;
		shownRank = -1;
		SetXp(reward.oldXp);
		SetGain(0);
		for (int i = 0; i < lines.Count; i++) {
			bool used = i < reward.lines.Count;
			lines[i].gameObject.SetActive(false);
			if (!used) continue;
			PilotCareer.RewardLine line = reward.lines[i];
			lines[i].text = $"<color=#3fb86a>+{line.xp}</color>  {line.text}";
		}
	}

	private void Update() {
		float now = Time.unscaledTime;
		if (!compact) {
			float t = (now - rankUpAt) / 0.3f;
			rankUp.gameObject.SetActive(now - rankUpAt < RankUpSeconds);
			rankUp.localScale = Vector3.one * (t < 1f ? Mathf.Lerp(1.6f, 1f, t) : 1f);
			float g = (now - gainPoppedAt) / 0.25f;
			gain.rectTransform.localScale = Vector3.one * (g < 1f ? 1f + 0.2f * Mathf.Sin(g * Mathf.PI) : 1f);
		}
		float b = (now - badgePoppedAt) / 0.4f;
		badge.localScale = Vector3.one * (b < 1f ? 1f + 0.25f * Mathf.Sin(b * Mathf.PI) : 1f);

		if (reward == null) return;
		float elapsed = now - playStartedAt - StartDelay;

		// The reward lines, one by one, each adding to the total.
		int due = elapsed < 0f ? 0 : Mathf.Min(reward.lines.Count, Mathf.FloorToInt(elapsed / LineGap) + 1);
		while (shownLines < due && shownLines < lines.Count) {
			lines[shownLines].gameObject.SetActive(true);
			linePoppedAt[shownLines] = now;
			shownGain += reward.lines[shownLines].xp;
			SetGain(shownGain);
			ScreenFx.Click();
			shownLines++;
		}
		for (int i = 0; i < shownLines && i < lines.Count; i++) {
			float p = (now - linePoppedAt[i]) / 0.25f;
			lines[i].rectTransform.localScale = Vector3.one * (p < 1f ? 1f + 0.15f * Mathf.Sin(p * Mathf.PI) : 1f);
		}

		// Then the bar fills, faster for small rewards, easing out at the end.
		if (barDone) return;
		float barElapsed = elapsed - reward.lines.Count * LineGap - 0.25f;
		if (barElapsed < 0f) return;
		float duration = Mathf.Clamp(reward.Gained / 150f, 0.8f, 2f);
		float k = Mathf.Clamp01(barElapsed / duration);
		float eased = 1f - (1f - k) * (1f - k) * (1f - k);
		SetXp(Mathf.RoundToInt(Mathf.Lerp(reward.oldXp, reward.newXp, eased)));
		if (k >= 1f) {
			barDone = true;
			RefreshLifetime();
		}
	}

	private void SetGain(int xp) {
		if (compact) return;
		gain.gameObject.SetActive(true);
		string text = $"+{xp} XP";
		PixelUI.SetPixelTextFit(gain, text, 6f, 220f, PixelUI.Green, Color.Lerp(PixelUI.Green, PixelUI.Cyan, 0.5f));
		PixelUI.Place(gain.rectTransform, new Vector2(1f, 1f), new Vector2(-24f, -272f), gain.rectTransform.sizeDelta);
		gainPoppedAt = xp > 0 ? Time.unscaledTime : -10f;
	}

	// Moves the bar (and the badge, name and text when they change) to show `xp`.
	private void SetXp(int xp) {
		int rank = PilotCareer.RankAt(xp);
		if (rank != shownRank) {
			bool rankedUp = reward != null && shownRank >= 0 && rank > shownRank;
			shownRank = rank;
			ShowRank(rank);
			if (rankedUp) RankUp();
		}

		barFill.anchorMax = new Vector2(PilotCareer.RankProgress(xp), 1f);
		if (xp == shownXp) return;
		shownXp = xp;
		if (PilotCareer.IsTopRank(rank)) {
			xpText.text = Loc.F("{0} XP  ·  top rank", xp);
		} else {
			int next = PilotCareer.NextRankXp(rank);
			xpText.text = compact
				? Loc.F("{0} / {1} XP", xp, next)
				: Loc.F("{0} / {1} XP  ·  {2} XP to {3}", xp, next, next - xp, Loc.T(PilotCareer.RankName(rank + 1)));
		}
	}

	private void ShowRank(int rank) {
		Color color = PilotCareer.RankColor(rank);
		string name = PilotCareer.RankName(rank);
		PixelUI.SetPixelTextFit(rankName, name, namePixel, nameWidth, Color.Lerp(color, Color.white, 0.35f), color);
		PixelUI.PlaceByLetters(rankName, name, nameX, nameTop);

		PixelUI.ApplyFrame(badgeFrame, PixelUI.Edge, color);
		badgeWings.color = color;
		float size = badge.sizeDelta.x;
		PixelUI.SetPixelText(badgeNumber, (rank + 1).ToString(), size / 22f, PixelUI.Text, Color.Lerp(PixelUI.Text, color, 0.5f));
		barFillImage.color = color;
	}

	private void RankUp() {
		rankUpAt = Time.unscaledTime;
		badgePoppedAt = Time.unscaledTime;
		Haptics.Play(Haptics.Strength.Heavy);
		ScreenFx.Click();
		if (Fireworks != null) Fireworks.enabled = true;
	}

	private void RefreshLifetime() {
		if (compact || rankLine == null) return;
		rankLine.text = Loc.F("{0} matches  ·  {1} wins  ·  {2} takedowns", PilotCareer.Matches, PilotCareer.Wins, PilotCareer.Kills);
	}

	// ---- Pixel sprite ---------------------------------------------------------------------------------------

	private static Sprite wingsSprite;

	private static Sprite WingsSprite() {
		if (wingsSprite != null) return wingsSprite;
		string[] rows = {
			"W.............W",
			"WW...........WW",
			".WWW.......WWW.",
			"..WWWW...WWWW..",
			"...WWWWWWWWW...",
			".....WWWWW.....",
			".......W.......",
		};
		int width = rows[0].Length;
		int height = rows.Length;
		Color32[] pixels = new Color32[width * height];
		for (int row = 0; row < height; row++) {
			for (int x = 0; x < width; x++) {
				pixels[(height - 1 - row) * width + x] = rows[row][x] == 'W' ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
			}
		}
		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		wingsSprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
		return wingsSprite;
	}
}
