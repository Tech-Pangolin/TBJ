using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static BigJoker.UI.FindPartnerUI;

namespace BigJoker
{
    public class FriendsScrollItem : MonoBehaviour, ICell
    {
        public Sprite onlineSp;
        public Sprite offlineSp;
        public TMP_Text nameTxt;
        public Image onlineStatusImg;
        public void Initialize(FriendDetail friendDetails)
        {
            nameTxt.text = friendDetails.name;
            onlineStatusImg.sprite = friendDetails.online ? onlineSp : offlineSp;
        }
        public GameObject GetGameObject()
        {
            return gameObject;
        }
    }
}
