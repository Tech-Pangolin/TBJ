using BigJoker.UI;
using BigJoker.UI.Popup;
using UnityEngine;

namespace BigJoker
{
    public class UIReference : MonoBehaviour
    {
        [field: SerializeField] public SignUpUI SignUpUI { get; private set; }
        [field: SerializeField] public VerifyOtpUI VerifyOtpUI { get; private set; }

        [field: SerializeField] public LoginUI LoginUI { get; private set; }
        [field: SerializeField] public ForgotPasswordUI ForgotPasswordUI { get; private set; }

        [field: SerializeField] public HomeUI HomeUI { get; private set; }
        [field: SerializeField] public GameRuleUI GameRuleUI { get; private set; }
        [field: SerializeField] public FindPartnerUI FindPartnerUI { get; private set; }
        [field: SerializeField] public ChooseTeamUI ChooseTeamUI { get; private set; }
        [field: SerializeField] public CustomGameUI CustomGameUI { get; private set; }
        [field: SerializeField] public SearchUserUI SearchUserUI { get; private set; }


        [field: SerializeField] public SettingUI SettingUI { get; private set; }
        [field: SerializeField] public FriendRequestUI FriendRequestUI { get; private set; }
        [field: SerializeField] public FeedbackUI FeedbackUI { get; private set; }

        [field: SerializeField] public AccountUI AccountUI { get; private set; }
        [field: SerializeField] public ResetPasswordUI ResetPasswordUI { get; private set; }
        [field: SerializeField] public ChangePasswordUI ChangePasswordUI { get; private set; }
        [field: SerializeField] public MatchFoundUI MatchFoundUI { get; private set; }
        [field: SerializeField] public PartnerUpUI PartnerUpUI { get; private set; }
        [field: SerializeField] public GameplayInfoUI GameplayInfoUI { get; private set; }
        [field: SerializeField] public GameplayUI GameplayUI { get; private set; }

        [field: SerializeField] public GameInfoPopup GameInfoPopup { get; private set; }
        [field: SerializeField] public PermissionPopup PermissionPopup { get; private set; }
        [field: SerializeField] public SelectAvatarPopup SelectAvatarPopup { get; private set; }
        [field: SerializeField] public LoadingPopup LoadingPopup { get; private set; }
        [field: SerializeField] public ErrorPopup ErrorPopup { get; private set; }
        [field: SerializeField] public SubscriptionPopup SubscribePopup { get; private set; }


        private void OnValidate()
        {
            SignUpUI = GetComponentInChildren<SignUpUI>();
            VerifyOtpUI = GetComponentInChildren<VerifyOtpUI>();
            LoginUI = GetComponentInChildren<LoginUI>();
            ForgotPasswordUI = GetComponentInChildren<ForgotPasswordUI>();

            HomeUI = GetComponentInChildren<HomeUI>();
            GameRuleUI = GetComponentInChildren<GameRuleUI>();
            FindPartnerUI = GetComponentInChildren<FindPartnerUI>();
            ChooseTeamUI = GetComponentInChildren<ChooseTeamUI>();
            CustomGameUI = GetComponentInChildren<CustomGameUI>();
            SearchUserUI = GetComponentInChildren<SearchUserUI>();

            SettingUI = GetComponentInChildren<SettingUI>();
            FriendRequestUI = GetComponentInChildren<FriendRequestUI>();
            FeedbackUI = GetComponentInChildren<FeedbackUI>();

            AccountUI = GetComponentInChildren<AccountUI>();
            ResetPasswordUI = GetComponentInChildren<ResetPasswordUI>();
            ChangePasswordUI = GetComponentInChildren<ChangePasswordUI>();

            MatchFoundUI = GetComponentInChildren<MatchFoundUI>();
            PartnerUpUI = GetComponentInChildren<PartnerUpUI>();
            GameplayInfoUI = GetComponentInChildren<GameplayInfoUI>();
            GameplayUI = GetComponentInChildren<GameplayUI>();

            GameInfoPopup = GetComponentInChildren<GameInfoPopup>(true);
            PermissionPopup = GetComponentInChildren<PermissionPopup>(true);
            SelectAvatarPopup = GetComponentInChildren<SelectAvatarPopup>(true);
            LoadingPopup = GetComponentInChildren<LoadingPopup>(true);
            ErrorPopup = GetComponentInChildren<ErrorPopup>(true);
            SubscribePopup = GetComponentInChildren<SubscriptionPopup>(true);
        }
    }
}