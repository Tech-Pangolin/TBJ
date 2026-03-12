using System.Collections.Generic;
using BigJoker.Api;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI.Popup;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class AvatarData
    {
        public string Id { get; }
        public Sprite Sprite { get; }

        public AvatarData(string id, Sprite sprite)
        {
            Id = id;
            Sprite = sprite;
        }
    }

    public class AccountUI : UIBase
    {
        [SerializeField] private Image profilePic;
        [SerializeField] private Button profileButton;
        [SerializeField] private TMP_Text username;
        [SerializeField] private Button cameraButton;
        [SerializeField] private Button changePasswordButton;
        [SerializeField] private Button feedbackButton;
        [SerializeField] private Button deleteAccountButton;
        [SerializeField] private Button closeButton;

        private PermissionPopup permissionPopup;
        private SelectAvatarPopup selectAvatarPopup;

        private void OnEnable()
        {
            profileButton.onClick.AddListener(OnProfileButtonClick);
            // cameraButton.onClick.AddListener(OnCameraButtonClick);
            changePasswordButton.onClick.AddListener(OnChangePasswordButtonClick);
            feedbackButton.onClick.AddListener(OnFeedbackButtonClick);
            deleteAccountButton.onClick.AddListener(OnDeleteAccountButtonClick);
            closeButton.onClick.AddListener(OnCloseButtonClick);
        }

        private void OnDisable()
        {
            profileButton.onClick.RemoveListener(OnProfileButtonClick);
            // cameraButton.onClick.RemoveListener(OnCameraButtonClick);
            changePasswordButton.onClick.RemoveListener(OnChangePasswordButtonClick);
            feedbackButton.onClick.RemoveListener(OnFeedbackButtonClick);
            deleteAccountButton.onClick.RemoveListener(OnDeleteAccountButtonClick);
            closeButton.onClick.RemoveListener(OnCloseButtonClick);
        }

        public void Configure(UIStateController uiStateController, LoadingPopup loadingPopup, ErrorPopup errorPopup, PermissionPopup permissionPopup, SelectAvatarPopup selectAvatarPopup)
        {
            Configure(uiStateController, loadingPopup, errorPopup);
            this.permissionPopup = permissionPopup;
            this.selectAvatarPopup = selectAvatarPopup;
        }

        public override void Initialize()
        {
            base.Initialize();
            selectAvatarPopup.AvatarSelected += OnAvatarSelected;
            profilePic.sprite = ProfileData.Instance.ProfilePic;
            username.text = ProfileData.Instance.UserName;
        }

        public override void DeInitialize()
        {
            base.DeInitialize();
            selectAvatarPopup.AvatarSelected -= OnAvatarSelected;
            totalAvatars = 0;
            avatars.Clear();
        }

        private void OnAvatarSelected()
        {
            profilePic.sprite = ProfileData.Instance.ProfilePic;
            profilePic.preserveAspect = false;
        }

        private int totalAvatars = 0;
        private List<AvatarData> avatars = new();

        private void OnProfileButtonClick()
        {
            avatars.Clear();

            loadingPopup.Show();
            AuthApi.GetAvatar((_, avatarData) =>
            {
                totalAvatars = avatarData.ResponseData.Length;
                foreach (var data in avatarData.ResponseData)
                    DownloadAvatar(data);
            });
        }

        private void DownloadAvatar(AuthApi.GetAvatarResponseData.GetAvatarResponseDataInner avatarData)
        {
            AuthApi.DownloadImage(avatarData.path, (success, texture) =>
            {
                if (success)
                {
                    var sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                    avatars.Add(new(avatarData.id, sprite));

                    if (avatars.Count >= totalAvatars)
                    {
                        loadingPopup.Hide();
                        selectAvatarPopup.Enable(avatars);
                    }
                }
            });
        }

        // private void OnCameraButtonClick()
        // {
        //     selectAvatarPopup.Enable();
        // }

        private void OnChangePasswordButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.ChangePassword);
        }

        private void OnFeedbackButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Feedback);
        }

        private void OnDeleteAccountButtonClick()
        {
            permissionPopup.ShowDeleteAccountPopup(() =>
            {
                AuthApi.DeleteProfile();
                PlayerPrefs.SetString(GameManager.tokenKey, "");
                uiStateController.ChangeState(uiStateFactory.Login);
            });
        }

        private void OnCloseButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Home);
        }
    }
}