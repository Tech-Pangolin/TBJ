using System.Collections.Generic;
using Agora.Rtc;
using BigJoker.Api;
using BigJoker.Data;
using BigJoker.DebugUtils;
using BigJoker.Store;
using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.Video
{
    public class VideoEventHandler : IRtcEngineEventHandler
    {
        public override void OnJoinChannelSuccess(RtcConnection connection, int elapsed)
        {
            Debug.Log($"Joining Channel Success : {connection.channelId}");
            VideoHandler.ShowUser((uint)GameData.Instance.MyIndex + 1);
        }

        public override void OnUserJoined(RtcConnection connection, uint uid, int elapsed)
        {
            Debug.Log($"Remote User Joined Uid : {uid}");
            VideoHandler.ShowUser(uid);
        }


        public override void OnUserOffline(RtcConnection connection, uint uid, USER_OFFLINE_REASON_TYPE reason)
        {
        }

        public override void OnLeaveChannel(RtcConnection connection, RtcStats stats)
        {
        }

        public override void OnRemoteVideoStateChanged(RtcConnection connection, uint remoteUid, REMOTE_VIDEO_STATE state, REMOTE_VIDEO_STATE_REASON reason, int elapsed)
        {
            VideoHandler.UpdateVideo(remoteUid, state);
        }
    }

    public enum VideoState
    {
        InfoState,
        GameplayState
    }

    public class VideoHandler
    {
        private const string appId = "5882252ae43a4d3dbba93cdfb25992a8";/*"b7f30221fd5c40768f36ec1b08da5f70";*/
        private static string channelName = string.Empty;
        private static string token = string.Empty;
        private static uint uid;

        private static IRtcEngine rtcEngine;
        private static VideoEventHandler eventHandler;
        private VideoState VideoState { get; set; } = VideoState.InfoState;
        private static VideoSurface[] videoSurfaces;

        private static HashSet<int> videoIndices = new(4);


        #region Configure

        public static void Configure()
        {
            if (rtcEngine is null)
                SetupIRtcEngine();

            if (eventHandler is null)
                SetupEventHandler();
        }

        private static void SetupIRtcEngine()
        {
            rtcEngine = RtcEngine.CreateAgoraRtcEngine();
            var context = new RtcEngineContext();
            context.appId = appId;
            context.channelProfile = CHANNEL_PROFILE_TYPE.CHANNEL_PROFILE_COMMUNICATION;
            context.audioScenario = AUDIO_SCENARIO_TYPE.AUDIO_SCENARIO_DEFAULT;
            rtcEngine.Initialize(context);

            #region Lower The Video Quality

            //todo : Delete if there is any change in aspect ratio or if the quality is degraded too much

            var config = new VideoEncoderConfiguration()
            {
                degradationPreference = DEGRADATION_PREFERENCE.MAINTAIN_FRAMERATE
            };

            rtcEngine.SetVideoEncoderConfiguration(config);

            rtcEngine.SetDualStreamMode(SIMULCAST_STREAM_MODE.ENABLE_SIMULCAST_STREAM);
            rtcEngine.SetRemoteDefaultVideoStreamType(VIDEO_STREAM_TYPE.VIDEO_STREAM_LOW);

            #endregion
        }

        private static void SetupEventHandler()
        {
            eventHandler = new VideoEventHandler();
            rtcEngine.InitEventHandler(eventHandler);
        }

        #endregion

        public static void AddVideoSurfaces(VideoSurface[] videoSurfaces)
        {
            VideoHandler.videoSurfaces = videoSurfaces;
        }

        public static void GetAndJoinChannel()
        {
            uid = (uint)(GameData.Instance.MyIndex + 1);

            //if (Memory.isPlayWithBot)
            //    uid = (uint)(PhotonNetwork.IsMasterClient ? 1 : 2);

            GameData.Instance.MatchRoomId = PhotonNetwork.CurrentRoom.Name;

            DevDebug.Log($" Video call joining >>>> Room : {GameData.Instance.MatchRoomId}  :: uid {uid}", DebugColor.Magenta);

            VideoApi.GetToken(new(GameData.Instance.MatchRoomId, uid.ToString()), (data) =>
            {
                token = data.rtcToken;
                channelName = GameData.Instance.MatchRoomId;
                JoinChannel();
            });
        }

        public static void JoinChannel()
        {
            rtcEngine.EnableVideo();
            rtcEngine.SetClientRole(CLIENT_ROLE_TYPE.CLIENT_ROLE_BROADCASTER);
            rtcEngine.JoinChannel(token, channelName, "", uid);
        }

        public static void Leave()
        {
            rtcEngine.LeaveChannel();
            rtcEngine.DisableVideo();
        }

        public static void UpdateVideoSurfaces()
        {
            for (uint i = 1; i <= videoSurfaces.Length; i++)
            {
                if (videoIndices.Contains((int)i - 1))
                    videoSurfaces[i - 1].GetComponent<RawImage>().color = Color.white;
                else
                    videoSurfaces[i - 1].GetComponent<RawImage>().color = Color.black;
                ShowUser(i);
            }
        }

        public static void ShowUser(uint uid)
        {
            var index = (int)(uid - 1);
            var userIndex = (uint)GetRemoteUserIndex(index);

            if (userIndex == 0)
                videoSurfaces[userIndex].SetForUser(0, channelName, VIDEO_SOURCE_TYPE.VIDEO_SOURCE_CAMERA);
            else
            {
                if (Memory.isOrder)
                    userIndex = 1;

                videoSurfaces[userIndex].SetForUser(uid, channelName, VIDEO_SOURCE_TYPE.VIDEO_SOURCE_REMOTE);
                Debug.Log($"remote User SetForUser Called Uid : {uid}");
                rtcEngine.SetRemoteVideoStreamType(userIndex, VIDEO_STREAM_TYPE.VIDEO_STREAM_LOW);
            }

            videoSurfaces[userIndex].SetEnable(true);
        }

        private static int GetRemoteUserIndex(int index)
        {
            return (index - GameData.Instance.MyIndex + GameData.Instance.Players.Count) % GameData.Instance.Players.Count;
        }

        public static void UpdateVideo(uint uid, REMOTE_VIDEO_STATE state)
        {
            
            var index = (int)(uid - 1);
            var remoteUserIndex = GetRemoteUserIndex(index);

            if (Memory.isOrder)
                remoteUserIndex = 1;

            Debug.Log($"Updating video for Remote UID : {uid} {remoteUserIndex}");

            if (state is REMOTE_VIDEO_STATE.REMOTE_VIDEO_STATE_STOPPED or REMOTE_VIDEO_STATE.REMOTE_VIDEO_STATE_FROZEN or REMOTE_VIDEO_STATE.REMOTE_VIDEO_STATE_FAILED)
            {
                videoIndices.Remove(remoteUserIndex);
                videoSurfaces[remoteUserIndex].GetComponent<RawImage>().color = Color.black;
                videoSurfaces[remoteUserIndex].SetEnable(false);
            }
            else
            {
                videoIndices.Add(remoteUserIndex);
                videoSurfaces[remoteUserIndex].GetComponent<RawImage>().color = Color.white;
                videoSurfaces[remoteUserIndex].SetEnable(true);
            }
        }

        public static void MuteAudio(bool isMute)
        {
            SettingData.IsAudioMute = isMute;
            rtcEngine.MuteLocalAudioStream(isMute);
        }

        public static void MuteVideo(bool isMute)
        {
            SettingData.IsVideoMute = isMute;
            rtcEngine.EnableLocalVideo(!isMute);
        }
    }
}