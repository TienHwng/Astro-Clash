using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNametagUI : MonoBehaviour {
    [Title("References")]
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField, Required] InputWindowUI inputWindowUI;

    private void Awake() {
        GetComponent<Button>().onClick.AddListener(() => {
            inputWindowUI.Show("Player Name", PlayerProfile.Instance.PlayerName, "abcdefghijklmnopqrstuvxywzABCDEFGHIJKLMNOPQRSTUVXYWZ .,-", 20,
            () => {
                // Cancel
            },
            (string newName) => {
                PlayerProfile.Instance.SetPlayerName(newName);
            });
        });
    }

    private void Start() {
        playerNameText.text = PlayerProfile.Instance.PlayerName;
        PlayerProfile.Instance.OnPlayerNameChanged += PlayerProfile_OnNameChanged;
    }

    private void PlayerProfile_OnNameChanged(object sender, EventArgs e) {
        playerNameText.text = PlayerProfile.Instance.PlayerName;
    }
}