using System;
using UnityEngine;

public class PlayerProfile : MonoBehaviour
{
    public static PlayerProfile Instance { get; private set; }

    public event EventHandler OnPlayerNameChanged;

    public string PlayerName { get; private set; }
    public const int MaxNameLength = 20;
    public const string AllowedNameCharacters = "abcdefghijklmnopqrstuvxywzABCDEFGHIJKLMNOPQRSTUVXYWZ.-_";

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
        // Set a default player name if none is set
        if (string.IsNullOrEmpty(PlayerName))
        {
            PlayerName = "Player" + UnityEngine.Random.Range(1000, 9999);
            OnPlayerNameChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void SetPlayerName(string name)
    {
        PlayerName = name;
        OnPlayerNameChanged?.Invoke(this, EventArgs.Empty);
    }
}
