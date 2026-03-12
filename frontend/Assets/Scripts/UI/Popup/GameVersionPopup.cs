using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI.Popup
{
    public class GameVersionPopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text message;
        [SerializeField] private Button subscribeButton;

        public void ShowVersionPopup(string message)
        {
            gameObject.SetActive(true);
            this.message.text = message;
        }
    }
}