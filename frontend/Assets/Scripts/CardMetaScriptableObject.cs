using System;
using System.Collections.Generic;
using UnityEngine;
using Webmobril.Cards;

namespace BigJoker
{
    [CreateAssetMenu(fileName = "cardMeta", menuName = "ScriptableObjects/CardMeta", order = 1)]
    public class CardMetaScriptableObject : ScriptableObject
    {
        [SerializeField] private List<Sprite> cardImages;

        private Dictionary<string, Sprite> cardImageMap = new();

        private void OnEnable()
        {
            GenerateImageMap();
        }

        public Sprite GetImage(string key)
        {
            return cardImageMap[key];
        }

        public Sprite GetImage(Card card)
        {
            var key = $"{(int)card.Suit},{(int)card.Value}";
            return cardImageMap[key];
        }

        private void GenerateImageMap()
        {
            var suitTypes = (int[])Enum.GetValues(typeof(SuitType));
            var cardValueTypes = (int[])Enum.GetValues(typeof(CardValueType));

            int k = 0;

            for (int i = 2; i < suitTypes.Length - 1; i++)
            {
                for (int j = 1; j < cardValueTypes.Length - 2; j++)
                {
                    cardImageMap.Add($"{suitTypes[i]},{cardValueTypes[j]}", cardImages[k++]);
                }
            }

            cardImageMap.Add($"{suitTypes[suitTypes.Length - 1]},{cardValueTypes[cardValueTypes.Length - 2]}", cardImages[k++]);
            cardImageMap.Add($"{suitTypes[suitTypes.Length - 1]},{cardValueTypes[cardValueTypes.Length - 1]}", cardImages[k++]);
            cardImageMap.Add("back", cardImages[k]);
        }
    }
}