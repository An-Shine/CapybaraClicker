// 서버 응답의 상태 코드와 본문을 담는 클래스
public class ServerResponse
{
    public long StatusCode { get; }
    public string Body { get; }

    public bool IsSuccess => 200 <= StatusCode && StatusCode < 300;

    public ServerResponse(long statusCode, string body)
    {
        // 받은 값을 그대로 저장
        StatusCode = statusCode;
        Body = body;
    }
}
