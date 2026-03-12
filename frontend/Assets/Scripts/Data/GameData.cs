using System;
using System.Collections.Generic;
using System.IO;
using ExitGames.Client.Photon;
using Photon.Pun;
using Webmobril.Cards;

namespace BigJoker.Data
{
    public class GameData
    {
        public static GameData Instance { get; private set; }

        #region Global Data

        public GameMode GameMode;
        public int CurrentPlayerTurnIndex = -1;
        public string[] TurnSequence;
        public bool[] seatAvailable;

        // Match Data
        public GameplayType GameplayType;
        public List<Card> AllCards { get; set; }
        public List<(int index, Card card)> PlayedCards { get; set; }
        public List<PlayerData> Players { get; set; }

        public int FirstPlayerIndex { get; set; } = -1;

        public int Team02Bags { get; set; }
        public int Team13Bags { get; set; }

        public int Team02Score { get; set; }
        public int Team13Score { get; set; }
        public int Score { get; set; }

        #endregion

        #region Local Data

        public string CurrentStateName = "";
        public string CurrentRoomId { get; set; } = "";

        public string PartnerRoomId { get; set; } = "";
        public string MatchRoomId { get; set; } = "";

        public string CurrentLobbyName { get; set; } = "";

        public bool IsRoomOwner = false;

        public int IndexOfTeamThatWon13Books
        {
            get
            {
                if (Players[0].BookCount + Players[2].BookCount >= 13)
                    return 0;
                if (Players[1].BookCount + Players[3].BookCount >= 13)
                    return 1;

                return -1;
            }
        }

        public int IndexOfTeamThatBidAndWon10Books
        {
            get
            {
                if (Players[0].BidCount + Players[2].BidCount >= 10 && Players[0].BookCount + Players[2].BookCount >= 10)
                    return 0;
                if (Players[1].BidCount + Players[3].BidCount >= 10 && Players[1].BookCount + Players[3].BookCount >= 10)
                    return 1;

                return -1;
            }
        }

        public bool IsSeatAvailable(int i) => seatAvailable[i];

        public bool IsAnySeatAvailable
        {
            get
            {
                foreach (var a in seatAvailable)
                    if (a == true)
                        return true;

                return false;
            }
        }

        public int MyIndex
        {
            get
            {
                var i = Array.FindIndex(TurnSequence, id => id == PhotonNetwork.LocalPlayer.UserId);
                i = i < 0 ? 0 : i;
                return i;
            }
        }

        public PlayerData MyPlayerData => Players[MyIndex];

        public int PartnerIndex => GetPartnerIndex(MyIndex);

        public int GetPartnerIndex(int index) => (index + 2) % Players.Count;

        public PlayerData PartnerPlayerData => Players[PartnerIndex];
        public string PartnerUserId => TurnSequence[PartnerIndex];

        public bool IsInRoom => CurrentRoomId != null;
        public bool IsInMatchRoom => IsInRoom && CurrentRoomId == MatchRoomId;
        public bool IsMatchStarted => IsInMatchRoom && Score > 0;


        // public float MatchRoomJoinTime;
        // public string VideoToken { get; set; }

        public static bool SyncingGameData = false;
        public static bool IsInternetConnected = true;

        #endregion

        private GameData(bool keepTurnSequenceData)
        {
            TurnSequence = new string[4];
            Players = new List<PlayerData>
            {
                new(),
                new(),
                new(),
                new()
            };

            seatAvailable = new bool[4];
            Array.Fill(seatAvailable, true);
            AllCards = new();
            PlayedCards = new();

            if (Instance != null && keepTurnSequenceData)
                InitializeOnKeepTurnSequenceData();
            else
                Array.Fill(TurnSequence, "");
        }

        public static void Register()
        {
            PhotonPeer.RegisterType(typeof(GameData), 1, Serialize, DeSerialize);
        }

        public static void Create(bool keepTurnSequenceData = false)
        {
            // if (Instance != null && keepTurnSequenceData)
            //     Debug.LogWarning("Creating New GameData. You should destroy before creating new Game Data");

            Instance = new GameData(keepTurnSequenceData);
        }

        public static void Overwrite(GameData gameData)
        {
            Instance = gameData;
        }

        public static void Destroy()
        {
            Instance = null;
        }

