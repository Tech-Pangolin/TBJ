using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BigJoker.UI.Popup
{
    public class GameInfoPopup : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Image animation;
        [SerializeField] private LayoutElement animationLayoutElement;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text body;
        [SerializeField] private Button backButton;

        private readonly int handShakingHash = Animator.StringToHash("HandShaking");
        private readonly int loadingHash = Animator.StringToHash("Loading");
        private readonly int searchingHash = Animator.StringToHash("Searching");

        public static GameInfoPopup Instance;

        private void OnEnable()
        {
            backButton.onClick.AddListener(OnBackButtonClick);
        }

        private void OnDisable()
        {
            backButton.onClick.RemoveListener(OnBackButtonClick);
        }

        private void Awake()
        {
            Instance = this;
        }

        private void OnBackButtonClick()
        {
            // PhotonNetwork.Disconnect();
            backButton.onClick.RemoveAllListeners();
            Disable();
        }

        private void Enable()
        {
            gameObject.SetActive(true);
        }

        public void Disable()
        {
            gameObject.SetActive(false);
        }

        public void ShowGameplayInfo(GameplayType type, UnityAction onBackButtonClick)
        {
            Enable();
            title.gameObject.SetActive(true);
            animation.gameObject.SetActive(false);

            body.fontWeight = FontWeight.SemiBold;
            body.alignment = TextAlignmentOptions.MidlineLeft;
            backButton.gameObject.SetActive(true);

            if (onBackButtonClick != null)
                backButton.onClick.AddListener(onBackButtonClick);

            switch (type)
            {
                case GameplayType.JokerJokerDeuce:
                    title.text = "Joker Joker Deuce";
                    body.text = @"Joker Joker Deuce - All the standard cards MINUS the 2 of Diamonds and the 2 of Hearts.
 BIG JOKER-Strongest in the game, beats everything. LITTLE JOKER-Second strongest, beats all EXCEPT Big Joker 2 of Spades Ace of Spades King of Spades Queen of Spades Jack of Spades All the way down to 3 of Spades, beat all other suits. Only thing that beats a Spade is a higher Spade, Big and Little Jokers and 2 of spades";
                    break;

                case GameplayType.JokerJokerAce:
                    title.text = "Joker Joker Ace";
                    body.text = @"Joker Joker Ace - All cards standard minus 2 of hearts, 2 of spades?
 BIG JOKER-Strongest in the game, beats everything. LITTLE JOKER-Second strongest, beats all EXCEPT Big Joker Ace of Spades King of Spades Queen of Spades Jack of Spades All the way down to 2 of Spades, beat all other suits. Only thing that beats a Spade is a higher Spade, Big and Little Jokers";
                    break;

                case GameplayType.AceHigh:
                    title.text = @"Ace High";
                    body.text = @"Ace High - All cards standard MINUS the Big Joker and the Little Joker
 Ace of Spades King of Spades Queen of Spades Jack of Spades All the way down to 2 of Spades, beat all other suits. Only thing that beats a Spade is a higher Spade";
                    break;
                case GameplayType.CustomGame:
                    title.text = "Custom Game";
                    body.text =
                        GameObject.Find("CustomGameCanvas").transform.GetChild(0).transform.GetChild(1).gameObject
                            .activeInHierarchy
                            ? "Share the above code with your friends and ask them to join using above code."
                            : "Enter the code into the input field which is shared by your friend.";
                    // body.text =
                    //     "Share the above code with your friends and ask them to join using above code.";
                    break;
            }
        }

        public void ShowFindPartnerInfo(int i, UnityAction onBackButtonClick)
        {
            Enable();
            title.gameObject.SetActive(false);
            animation.gameObject.SetActive(true);
            body.fontWeight = FontWeight.SemiBold;
            body.alignment = TextAlignmentOptions.Center;
            backButton.gameObject.SetActive(true);

            if (onBackButtonClick != null)
                backButton.onClick.AddListener(onBackButtonClick);

            switch (i)
            {
                case 0:
                    animator.Play(loadingHash);
                    animationLayoutElement.preferredHeight = 150;
                    animationLayoutElement.preferredWidth = 150;

                    body.text = @"You need to have friends to partner with!

Click ""Sync Contacts"" to send friend requests to people you know or go to your profile page to search for existing users by username.

You may also click ""Find a Random Partner"" to be partnered with a random user.";
                    break;
                case 1:
                    animator.Play(searchingHash);
                    animationLayoutElement.preferredHeight = 68;
                    animationLayoutElement.preferredWidth = 68;

                    body.text = "Searching for partner...";
                    break;

                // Todo : It might be removed.
                case 2:
                    animator.Play(handShakingHash);
                    animationLayoutElement.preferredHeight = 150;
                    animationLayoutElement.preferredWidth = 150;

                    body.text = "Partnered With Big_Joker_13...";
                    break;
            }
        }

        public void ShowSearchingPopup(string message)
        {
            Enable();
            title.gameObject.SetActive(false);
            animation.gameObject.SetActive(true);
            body.fontWeight = FontWeight.SemiBold;
            body.alignment = TextAlignmentOptions.Center;

            if(message == "Waiting for others to join...")
                backButton.gameObject.SetActive(true);
            else
                backButton.gameObject.SetActive(false);

            animator.Play(searchingHash);
            animationLayoutElement.preferredHeight = 68;
            animationLayoutElement.preferredWidth = 68;

            body.text = message;
        }

        public void ShowInternetConnectionErrorInfo(UnityAction onBackButtonClick)
        {
            Enable();
            title.gameObject.SetActive(true);
            animation.gameObject.SetActive(false);

            body.fontWeight = FontWeight.SemiBold;
            body.alignment = TextAlignmentOptions.MidlineLeft;

            if (onBackButtonClick != null)
                backButton.onClick.AddListener(onBackButtonClick);

            title.text = "Internet Connection Error.";
            body.text = "Waiting for Internet!";
        }

        public void DeactivateGameInfoPopup()
        {
            this.gameObject.SetActive(false);
        }
    }
}