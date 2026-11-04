using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Tap a label to copy a value (an IP address) to the clipboard. The label says "Copied" for a moment,
// then shows its normal text again. Works on phones and desktop (GUIUtility.systemCopyBuffer).
public class CopyOnTap : MonoBehaviour, IPointerClickHandler {
	private const float FeedbackSeconds = 1.5f;

	private TextMeshProUGUI label;
	private string value;
	private string normalText;
	private float restoreAt = -1f;

	// `text` is what the label shows; `copied` is what goes to the clipboard.
	public static CopyOnTap Attach(TextMeshProUGUI label, string text, string copied) {
		CopyOnTap tap = label.gameObject.GetComponent<CopyOnTap>();
		if (tap == null) tap = label.gameObject.AddComponent<CopyOnTap>();
		tap.label = label;
		tap.Set(text, copied);
		label.raycastTarget = true;
		return tap;
	}

	public void Set(string text, string copied) {
		normalText = text;
		value = copied;
		if (restoreAt < 0f) label.text = text;
	}

	public void OnPointerClick(PointerEventData eventData) {
		if (string.IsNullOrEmpty(value)) return;
		GUIUtility.systemCopyBuffer = value;
		ScreenFx.Click();
		label.text = Loc.F("Copied: {0}", value);
		restoreAt = Time.unscaledTime + FeedbackSeconds;
	}

	private void Update() {
		if (restoreAt < 0f || Time.unscaledTime < restoreAt) return;
		restoreAt = -1f;
		label.text = normalText;
	}
}
