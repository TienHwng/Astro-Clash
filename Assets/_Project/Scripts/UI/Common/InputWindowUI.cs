/* 
    ------------------- Code Monkey -------------------

    Thank you for downloading this package
    I hope you find it useful in your projects
    If you have any questions let me know
    Cheers!

               unitycodemonkey.com
    --------------------------------------------------
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InputWindowUI : MonoBehaviour {
    [SerializeField] private Button okBtn;
    [SerializeField] private Button cancelBtn;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TMP_InputField inputField;

    public void Show(string titleString, string inputString, string validCharacters, int characterLimit, Action onCancel, Action<string> onOk) {
        Debug.Log("InputWindowUI Show()");
        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        titleText.text = titleString;

        inputField.characterLimit = characterLimit;
        inputField.onValidateInput = (string text, int charIndex, char addedChar) => {
            return ValidateChar(validCharacters, addedChar);
        };

        inputField.text = inputString;
        inputField.Select();

        okBtn.onClick.AddListener(() => {
            Hide();
            onOk(inputField.text);
        });

        cancelBtn.onClick.AddListener(() => {
            Hide();
            onCancel();
        });
    }

    public void Show(string titleString, string inputString, Action onCancel, Action<string> onOk)
    {
        Show(titleString, inputString, "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 .,-_!?", 50, onCancel, onOk);
    }

    public void Show(string titleString, int inputNumber, int maxNumber, Action onCancel, Action<int> onOk)
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        titleText.text = titleString;

        inputField.onValidateInput = (string text, int charIndex, char addedChar) => {
            return ValidateNumber(text, maxNumber, addedChar);
        };

        inputField.text = inputNumber.ToString();
        inputField.Select();

        okBtn.onClick.AddListener(() => {
            Hide();
            onOk(int.Parse(inputField.text));
        });

        cancelBtn.onClick.AddListener(() => {
            Hide();
            onCancel();
        });
    }

    public void Hide() {
        gameObject.SetActive(false);
    }

    private char ValidateChar(string validCharacters, char addedChar) {
        if (validCharacters.IndexOf(addedChar) != -1) {
            return addedChar;
        } else {
            return '\0';
        }
    }

    private char ValidateNumber(string inputString, int maxNumber, char addedChar) {
        if (int.TryParse(inputString, out int number)) {
            if (number >= 0 && number <= maxNumber) {
                return addedChar;
            }
        }
        return '\0';
    }
}