        public static void Save()
        {
        }

        public static void Load()
        {
        }

        private void InitializeOnKeepTurnSequenceData()
        {
            Array.Copy(Instance.TurnSequence, TurnSequence, 4);

            // Copied player data.
            for (int i = 0; i < Instance.Players.Count; i++)
            {
                Players[i].Name = Instance.Players[i].Name;
                Players[i].IsTeamLeader = Instance.Players[i].IsTeamLeader;
            }

            CurrentStateName = Instance.CurrentStateName;
            CurrentRoomId = Instance.CurrentRoomId;
            PartnerRoomId = Instance.PartnerRoomId;
            MatchRoomId = Instance.MatchRoomId;
            CurrentLobbyName = Instance.CurrentLobbyName;
        }

        public static byte[] Serialize(object data)
        {
            using MemoryStream stream = new();
            using BinaryWriter writer = new(stream);

            writer.Write((byte)Instance.GameMode);
            writer.Write((Instance.CurrentStateName));
            writer.Write(Instance.CurrentPlayerTurnIndex);

            writer.Write(Instance.TurnSequence.Length);
            foreach (var userId in Instance.TurnSequence)
                writer.Write(userId);

            writer.Write((byte)Instance.GameplayType);

            writer.Write(Instance.AllCards.Count);
            foreach (var card in Instance.AllCards)
                writer.Write(Card.ToSerializedJson(card));

            writer.Write(Instance.PlayedCards.Count);
            foreach (var (index, card) in Instance.PlayedCards)
            {
                writer.Write(index);
                writer.Write(Card.ToSerializedJson(card));
            }

            writer.Write(Instance.Players.Count);
            foreach (var player in Instance.Players)
            {
                var serializedPlayer = PlayerData.Serialize(player);
                writer.Write(serializedPlayer.Length);
                writer.Write(serializedPlayer);
            }

            writer.Write(Instance.FirstPlayerIndex);
            writer.Write(Instance.Team02Bags);
            writer.Write(Instance.Team13Bags);

            writer.Write(Instance.Team02Score);
            writer.Write(Instance.Team13Score);
            writer.Write(Instance.Score);

            writer.Write(Instance.CurrentRoomId);
            writer.Write(Instance.PartnerRoomId);
            writer.Write(Instance.MatchRoomId);
            writer.Write(Instance.CurrentLobbyName);
            return stream.ToArray();
        }

        public static object DeSerialize(byte[] gameData)
        {
            using MemoryStream stream = new(gameData);
            using BinaryReader reader = new(stream);

            Instance = new GameData(false);
            Instance.GameMode = (GameMode)reader.ReadByte();
            Instance.CurrentStateName = reader.ReadString();
            Instance.CurrentPlayerTurnIndex = reader.ReadInt32();
            var count = reader.ReadInt32();
            while (count-- > 0)
                Instance.TurnSequence[Instance.TurnSequence.Length - count - 1] = reader.ReadString();

            Instance.GameplayType = (GameplayType)reader.ReadByte();

            count = reader.ReadInt32();
            while (count-- > 0)
                Instance.AllCards.Add(Card.FromJson(reader.ReadString()));

            count = reader.ReadInt32();
            while (count-- > 0)
                Instance.PlayedCards.Add((reader.ReadInt32(), Card.FromJson(reader.ReadString())));

            count = reader.ReadInt32();
            Instance.Players.Clear();
            while (count-- > 0)
            {
                var bytesToRead = reader.ReadInt32();
                var serializedPlayer = reader.ReadBytes(bytesToRead);
                var player = PlayerData.Deserialize(serializedPlayer);
                Instance.Players.Add(player);
            }

            Instance.FirstPlayerIndex = reader.ReadInt32();
            Instance.Team02Bags = reader.ReadInt32();
            Instance.Team13Bags = reader.ReadInt32();

            Instance.Team02Score = reader.ReadInt32();
            Instance.Team13Score = reader.ReadInt32();
            Instance.Score = reader.ReadInt32();

            Instance.CurrentRoomId = reader.ReadString();
            Instance.PartnerRoomId = reader.ReadString();
            Instance.MatchRoomId = reader.ReadString();

            Instance.CurrentLobbyName = reader.ReadString();
            return Instance;
        }
    }
}