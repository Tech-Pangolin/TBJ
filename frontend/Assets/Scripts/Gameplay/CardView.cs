using System;
using System.Collections;
using System.Collections.Generic;
using BigJoker.Data;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using Webmobril.Cards;

namespace BigJoker.Gameplay
{
    public class CardView : MonoBehaviour, IPointerDownHandler
    {
        public event Action PlayCardDone;
        public event Action<Card> CardClicked;
        public event Action CardsCollected;

        [SerializeField] private CardMetaScriptableObject cardmeta;
        [SerializeField] private PlayingCard playingCardPrefab;

        [SerializeField] private Transform center;
        [SerializeField] private List<Transform> playerPositions;
        [SerializeField] private List<Transform> cardPositions;


        private readonly float cardRotation = -10f;
        private PlayingCard clickedCard;
        private readonly List<PlayingCard> dummyCards = new();

        private readonly List<PlayingCard> myPlayingCards = new();
        private readonly List<PlayingCard> playedCards = new();

        public bool IsInteractable { get; set; }

        private void OnDisable()
        {
            CleanUp();
        }

        public void CleanUp()
        {
            dummyCards.Clear();
            myPlayingCards.Clear();
            playedCards.Clear();

            for (var i = playerPositions[0].childCount - 1; i >= 0; i--)
                Destroy(playerPositions[0].GetChild(i).gameObject);

            for (var i = center.childCount - 1; i >= 0; i--)
                Destroy(center.GetChild(i).gameObject);
        }

        private void AssignCardAndPlayerPositions()
        {
            var myIndex = GameData.Instance.MyIndex;
            Debug.Log($"Screen orientation : {Screen.orientation}");

            for (var i = 0; i < playerPositions.Count; i++)
            {
                var playerPosition = playerPositions[i].position;
                var cardPosition = cardPositions[i].position;

                var player = GameData.Instance.Players[myIndex++ % playerPositions.Count];

                Debug.Log($"Assign cardPosition : {player.Name} - {cardPosition}");

                player.playerPosition = playerPosition;
                player.cardPosition = cardPosition;
            }
        }

        public void StartCardsAnimation(int firstPlayerIndex, List<Card> myCards, Action onComplete)
        {
            InstantiateDeck(myCards);
            StartCoroutine(DealCards(firstPlayerIndex, onComplete));
        }

        private void InstantiateDeck(List<Card> myCards)
        {
            for (var i = 0; i < 3; i++)
            {
                var playingCard = Instantiate(playingCardPrefab, center.position, Quaternion.identity, center);
                playingCard.image.sprite = cardmeta.GetImage("back");

                dummyCards.Add(playingCard);
            }

            foreach (var card in myCards)
            {
                var playingCard = Instantiate(playingCardPrefab, center.position, Quaternion.identity, center);
                playingCard.image.sprite = cardmeta.GetImage("back");
                playingCard.cardData = card;

                myPlayingCards.Add(playingCard);
            }
        }

        private IEnumerator DealCards(int firstPlayerIndex, Action onComplete)
        {
            yield return new WaitForSeconds(1.5f);
            AssignCardAndPlayerPositions();

            var cardIndex = 0;
            var dummyIndex = 0;

            for (var i = firstPlayerIndex; i < GameData.Instance.AllCards.Count + firstPlayerIndex; i++)
            {
                var player = GameData.Instance.Players[i % GameData.Instance.Players.Count];

                // check if the player data belongs to current client
                var isMyPlayerData = i % GameData.Instance.Players.Count == GameData.Instance.MyIndex;
                PlayingCard playingCard;

                if (isMyPlayerData)
                {
                    playingCard = myPlayingCards[cardIndex];
                    cardIndex++;

                    yield return playingCard.transform.DOMove(player.playerPosition, 0.1f).WaitForCompletion();

                    playingCard.transform.SetParent(playerPositions[0]);
                    playingCard.GetComponent<RectTransform>().rotation = Quaternion.Euler(0, 0, cardRotation);
                }
                else
                {
                    playingCard = dummyCards[dummyIndex];
                    dummyIndex = (dummyIndex + 1) % dummyCards.Count;

                    playingCard.transform.position = center.position;
                    playingCard.gameObject.SetActive(true);

                    yield return playingCard.transform.DOMove(player.playerPosition, 0.1f).WaitForCompletion();

                    playingCard.gameObject.SetActive(false);
                }
            }

            StartCoroutine(FlipCards(onComplete));
        }

