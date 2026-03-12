using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

namespace BigJoker.Api
{
    public class FriendRequestApi : ApiBase
    {
        #region SendFriendRequest

        public class SendFriendRequestData
        {
            public string receiverId;

            public SendFriendRequestData(string receiverId)
            {
                this.receiverId = receiverId;
            }
        }

        public class FriendRequestInner
        {
            public string sender_id { get; set; }
            public string receiver_id { get; set; }
            public string status { get; set; }
            public string _id { get; set; }
            public DateTime created_at { get; set; }
            public DateTime updated_at { get; set; }
            public int __v { get; set; }
        }

        public class SendFriendRequestResponseData : ResponseBase
        {
            public FriendRequestInner ResponseData { get; set; }
        }

        public static void SendFriendRequest(SendFriendRequestData request, Action<bool, SendFriendRequestResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.SendFriendRequest;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => SendFriendRequestHandler(success, data, callback));
        }

        private static void SendFriendRequestHandler(bool success, object data, Action<bool, SendFriendRequestResponseData> callback)
        {
            Debug.Log($"SendFriendRequest Response Data : {data}");
            var response = JsonConvert.DeserializeObject<SendFriendRequestResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"SendFriendRequest Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region AcceptRejectFriendRequest

        public class AcceptRejectFriendRequestData
        {
            public string status;
            public string senderId;

            public AcceptRejectFriendRequestData(string status, string senderId)
            {
                this.status = status;
                this.senderId = senderId;
            }
        }

        public class AcceptRejectFriendRequestResponseData : ResponseBase
        {
            public FriendRequestInner ResponseData { get; set; }
        }

        public static void AcceptRejectFriendRequest(AcceptRejectFriendRequestData request, Action<bool, AcceptRejectFriendRequestResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.AcceptRejectFriendRequest;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => AcceptRejectFriendRequestHandler(success, data, callback));
        }

        private static void AcceptRejectFriendRequestHandler(bool success, object data, Action<bool, AcceptRejectFriendRequestResponseData> callback)
        {
            Debug.Log($"AcceptRejectFriendRequest Response Data : {data}");
            var response = JsonConvert.DeserializeObject<AcceptRejectFriendRequestResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"AcceptRejectFriendRequest Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region RemoveFriend

        public static void RemoveFriend(SendFriendRequestData request, Action<bool, ResponseBase> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.RemoveFriend;
            var json = JsonConvert.SerializeObject(request);
            WebRequest(url, json, (aURL, success, data) => GetRemoveFriendHandler(success, data, callback));
        }

        private static void GetRemoveFriendHandler(bool success, object data, Action<bool, ResponseBase> callback)
        {
            Debug.Log($"RemoveFriendData Response Data : {data}");
            var response = JsonConvert.DeserializeObject<ResponseBase>(data.ToString());

            if (!success)
                Debug.LogError($"RemoveFriendData Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region GetReceivedFriendRequests

        public class FriendInner
        {
            public string name { get; set; }
            public string email { get; set; }
            public string senderId { get; set; }
            public string status { get; set; }
        }

        public class FriendResponseData : ResponseBase
        {
            public List<FriendInner> ResponseData;
        }

        public static void GetReceivedFriendRequests(Action<bool, FriendResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.GetReceivedFriendRequests;
            WebRequestGet(url, (aURL, success, data) => GetReceivedFriendRequestsHandler(success, data, callback));
        }

        private static void GetReceivedFriendRequestsHandler(bool success, object data, Action<bool, FriendResponseData> callback)
        {
            Debug.Log($"GetReceivedFriendRequests Response Data : {data}");
            var response = JsonConvert.DeserializeObject<FriendResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"GetReceivedFriendRequests Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region GetFriendsList

        public static void GetFriendsList(Action<bool, FriendResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.GetFriendsList;
            WebRequestGet(url, (aURL, success, data) => GetFriendsListHandler(success, data, callback));
        }

        private static void GetFriendsListHandler(bool success, object data, Action<bool, FriendResponseData> callback)
        {
            Debug.Log($"GetFriendsList Response Data : {data}");
            var response = JsonConvert.DeserializeObject<FriendResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"GetFriendsList Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion

        #region GetAllFriendData

        public class GetAllFriendDataRequestData
        {
            public string page;
            public string limit;

            public GetAllFriendDataRequestData(string page, string limit)
            {
                this.page = page;
                this.limit = limit;
            }
        }

        public class Data
        {
            public List<object> friends { get; set; }
            public List<object> friendsRequest { get; set; }
            public List<User> users { get; set; }
            public List<object> friendsReqDataRecve { get; set; }
        }

        public class GetAllFriendDataResponseDataInner
        {
            public Data data { get; set; }
            public int limit { get; set; }
            public int page { get; set; }
            public int totalPages { get; set; }
            public int pagingCounter { get; set; }
            public bool hasPrevPage { get; set; }
            public bool hasNextPage { get; set; }
            public int offset { get; set; }
            public int prevPage { get; set; }
            public object nextPage { get; set; }
        }

        public class GetAllFriendDataResponseData : ResponseBase
        {
            public GetAllFriendDataResponseDataInner ResponseData { get; set; }
        }

        public class User
        {
            public string _id { get; set; }
            public string name { get; set; }
            public string email { get; set; }
            public string profile_pic { get; set; }
            public string status { get; set; }
        }

        public static void GetAllFriendData(GetAllFriendDataRequestData request, Action<bool, GetAllFriendDataResponseData> callback)
        {
            const string url = ServiceUrl.BaseApiUrl + ServiceUrl.GetAllFriendData;
            var json = JsonConvert.SerializeObject(request);
            WebRequestGet(url, json, (aURL, success, data) => GetAllFriendDataHandler(success, data, callback));
        }

        private static void GetAllFriendDataHandler(bool success, object data, Action<bool, GetAllFriendDataResponseData> callback)
        {
            Debug.Log($"GetAllFriendData Response Data : {data}");
            var response = JsonConvert.DeserializeObject<GetAllFriendDataResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"GetAllFriendData Error : {response.ResponseMessage}");

            callback?.Invoke(response.succeeded, response);
        }

        #endregion
    }
}