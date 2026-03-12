using System;
using UnityEngine;

namespace BigJoker.UI.Popup
{
    public class LoadingPopup : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        private readonly int searchingHash = Animator.StringToHash("Searching");

        public static event Action ShowLoading;
        public static event Action HideLoading;


        public static void ShowLoadingMethod()
        {
            ShowLoading?.Invoke();
        }
        
        public static void HideLoadingMethod()
        {
            HideLoading?.Invoke();
        }

        public void Show()
        {
            gameObject.SetActive(true);
            animator.Play(searchingHash);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}