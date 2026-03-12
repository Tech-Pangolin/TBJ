using System;
using BigJoker.Networking;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace BigJoker.Data
{
    public class AcknowledgementHandler : EventReceiver
    {
        public event Action<RaiseEventCode> AcknowledgementReceived;
        public event Action<RaiseEventCode> AcknowledgementTimeout;

        public bool waiting = false;

        private Timer timer;
        private RaiseEventCode code;

        public AcknowledgementHandler(RaiseEventCode code, int interval = 10000)
        {
            waiting = true;
            this.code = code;
            StartReceivingEvents();

            timer = new Timer(interval);
            timer.Elapsed += () =>
            {
                Debug.Log($"Acknowledgement Timeout for event code : {code}");
                AcknowledgementTimeout?.Invoke(code);
                StopReceivingEvents();
                timer.Dispose();
            };

            timer.Start();
        }

        private void OnAcknowledgementReceived(RaiseEventCode code)
        {
            Debug.Log($"Acknowledgement Received for event code : {code}");
            timer.Stop();
            AcknowledgementReceived?.Invoke(code);
            StopReceivingEvents();
            timer.Dispose();
        }

        public static void SendAcknowledgementRaiseEvent(RaiseEventCode code, int actorNo)
        {
            RaiseEventOptions raiseEventOptions = new RaiseEventOptions
            {
                TargetActors = new[] { actorNo }
            };

            object content = code;

            Debug.Log($"Acknowledgement sent to Player {NetworkManager.GetPlayerWithActorNo(actorNo).NickName}");

            PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendAcknowledgementEventCode, content, raiseEventOptions, SendOptions.SendReliable);
        }

        protected override void OnEvent(EventData photonEvent)
        {
            var eventCode = (RaiseEventCode)photonEvent.Code;

            //switch(eventCode)
            //{
            //    case RaiseEventCode.SendAcknowledgementEventCode:
            //        Debug.Log($"Ack Received : {this.code} == {code} => {this.code == code}");
            //        if (this.code == code)
            //            //todo: fix multiple calls to this when there are quick rejoins |. solution: stop timer on disconnection
            //            OnAcknowledgementReceived(code);
            //        break;
            //}

            if (eventCode is RaiseEventCode.SendAcknowledgementEventCode)
            {
                var code = (RaiseEventCode)photonEvent.CustomData;

                Debug.Log($"Ack Received : {this.code} == {code} => {this.code == code}");
                if (this.code == code)
                    //todo: fix multiple calls to this when there are quick rejoins |. solution: stop timer on disconnection
                    OnAcknowledgementReceived(code);
            }


        }
    }
}