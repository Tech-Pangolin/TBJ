using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Webmobril.Cards;

namespace BigJoker.Gameplay
{
    public class PlayingCard : MonoBehaviour
    {
        public Image image;
        [HideInInspector] public Card cardData;

        public IEnumerator PlayCard(Vector3 position, Action onComplete, float delay = 0)
        {
            yield return new WaitForSeconds(delay);
            transform.rotation = Quaternion.identity;
            yield return transform.DOMove(position, 0.5f).OnComplete(() => onComplete?.Invoke()).WaitForCompletion();
        }
    }
}