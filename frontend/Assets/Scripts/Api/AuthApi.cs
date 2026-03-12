using System;
using System.IO;
using System.Collections;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;
using UnityEngine.Networking;

namespace BigJoker.Api
{
    public class AuthApi : ApiBase
    {
        #region Register

        public class RegisterRequestData
        {
            public string name;
            public string email;
            public string password;
            public string mobile;

            public RegisterRequestData(string name, string email, string password, string mobile = "")
            {
                this.name = name;
                this.email = email;
                this.password = password;
                this.mobile = mobile;
            }
        }
        public class SocialLoginRequest
        {
            public readonly string name;
            public readonly string email;
            public readonly string uuid;

            public SocialLoginRequest(string name, string email, string uuid)
            {
                this.uuid = uuid;
                this.name = name;
            }
        }
        public class SocialLoginResponse : ResponseBase
        {
            public string ResponseData;
        }
        public class RegisterResponseData : ResponseBase
        {
            public class RegisterInner
            {
                public string token;
                public string otp;
            }

            public RegisterInner ResponseData;
        }
        public static void SocialLogin(SocialLoginRequest request,Action<bool,SocialLoginResponse> callback)
        {
            const string url=ServiceUrl.BaseApiUrl+ServiceUrl.SocialLogin;
            var json=JsonConvert.SerializeObject(request);
             WebRequest(url, json, (aURL, success, data) => HandleSocialLogin(success, data, callback));
        }
        public static void HandleSocialLogin(bool success, object data, Action<bool, SocialLoginResponse> callback)
        {
            Debug.Log($"Register Response Data : {data}");
            var response = JsonConvert.DeserializeObject<SocialLoginResponse>(data.ToString());

            if (success)
                SetAuthToken(response.ResponseData);
            else
                Debug.LogError($"Register Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }
        public static void Register(RegisterRequestData request, Action<bool, RegisterResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.Register;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => RegisterHandler(success, data, callback));
        }

        private static void RegisterHandler(bool success, object data, Action<bool, RegisterResponseData> callback)
        {
            Debug.Log($"Register Response Data : {data}");
            var response = JsonConvert.DeserializeObject<RegisterResponseData>(data.ToString());

            if (success)
                SetAuthToken(response.ResponseData.token);
            else
                Debug.LogError($"Register Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region VerifyOtp

        public class VerifyOtpRequestData
        {
            public string otp;

            public VerifyOtpRequestData(string otp)
            {
                this.otp = otp;
            }
        }

        public class VerifyOtpResponseData : ResponseBase
        {
            public class VerifyOtpInner
            {
                public string token;
            }

            public VerifyOtpInner ResponseData;
        }

        public static void VerifyOtp(VerifyOtpRequestData request, Action<bool, VerifyOtpResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.VerifyOtp;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => VerifyOtpHandler(success, data, callback));
        }

        private static void VerifyOtpHandler(bool success, object data, Action<bool, VerifyOtpResponseData> callback)
        {
            Debug.Log($"VerifyOtp Response Data : {data}");
            var response = JsonConvert.DeserializeObject<VerifyOtpResponseData>(data.ToString());

            if (success)
                SetAuthToken(response.ResponseData.token);
            else
                Debug.LogError($"VerifyOtp Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region ResendOtp

        public class ResendOtpResponseData : ResponseBase
        {
            public class ResendOtpInner
            {
                public string otp;
            }

            public ResendOtpInner ResponseData;
        }

        public static void ResendOtp()
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.ResendOtp;
            WebRequest(url, "", (aURL, success, data) => ResendOtpHandler(success, data));
        }

        private static void ResendOtpHandler(bool success, object data)
        {
            Debug.Log($"ResendOtp Response Data : {data}");
            var response = JsonConvert.DeserializeObject<ResendOtpResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"ResendOtp Error : {response.ResponseMessage}");
        }

        #endregion

        #region Login

        public class LoginRequestData
        {
            public string username;
            public string password;

            public LoginRequestData(string email, string password)
            {
                this.username = email;
                this.password = password;
            }
        }

        public class LoginResponseData : ResponseBase
        {
            public class LoginInner
            {
                public bool verified;
                public string token;
            }

            public LoginInner ResponseData;
        }

        public static void Login(LoginRequestData request, Action<bool, LoginResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.Login;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => LoginHandler(success, data, callback));
        }

        private static void LoginHandler(bool success, object data, Action<bool, LoginResponseData> callback)
        {
            Debug.Log($"Login Response Data : {data}");
            var response = JsonConvert.DeserializeObject<LoginResponseData>(data.ToString());
            if (success)
            {
                SetAuthToken(response.ResponseData.token);
                PlayerPrefs.SetString(GameManager.tokenKey, response.ResponseData.token);
            }
            else
                Debug.LogError($"Login Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region GetProfile

        public class GetProfileResponseData : ResponseBase
        {
            public class GetProfileInner
            {
                public string user_id;
                public string name;
                public string email;

                public string profile_pic;
                // public string phone_no;
            }

            public GetProfileInner ResponseData;
        }

        public static void GetProfile(Action<bool, GetProfileResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.GetProfile;
            WebRequestGet(url, ((url, success, data) => GetProfileHandler(success, data, callback)));
        }

        private static void GetProfileHandler(bool success, object data, Action<bool, GetProfileResponseData> callback)
        {
            Debug.Log($"GetProfile Response Data : {data}");
            var response = JsonConvert.DeserializeObject<GetProfileResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"GetProfile Error : {response.ResponseMessage}");

            callback?.Invoke(success, response);
        }

        #endregion

        #region UpdateProfile

        public class UpdateProfileRequestData
        {
            public string name;

            public UpdateProfileRequestData(string name)
            {
                this.name = name;
            }
        }

        public class UpdateProfileResponseData : ResponseBase
        {
            public class UpdateProfileInner
            {
                public bool acknowledged;
                public int modifiedCount;
                public string upsertedId;
                public int upsertedCount;
                public int matchedCount;
            }

            public UpdateProfileInner ResponseData;
        }

        public static void UpdateProfile(UpdateProfileRequestData request, Action<bool, UpdateProfileResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.UpdateProfile;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => UpdateProfileHandler(success, data, callback));
        }

        private static void UpdateProfileHandler(bool success, object data, Action<bool, UpdateProfileResponseData> callback)
        {
            Debug.Log($"UpdateProfile Response Data : {data}");
            var response = JsonConvert.DeserializeObject<UpdateProfileResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"UpdateProfile Error : {response.ResponseMessage}");

            callback?.Invoke(success, response);
        }

