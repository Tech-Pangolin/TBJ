namespace BigJoker.Api
{
    public static class ServiceUrl
    {
        public const string BaseApiUrl = "https://bigjokerapp.com:10033/api/user/"; //"https://indoredev.webmobrildemo.com:10033/api/user/"; //"http://44.195.125.80:10033/api/user/";
        public const string SocialLogin="social-login";
        public const string Register = "register";
        public const string VerifyOtp = "verify_otp";
        public const string ResendOtp = "resend_otp";
        public const string Login = "login";
        public const string GetProfile = "get_profile";
        public const string UpdateProfile = "update_profile";
        public const string DeleteProfile = "delete_profile";
        public const string ForgotPassword = "forget_password";
        public const string UpdatePassword = "update_password";
        public const string ChangePassword = "change-password";

        public const string StartGame = "start_game";
        public const string GetMatchRoomCode = "join_room";
        public const string GetPrivateMatchRoomCode = "GET CODE FROM API";
        public const string EndGame = "end_game";
        public const string SearchUser = "search_user";
        public const string DestroyRoom = "destroy_room ";

        public const string SendFriendRequest = "send_friend_req";
        public const string AcceptRejectFriendRequest = "accept_or_reject_req";
        public const string RemoveFriend = "remove_friend";
        public const string GetReceivedFriendRequests = "list_of_freinds_req";
        public const string GetFriendsList = "get_friends";
        public const string GetAllFriendData = "list_send_of_freind_req";

        public const string SendFeedback = "send_feedback";
        public const string GetAvatar = "get_avatar";
        public const string UpdateAvatar = "update_avatar";

        public const string UpdateProfilePic = "update_profile_pic";

        public const string BaseServerUrl = "https://bigjokerapp.com:10033/"; /*"https://indoredev.webmobrildemo.com:10033/";*/ //"http://44.195.125.80:10033/";
        public const string GetToken = "generate_rtc_token";
        public const string UpdateDeviceId = "update_deviceid";

        public const string GetVersion = "get-game-version";
        public const string GetSubscriptionDetails = "get-subscription-details";
    }
}