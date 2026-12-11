using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버에 GET 요청을 보내 출석 보상 표 CSV를 받아 오는 저장소 클래스
public class HttpAttendanceRewardRepository : IAttendanceRewardRepository
{
    private readonly string _url;

    public HttpAttendanceRewardRepository(string url)
    {
        // 요청 주소 보관
        _url = url;
    }

    public async Task<string> LoadCsvAsync()
    {
        // 요청을 보내고 응답 기다림
        using UnityWebRequest request = UnityWebRequest.Get(_url);
        await request.SendWebRequest();

        // 실패하면 이유를 담아 예외
        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new InvalidOperationException($"출석 보상 표를 받지 못했다. {_url} {request.responseCode} {request.error}");
        }

        // 응답 본문 돌려줌
        return request.downloadHandler.text;
    }
}
