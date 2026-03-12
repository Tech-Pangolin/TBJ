using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Webmobril.Cards;

namespace BigJoker.Data
{
    public class PlayerData
    {
        public List<Card> cards = new();
        public string Name { get; set; } = "";
        public bool IsTeamLeader { get; set; } = false;
        public int BidCount { get; set; }
        public int BookCount { get; set; }
        public int TeamBags { get; set; }
        public int TeamScore { get; set; }

        public Vector3 playerPosition;
        public Vector3 cardPosition;

        public void SetCards(List<Card> cards)
        {
            this.cards = new(cards);
        }

        public void RemoveCard(Card card)
        {
            cards.Remove(card);
        }

        public static byte[] Serialize(PlayerData playerData)
        {
            using MemoryStream stream = new();
            using BinaryWriter writer = new(stream);

            writer.Write(playerData.cards.Count);
            foreach (var card in playerData.cards)
                writer.Write(Card.ToSerializedJson(card));

            writer.Write(playerData.Name);
            writer.Write(playerData.IsTeamLeader);

            writer.Write(playerData.BidCount);
            writer.Write(playerData.BookCount);
            writer.Write(playerData.TeamBags);
            writer.Write(playerData.TeamScore);

            writer.Write(playerData.playerPosition.x);
            writer.Write(playerData.playerPosition.y);
            writer.Write(playerData.playerPosition.z);

            writer.Write(playerData.cardPosition.x);
            writer.Write(playerData.cardPosition.y);
            writer.Write(playerData.cardPosition.z);

            return stream.ToArray();
        }

        public static PlayerData Deserialize(byte[] bytes)
        {
            PlayerData playerData = new();

            using MemoryStream stream = new(bytes);
            using BinaryReader reader = new(stream);

            var count = reader.ReadInt32();
            playerData.cards = new(count);
            while (count-- > 0)
                playerData.cards.Add(Card.FromJson(reader.ReadString()));

            playerData.Name = reader.ReadString();
            playerData.IsTeamLeader = reader.ReadBoolean();

            playerData.BidCount = reader.ReadInt32();
            playerData.BookCount = reader.ReadInt32();
            playerData.TeamBags = reader.ReadInt32();
            playerData.TeamScore = reader.ReadInt32();

            playerData.playerPosition.x = reader.ReadSingle();
            playerData.playerPosition.y = reader.ReadSingle();
            playerData.playerPosition.z = reader.ReadSingle();

            playerData.cardPosition.x = reader.ReadSingle();
            playerData.cardPosition.y = reader.ReadSingle();
            playerData.cardPosition.z = reader.ReadSingle();

            return playerData;
        }
    }
}