using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Mail;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker
{
    public class AppleLoginPopup : MonoBehaviour
    {
        public TMP_InputField nameInputField;
        public TMP_InputField emailInputField;
        public Button submitBtn;
        private Action<string, string> action;
        public TMP_Text errorTxt;
        void Awake()
        {
            submitBtn.onClick.AddListener(Submit);
        }
        public void ShowAppleLoginPopup(Action<string, string> action)
        {
            gameObject.SetActive(true);
            this.action = action;
        }
        private void Submit()
        {
            if (string.IsNullOrEmpty(nameInputField.text) && string.IsNullOrEmpty(emailInputField.text))
            {
                errorTxt.text = "Name & email should not be empty";
            }
            else if (string.IsNullOrEmpty(nameInputField.text) || string.IsNullOrWhiteSpace(nameInputField.text))
            {
                errorTxt.text = "Name should not be empty or whitespaces";
            }
            else if (string.IsNullOrEmpty(emailInputField.text) || string.IsNullOrWhiteSpace(emailInputField.text))
            {
                errorTxt.text = "Email should not be empty or whitespaces";
            }
            else if (!IsValidEmail(emailInputField.text))
            {
                errorTxt.text = "Invalid Email..";
            }
            else
            {
                action?.Invoke(nameInputField.text, emailInputField.text);
                gameObject.SetActive(false);
            }
        }
        void OnDestroy()
        {
            submitBtn.onClick.RemoveListener(Submit);
        }
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var mail = new MailAddress(email);
                return mail.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
