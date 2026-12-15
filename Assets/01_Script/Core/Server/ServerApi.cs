using System.Net;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace _01_Script.Core.Server
{
    // 게임 API 서버에 요청을 보내고 응답(ServerResponse)를 반환하는 정적 클래스
    public static class ServerApi
    {
        private const string BaseUrl = "http://127.0.0.1:8000";

        public async static Task<ServerResponse> Get(string path)
        {
            // 주소와 경로를 합쳐서 최종 주소를 만든다
            string finalUrl = BaseUrl + path;

            // 2. Get 요청을 보낸다

            using (UnityWebRequest request = UnityWebRequest.Get(finalUrl))
            {
                // 3. 요청을 보낸다 (비동기 함수이므로 기다려야한다)
                await request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"서버 요청에 실패했습니다.:{path}, {request.error}");
                }

                return new ServerResponse(request.responseCode, request.downloadHandler.text);
            }

        }
    }
}