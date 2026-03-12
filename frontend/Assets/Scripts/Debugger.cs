using System.Text;
using BigJoker.Data;
using Photon.Pun;
using UnityEngine;

namespace BigJoker
{
    public class Debugger : MonoBehaviour
    {
        private readonly string separator = new('-', 50);

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                PrintInfo();
        }

        private void PrintInfo()
        {
            Debug.Log($"UserId : {ProfileData.Instance.UserId}");
            Debug.Log(separator);
            Debug.Log($"Round Trip Time : {PhotonNetwork.GetPing()}");
            Debug.Log($"Region : {PhotonNetwork.CloudRegion}");
            Debug.Log($"Client : {PhotonNetwork.NickName}, User Id : {PhotonNetwork.LocalPlayer.UserId?.Substring(0, 5)}");
            Debug.Log($"Master Client : {PhotonNetwork.MasterClient?.NickName}, User Id : {PhotonNetwork.MasterClient?.UserId?.Substring(0, 5)}");
            Debug.Log($"Client Index : {GameData.Instance.MyIndex}");
            Debug.Log($"Current Lobby : {PhotonNetwork.CurrentLobby}");
            Debug.Log($"Current Room : {PhotonNetwork.CurrentRoom}");

            LogAllPlayers();
            PrintTurnSequence();

            Debug.Log(separator);
        }

        private static void LogAllPlayers()
        {
            var players = new StringBuilder(4);
            foreach (var player in PhotonNetwork.PlayerList)
                players.Append($"Player Name : {player.NickName}, Is InActive : {player.IsInactive} | ");

            if (players.Length > 0)
                players.Remove(players.Length - 2, 2);

            Debug.Log($"Players : {players}");
        }

        private static void PrintTurnSequence()
        {
            var sequence = new StringBuilder(4);

            foreach (var s in GameData.Instance.TurnSequence)
                sequence.Append($"{s} | ");

            sequence.Remove(sequence.Length - 1, 1);
            Debug.Log($"Turn Sequence : {sequence}");
        }
    }
}