        private IEnumerator FlipCards(Action onComplete)
        {
            for (var i = myPlayingCards.Count - 1; i >= 0; i--)
            {
                var card = myPlayingCards[i];

                yield return card.transform.DOLocalRotate(new Vector3(0, 90, cardRotation), 0.1f).WaitForCompletion();
                card.image.sprite = cardmeta.GetImage(card.cardData);

                card.transform.DOLocalRotate(new Vector3(0, 0, cardRotation), 0.2f).WaitForCompletion();
            }

            onComplete?.Invoke();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!IsInteractable)
                return;

            IsInteractable = false;

            var clickedCardGO = eventData.pointerCurrentRaycast.gameObject;
            clickedCard = clickedCardGO.GetComponentInParent<PlayingCard>();
            CardClicked?.Invoke(clickedCard.cardData);
        }

        public void StartPlayingCard(int playerIndex, Card card)
        {
            var player = GameData.Instance.Players[playerIndex];

            if (playerIndex == GameData.Instance.MyIndex)
            {
                if (clickedCard is null)
                {
                    clickedCard = myPlayingCards.Find(x => x.cardData == card);
                    StartCoroutine(clickedCard.PlayCard(player.cardPosition, null));
                }
                else
                    StartCoroutine(clickedCard.PlayCard(player.cardPosition, OnPlayCardDone));

                playedCards.Add(clickedCard);
                GameData.Instance.PlayedCards.Add((playerIndex, card));
                clickedCard = null;
            }
            else
            {
                var playingCard = Instantiate(playingCardPrefab, player.playerPosition, Quaternion.identity, center);

                playingCard.cardData = card;
                playingCard.image.sprite = cardmeta.GetImage(card);

                StartCoroutine(playingCard.PlayCard(player.cardPosition, null));
                playedCards.Add(playingCard);
                GameData.Instance.PlayedCards.Add((playerIndex, card));
            }
        }

        public void CollectCards(int playerIndex)
        {
            var winner = GameData.Instance.Players[playerIndex];

            foreach (var card in playedCards)
                StartCoroutine(card.PlayCard(winner.playerPosition, () => Destroy(card.gameObject), 2f));

            // CardsCollected?.Invoke();

            playedCards.Clear();
            GameData.Instance.PlayedCards.Clear();
        }

        // // this was a regular function without cardscollected event.
        // private IEnumerator CollectCardsCoroutine(int playerIndex)
        // {
        //     var winner = GameData.Instance.Players[playerIndex];
        //
        //     foreach (var card in playedCards)
        //         StartCoroutine(card.PlayCard(winner.playerPosition, () => Destroy(card.gameObject), 2f));
        //
        //     CardsCollected?.Invoke();
        //
        //     playedCards.Clear();
        //     GameData.Instance.PlayedCards.Clear();
        // }

        private void OnPlayCardDone()
        {
            PlayCardDone?.Invoke();
        }

        public void Refresh()
        {
            CleanUp();
            AssignCardAndPlayerPositions();
            RestoreCardView();
        }

        private void RestoreCardView()
        {
            foreach (var card in GameData.Instance.MyPlayerData.cards)
            {
                var playingCard = Instantiate(playingCardPrefab, center.position, Quaternion.Euler(0, 0, cardRotation), playerPositions[0]);
                playingCard.cardData = card;
                playingCard.image.sprite = cardmeta.GetImage(playingCard.cardData);
                myPlayingCards.Add(playingCard);
            }

            foreach (var c in GameData.Instance.PlayedCards)
            {
                var player = GameData.Instance.Players[c.index];
                var playingCard = Instantiate(playingCardPrefab, player.cardPosition, Quaternion.identity, center);
                playingCard.cardData = c.card;
                playingCard.image.sprite = cardmeta.GetImage(playingCard.cardData);
                playedCards.Add(playingCard);
            }
        }
    }
}