using System;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

namespace BigJoker.Api
{
    public class VideoApi : ApiBase
    {
        public class GetTokenResponseData : ResponseBase
        {
            public string rtcToken;
        }

        public class GetTokenRequestData
        {
            public string channelName;
            public string uid;

            public GetTokenRequestData(string channelName, string uid)
            {
                this.channelName = channelName;
                this.uid = uid;
            }
        }

        public static void GetToken(GetTokenRequestData request, Action<GetTokenResponseData> callback)
        {
            var url = $"{ServiceUrl.BaseServerUrl}{ServiceUrl.GetToken}/{request.channelName}/{request.uid}";
            WebRequestGet(url, (aURL, success, data) => GetTokenHandler(success, data, callback));
        }

        private static void GetTokenHandler(bool success, object data, Action<GetTokenResponseData> callback)
        {
            Debug.Log($"GetToken Response Data : {data}");
            var response = JsonConvert.DeserializeObject<GetTokenResponseData>(data.ToString());

            if (!success)
                Debug.LogError($"GetToken Error : {response.ResponseMessage}");

            callback?.Invoke(response);
        }
    }
}