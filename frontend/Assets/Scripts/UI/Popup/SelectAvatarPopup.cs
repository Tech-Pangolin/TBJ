using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BigJoker.Api;
using BigJoker.Data;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace BigJoker.UI.Popup
{
    public class SelectAvatarPopup : MonoBehaviour
    {
        public event Action AvatarSelected;
        [SerializeField] private Button cameraButton;
        [SerializeField] private Button galleryButton;
        [SerializeField] private Button closeButton;

        [SerializeField] private Transform avatarDisplays;
        [SerializeField] private Button avatarDisplay;
        
        [SerializeField] private LoadingPopup loadingPopup;

        private bool canClose = true;

        private void OnEnable()
        {
            cameraButton.onClick.AddListener(OnCameraButtonClick);
            galleryButton.onClick.AddListener(OnGalleryButtonClick);
            closeButton.onClick.AddListener(Close);
        }

        private void OnDisable()
        {
            cameraButton.onClick.RemoveListener(OnCameraButtonClick);
            galleryButton.onClick.RemoveListener(OnGalleryButtonClick);
            closeButton.onClick.RemoveListener(Close);
        }

        private void OnCameraButtonClick()
        {
            Disable();
        }

        private void Close()
        {
            if(canClose)
                Disable();
        }
        
        private void OnGalleryButtonClick()
        {
            AccessNativeGallery.FetchImage(FetchedImage);
        }

        private void FetchedImage(Sprite sprite, string path, Texture2D texture)
        {
            loadingPopup.Show();
            canClose = false;
            ProfileData.Instance.ProfilePic = sprite;
            byte[] imageData = File.ReadAllBytes(path);// sprite.texture.EncodeToPNG();
            
            // AuthApi.UpdatePPRequestData requestData = new AuthApi.UpdatePPRequestData(sprite);
            // Texture2D texture = ConvertSpriteToTexture2D(sprite);
            byte[] rawTextureData = texture.GetRawTextureData();
            // AuthApi.UpdatePPRequestData requestData = new AuthApi.UpdatePPRequestData(rawTextureData);

            // byte[] imageData = texture.EncodeToPNG();

            // StartCoroutine(AuthApi.instance.Upload(imageData));
            StartCoroutine(Upload(imageData));
            // AuthApi.UpdateProfilePic(rawTextureData, UpdatePPCallback);
            AvatarSelected?.Invoke();
            // Disable();
        }

        private IEnumerator Upload(byte[] imageData)
        {
            const string url = Api.ServiceUrl.BaseApiUrl + Api.ServiceUrl.UpdateProfilePic;
            Debug.Log("URL: " + url);

            WWWForm form = new WWWForm();
            
            form.AddBinaryData("profile_pic", imageData, "pp.png");
            UnityWebRequest www = UnityWebRequest.Post(url, form);
            www.SetRequestHeader("authorization", "bearer " + PlayerPrefs.GetString(GameManager.tokenKey));
            www.method = UnityWebRequest.kHttpVerbPOST;

            yield return www.SendWebRequest();
            
            if (www.isNetworkError || www.isHttpError)
            {
                Debug.LogError(www.error);
            }
            else
            {
                Debug.Log("Form upload complete! " + www.downloadHandler.text);

            }

            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            yield return new WaitForSeconds(1f);
            canClose = true;
            Close();

        }
        
        public void Enable(List<AvatarData> avatars)
        {
            gameObject.SetActive(true);

            foreach (var avatar in avatars)
            {
                var display = Instantiate(avatarDisplay, avatarDisplays);
                display.image.sprite = avatar.Sprite;

                display.onClick.AddListener(() =>
                {
                    ProfileData.Instance.ProfilePic = avatar.Sprite;
                    AuthApi.UpdateAvatar(new(avatar.Id), null);
                    AvatarSelected?.Invoke();
                    Disable();
                });
            }
        }

        private void Disable()
        {
            loadingPopup.Hide();
            gameObject.SetActive(false);

            for (int i = avatarDisplays.childCount - 1; i >= 0; i--)
                Destroy(avatarDisplays.GetChild(i).gameObject);
        }
    }
}