        #endregion

        #region DeleteProfile

        public class DeleteProfileResponseData : ResponseBase
        {
            public string ResponseData;
        }

        public static void DeleteProfile()
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.DeleteProfile;
            WebRequestGet(url, ((url, success, data) => DeleteProfileHandler(success, data)));
        }

        private static void DeleteProfileHandler(bool success, object data)
        {
            Debug.Log($"DeleteProfile Response Data : {data}");
            var response = JsonConvert.DeserializeObject<DeleteProfileResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"DeleteProfile Error : {response.ResponseMessage}");
        }

        #endregion

        #region ForgotPassword

        public class ForgotPasswordRequestData
        {
            public string email;

            public ForgotPasswordRequestData(string email)
            {
                this.email = email;
            }
        }

        public class ForgotPasswordResponseData : ResponseBase
        {
            public class ForgotPasswordInner
            {
                public string token;
                public string otp;
            }

            public ForgotPasswordInner ResponseData;
        }

        public static void ForgotPassword(ForgotPasswordRequestData request, Action<bool, ForgotPasswordResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.ForgotPassword;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => ForgotPasswordHandler(success, data, callback));
        }

        private static void ForgotPasswordHandler(bool success, object data, Action<bool, ForgotPasswordResponseData> callback)
        {
            Debug.Log($"ForgotPassword Response Data : {data}");
            var response = JsonConvert.DeserializeObject<ForgotPasswordResponseData>(data.ToString());
            if (success)
                SetAuthToken(response.ResponseData.token);
            else
                Debug.LogError($"ForgotPassword Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region UpdatePassword

        public class UpdatePasswordRequestData
        {
            public string password;

            public UpdatePasswordRequestData(string password)
            {
                this.password = password;
            }
        }

        public class UpdatePasswordResponseData : ResponseBase
        {

        }

        public static void UpdatePassword(UpdatePasswordRequestData request, Action<bool, UpdatePasswordResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.UpdatePassword;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => UpdatePasswordHandler(success, data, callback));
        }

        private static void UpdatePasswordHandler(bool success, object data, Action<bool, UpdatePasswordResponseData> callback)
        {
            Debug.Log($"UpdatePassword Response Data : {data}");
            var response = JsonConvert.DeserializeObject<UpdatePasswordResponseData>(data.ToString());
            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region Feedback

        public class SendFeedbackRequestData
        {
            public string feedback;

            public SendFeedbackRequestData(string feedback)
            {
                this.feedback = feedback;
            }
        }

        public class SendFeedbackResponseData : ResponseBase
        {
            public bool ResponseData;
        }

        public static void SendFeedback(SendFeedbackRequestData request, Action<bool, SendFeedbackResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.SendFeedback;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => SendFeedbackHandler(success, data, callback));
        }

        private static void SendFeedbackHandler(bool success, object data, Action<bool, SendFeedbackResponseData> callback)
        {
            Debug.Log($"SendFeedback Response Data : {data}");
            var response = JsonConvert.DeserializeObject<SendFeedbackResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"SendFeedback Error : {response.ResponseMessage}");

            callback?.Invoke(success, response);
        }

        #endregion

        #region GetAvatar

        public class GetAvatarResponseData : ResponseBase
        {
            public class GetAvatarResponseDataInner
            {
                public string id;
                public string path;
            }

            public GetAvatarResponseDataInner[] ResponseData;
        }

        public static void GetAvatar(Action<bool, GetAvatarResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.GetAvatar;
            WebRequestGet(url, ((url, success, data) => GetAvatarHandler(success, data, callback)));
        }

        private static void GetAvatarHandler(bool success, object data, Action<bool, GetAvatarResponseData> callback)
        {
            Debug.Log($"GetAvatar Response Data : {data}");
            var response = JsonConvert.DeserializeObject<GetAvatarResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"GetAvatar Error : {response.ResponseMessage}");

            callback?.Invoke(success, response);
        }

        public static void DownloadImage(string url, Action<bool, Texture2D> callback)
        {
            string u = $"{ServiceUrl.BaseServerUrl}{url}";
            Debug.Log($"Image Url : {u}");
            WebRequestGetImage(u, (url, success, data) => DownloadImageHandler(success, data, callback));
        }

        private static void DownloadImageHandler(bool success, object data, Action<bool, Texture2D> callback)
        {
            Texture2D texture = null;
            if (success)
                texture = (Texture2D)data;
            else
                Debug.LogError($"DownloadImage Error : {data}");


            callback?.Invoke(success, texture);
        }

        #endregion

        #region UpdateAvatar

        public class UpdateAvatarRequestData
        {
            public string avatar_id;

            public UpdateAvatarRequestData(string avatar_id)
            {
                this.avatar_id = avatar_id;
            }
        }

        public static void UpdateAvatar(UpdateAvatarRequestData request, Action<bool, ResponseBase> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.UpdateAvatar;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, ((url, success, data) => UpdateAvatarHandler(success, data, callback)));
        }

        private static void UpdateAvatarHandler(bool success, object data, Action<bool, ResponseBase> callback)
        {
            Debug.Log($"UpdateAvatar Response Data : {data}");
            var response = JsonConvert.DeserializeObject<ResponseBase>(data.ToString());

            if (!success)
                Debug.LogError($"UpdateAvatar Error : {response.ResponseMessage}");

            callback?.Invoke(success, response);
        }

        #endregion

        #region Update Profile Pic


        #endregion

        #region Change Password

        public class ChangePasswordRequestData
        {
            public string oldPassword;
            public string newPassword;

            public ChangePasswordRequestData(string oldPassword, string newPassword)
            {
                this.oldPassword = oldPassword;
                this.newPassword = newPassword;
            }
        }

        public class ChangePasswordResponse : ResponseBase
        {

        }

        public static void ChangePassword(ChangePasswordRequestData request, Action<bool, ChangePasswordResponse> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.ChangePassword;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => ChangePasswordHandler(success, data, callback));
        }

        private static void ChangePasswordHandler(bool success, object data, Action<bool, ChangePasswordResponse> callback)
        {
            Debug.Log($"UpdatePassword Response Data : {data}");
            var response = JsonConvert.DeserializeObject<ChangePasswordResponse>(data.ToString());
            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region Get Version

        public class GetVersionResponse : ResponseBase
        {
            public class GetVersionResponseData
            {
                public string android_min_version;
                public string android_latest_version;
                public string ios_min_version;
                public string ios_latest_version;
            }

            public GetVersionResponseData ResponseData;
        }

        public static void GetVersion(Action<bool, GetVersionResponse> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.GetVersion;
            WebRequestGet(url, (aURL, success, data) => HandleGetVersion(success, data, callback));
        }

        private static void HandleGetVersion(bool aSuccess, object aData, Action<bool, GetVersionResponse> callback)
        {
            Debug.Log($"Get version Response Data : {aData}");
            var response = JsonConvert.DeserializeObject<GetVersionResponse>(aData.ToString());

            if (!aSuccess)
                Debug.LogError($"GetVersion Error : {response.ResponseMessage}");

            callback?.Invoke(aSuccess, response);
        }

        #endregion

        #region Get Subscription

        public class GetSubscriptionResponse : ResponseBase
        {
            public class GetSubscriptionResponseData
            {
                public string SubscriptionEndDate;
                public string remark;
                public string status;
            }

            public GetSubscriptionResponseData ResponseData;
        }

        public static void GetSubscription(Action<bool, GetSubscriptionResponse> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.GetSubscriptionDetails;
            Debug.Log("Subscription URL: " + url);
            WebRequestGet(url, (aURL, success, data) => HandleGetSubscription(success, data, callback));
        }

        private static void HandleGetSubscription(bool aSuccess, object aData, Action<bool, GetSubscriptionResponse> callback)
        {
            Debug.Log($"Get subscription Response Data : {aData}");

            var response = JsonConvert.DeserializeObject<GetSubscriptionResponse>(aData.ToString());
            if (!aSuccess)
                Debug.LogError($"GetSubscription Error : {response.ResponseMessage}");
            callback?.Invoke(aSuccess, response);
        }

        #endregion
    }
}