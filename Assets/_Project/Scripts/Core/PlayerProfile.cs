using System;
using UnityEngine;

public class PlayerProfile : MonoBehaviour
{
    public static PlayerProfile Instance { get; private set; }

    public event EventHandler OnPlayerNameChanged;

    public string PlayerName { get; private set; }
    public const int MaxNameLength = 20;
    public const string AllowedNameCharacters = "abcdefghijklmnopqrstuvxywzABCDEFGHIJKLMNOPQRSTUVXYWZ.-_";
    private const string SavedNameKey = "Player.Name";

    // False until the player has picked a name on this device (the title screen then asks for one).
    public static bool HasSavedName => PlayerPrefs.HasKey(SavedNameKey);

    // Letters (any language, so Vietnamese names work), digits, spaces and . - _ only, at most MaxNameLength.
    // Returns an empty string when nothing usable is left.
    public static string CleanName(string value)
    {
        System.Text.StringBuilder clean = new System.Text.StringBuilder();
        foreach (char c in (value ?? string.Empty).Trim().Normalize(System.Text.NormalizationForm.FormC))
        {
            if (char.IsLetterOrDigit(c) || c == ' ' || c == '.' || c == '-' || c == '_') clean.Append(c);
        }
        string name = clean.ToString().Trim();
        return name.Length > MaxNameLength ? name.Substring(0, MaxNameLength).Trim() : name;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // The name picked on this device last time, or a random one the first time
        if (string.IsNullOrEmpty(PlayerName))
        {
            string saved = CleanName(PlayerPrefs.GetString(SavedNameKey, string.Empty));
            PlayerName = saved.Length > 0 ? saved : "Player" + UnityEngine.Random.Range(1000, 9999);
            OnPlayerNameChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void SetPlayerName(string name)
    {
        PlayerName = name;
        PlayerPrefs.SetString(SavedNameKey, name);
        PlayerPrefs.Save();
        OnPlayerNameChanged?.Invoke(this, EventArgs.Empty);
    }
}
