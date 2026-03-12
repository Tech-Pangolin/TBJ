using System;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

namespace BigJoker.Api
{
    public class GameApi : ApiBase
    {
        #region StartGame

        public class StartGameRequestData
        {
            public string gameCode;
        }

        public class StartGameResponseData : ResponseBase
        {
            public string ResponseData;
        }

        public static void StartGame(StartGameRequestData requestData, Action<bool, StartGameResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.StartGame;
            var json = JsonConvert.SerializeObject(requestData);
            WebRequest(url, json, (aURL, success, data) => StartGameHandler(success, data, callback));
        }

        private static void StartGameHandler(bool success, object data, Action<bool, StartGameResponseData> callback)
        {
            Debug.Log($"StartGame Response Data : {data}");
            var response = JsonConvert.DeserializeObject<StartGameResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"StartGame Error :{response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region GetMatchRoomCode

        public class GetMatchRoomCodeRequestData
        {
            public string teamMate_id;

            public GetMatchRoomCodeRequestData(string teamMateID)
            {
                teamMate_id = teamMateID;
            }
        }

        public class GetMatchRoomCodeResponseData : ResponseBase
        {
            public class GetMatchRoomCodeResponseDataInner
            {
                public string gameCode;
            }

            public GetMatchRoomCodeResponseDataInner ResponseData;
        }


        public static void GetMatchRoomCode(GetMatchRoomCodeRequestData requestData, Action<bool, GetMatchRoomCodeResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.GetMatchRoomCode;
            var json = JsonConvert.SerializeObject(requestData);
            WebRequest(url, json, (url, success, data) => GetMatchRoomCodeHandler(success, data, callback));
        }

        private static void GetMatchRoomCodeHandler(bool success, object data, Action<bool, GetMatchRoomCodeResponseData> callback)
        {
            Debug.Log($"GetMatchRoomCode Response Data : {data}");
            var response = JsonConvert.DeserializeObject<GetMatchRoomCodeResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"GetMatchRoomCode Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region DestroyRoom

        public class DestroyRoomRequest
        {
            public string game_code;

            public DestroyRoomRequest(string gameCode)
            {
                game_code = gameCode;
            }
        }
        
        public class DestroyRoomResponse : ResponseBase
        {
            
        }
        public static void DestroyRoom(DestroyRoomRequest request, Action<bool, DestroyRoomResponse> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.DestroyRoom;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => HandleDestroyRoom(success, data, callback));
        }

        private static void HandleDestroyRoom(bool aSuccess, object aData, Action<bool, DestroyRoomResponse> callback)
        {
            var response = JsonConvert.DeserializeObject<DestroyRoomResponse>(aData.ToString());
            callback?.Invoke(aSuccess, response);
        }

        #endregion

        #region GetPrivateMatchRoomCode

        public class GetPrivateMatchRoomCodeRequestData
        {
            public string teamMate_id1;
            public string teamMate_id2;
            public string teamMate_id3;

            public GetPrivateMatchRoomCodeRequestData(string teamMateID1, string teamMateID2, string teamMateID3)
            {
                teamMate_id1 = teamMateID1;
                teamMate_id2 = teamMateID2;
                teamMate_id3 = teamMateID3;
            }
        }

        public static void GetPrivateMatchRoomCode(GetPrivateMatchRoomCodeRequestData requestData, Action<bool, GetMatchRoomCodeResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.GetPrivateMatchRoomCode;
            var json = JsonConvert.SerializeObject(requestData);
            WebRequest(url, json, (url, success, data) => GetMatchRoomCodeHandler(success, data, callback));
        }

        private static void GetPrivateMatchRoomCodeHandler(bool success, object data, Action<bool, GetMatchRoomCodeResponseData> callback)
        {
            Debug.Log($"GetPrivateMatchRoomCode Response Data : {data}");
            var response = JsonConvert.DeserializeObject<GetMatchRoomCodeResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"GetPrivateMatchRoomCode Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region EndGame

        public class EndGameRequestData
        {
            public string winner_id;
            public string gameCode;
            public string winningAmount;

            public EndGameRequestData(string gameCode, string winningAmount, string winnerID)
            {
                this.gameCode = gameCode;
                this.winningAmount = winningAmount;
                winner_id = winnerID;
            }
        }

        public class EndGameResponseData : ResponseBase
        {
            public string ResponseData;
        }

        public static void EndGame(EndGameRequestData requestData, Action<bool, EndGameResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.EndGame;
            var json = JsonConvert.SerializeObject(requestData);
            WebRequest(url, json, (aURL, success, data) => EndGameHandler(success, data, callback));
        }

        private static void EndGameHandler(bool success, object data, Action<bool, EndGameResponseData> callback)
        {
            Debug.Log($"EndGame Response Data : {data}");
            var response = JsonConvert.DeserializeObject<EndGameResponseData>(data.ToString());
            if (!success)
                Debug.LogError($"EndGame Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region SearchUser

        public class SearchUserRequestData
        {
            public string username;
            public int limit;
            public int page;

            public SearchUserRequestData(string username, int limit, int page)
            {
                this.username = username;
                this.limit = limit;
                this.page = page;
            }
        }

        public class SearchUserData
        {
            public string _id { get; set; }
            public string name { get; set; }
            public string email { get; set; }
            public string profile_pic { get; set; }
            public string status { get; set; }
            public bool friend_status { get; set; }
        }

        public class SearchUserResponseData : ResponseBase
        {
            public class SearchUserInner
            {
                public SearchUserData[] users;
            }

            public SearchUserInner ResponseData;
        }

        public static void SearchUser(SearchUserRequestData requestData, Action<bool, SearchUserResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.SearchUser;
            var json = JsonConvert.SerializeObject(requestData);
            WebRequest(url, json, (aURL, success, data) => SearchUserHandler(success, data, callback));
        }

        private static void SearchUserHandler(bool success, object data, Action<bool, SearchUserResponseData> callback)
        {
            Debug.Log($"SearchUser Response Data : {data}");
            var response = JsonConvert.DeserializeObject<SearchUserResponseData>(data.ToString());
            if (!success)
                Debug.LogError($"SearchUser Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region UpdateDeviceId

        public class UpdateDeviceIdRequestData
        {
            public string device_id;

            public UpdateDeviceIdRequestData(string device_id)
            {
                this.device_id = device_id;
            }
        }

        public static void UpdateDeviceId(UpdateDeviceIdRequestData requestData, Action<bool, ResponseBase> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.UpdateDeviceId;
            var json = JsonConvert.SerializeObject(requestData);
            WebRequest(url, json, (aURL, success, data) => UpdateDeviceIdHandler(success, data, callback));
        }

        private static void UpdateDeviceIdHandler(bool success, object data, Action<bool, ResponseBase> callback)
        {
            Debug.Log($"UpdateDeviceId Response Data : {data}");
            var response = JsonConvert.DeserializeObject<ResponseBase>(data.ToString());
            if (!success)
                Debug.LogError($"UpdateDeviceId Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion
    }
}