using ExitGames.Client.Photon;
using Photon.Pun;

namespace BigJoker.Networking
{
    public abstract class EventReceiver
    {
        public void StartReceivingEvents()
        {
            PhotonNetwork.NetworkingClient.EventReceived += OnEvent;
        }

        public void StopReceivingEvents()
        {
            PhotonNetwork.NetworkingClient.EventReceived -= OnEvent;
        }

        protected virtual void OnEvent(EventData photonEvent)
        {
        }
    }
}