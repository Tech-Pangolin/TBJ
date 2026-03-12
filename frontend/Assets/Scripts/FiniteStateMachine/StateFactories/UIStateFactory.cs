using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.FiniteStateMachine.States;

namespace BigJoker.FiniteStateMachine.StateFactories
{
    public class UIStateFactory : StateFactory
    {
        public DefaultState Default { get; private set; }
        public SignUpState SignUp { get; private set; }
        public VerifyOtpState VerifyOtp { get; private set; }
        public LoginState Login { get; private set; }
        public ForgotPasswordState ForgotPassword { get; private set; }

        public HomeState Home { get; private set; }
        public GameRuleState GameRule { get; private set; }
        public FindPartnerState FindPartner { get; private set; }
        public ChooseTeamState ChooseTeam { get; private set; }
        public CustomGameState CustomGame { get; private set; }
        public SearchUserState SearchUser { get; private set; }

        public SettingState Setting { get; private set; }
        public FriendRequestState FriendRequest { get; private set; }
        public FeedbackState Feedback { get; private set; }

        public AccountState Account { get; private set; }
        public ResetPasswordState ResetPassword { get; private set; }
        public ChangePasswordState ChangePassword { get; private set; } 

        public MatchFoundState MatchFound { get; private set; }
        public PartnerUpState PartnerUp { get; private set; }
        public GameplayInfoState GameplayInfo { get; private set; }
        public GameplayState Gameplay { get; private set; }

        public UIStateFactory(UIStateController stateController, UIReference uiReference)
        {
            Default = new DefaultState(stateController);
            SignUp = new SignUpState(stateController, uiReference.SignUpUI, uiReference.LoadingPopup, uiReference.ErrorPopup);
            VerifyOtp = new VerifyOtpState(stateController, uiReference.VerifyOtpUI, uiReference.LoadingPopup, uiReference.ErrorPopup);
            Login = new LoginState(stateController, uiReference.LoginUI, uiReference.LoadingPopup, uiReference.ErrorPopup);
            ForgotPassword = new ForgotPasswordState(stateController, uiReference.ForgotPasswordUI, uiReference.LoadingPopup, uiReference.ErrorPopup);

            Home = new HomeState(stateController, uiReference.HomeUI, uiReference.LoadingPopup, uiReference.ErrorPopup, uiReference.PermissionPopup);
            GameRule = new GameRuleState(stateController, uiReference.GameRuleUI, uiReference.LoadingPopup, uiReference.ErrorPopup, uiReference.GameInfoPopup);
            FindPartner = new FindPartnerState(stateController, uiReference.FindPartnerUI, uiReference.LoadingPopup, uiReference.ErrorPopup, uiReference.GameInfoPopup);
            ChooseTeam = new ChooseTeamState(stateController, uiReference.ChooseTeamUI, uiReference.LoadingPopup, uiReference.ErrorPopup, uiReference.GameInfoPopup);
            CustomGame = new CustomGameState(stateController, uiReference.CustomGameUI, uiReference.LoadingPopup, uiReference.ErrorPopup, uiReference.GameInfoPopup);
            SearchUser = new SearchUserState(stateController, uiReference.SearchUserUI, uiReference.LoadingPopup, uiReference.ErrorPopup);

            Setting = new SettingState(stateController, uiReference.SettingUI, uiReference.LoadingPopup, uiReference.ErrorPopup);
            FriendRequest = new FriendRequestState(stateController, uiReference.FriendRequestUI, uiReference.LoadingPopup, uiReference.ErrorPopup);
            Feedback = new FeedbackState(stateController, uiReference.FeedbackUI, uiReference.LoadingPopup, uiReference.ErrorPopup);

            Account = new AccountState(stateController, uiReference.AccountUI, uiReference.LoadingPopup, uiReference.ErrorPopup, uiReference.PermissionPopup, uiReference.SelectAvatarPopup);
            ResetPassword = new ResetPasswordState(stateController, uiReference.ResetPasswordUI, uiReference.LoadingPopup, uiReference.ErrorPopup);
            ChangePassword = new ChangePasswordState(stateController, uiReference.ChangePasswordUI, uiReference.LoadingPopup, uiReference.ErrorPopup);

            MatchFound = new MatchFoundState(stateController, uiReference.MatchFoundUI, uiReference.LoadingPopup, uiReference.ErrorPopup);
            PartnerUp = new PartnerUpState(stateController, uiReference.PartnerUpUI, uiReference.LoadingPopup, uiReference.ErrorPopup);
            GameplayInfo = new GameplayInfoState(stateController, uiReference.GameplayInfoUI, uiReference.LoadingPopup, uiReference.ErrorPopup);
            Gameplay = new GameplayState(stateController, uiReference.GameplayUI, uiReference.LoadingPopup, uiReference.ErrorPopup, uiReference.PermissionPopup);
        }
    }
}