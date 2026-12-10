using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;

// 목표 : 웹(HTTP) 서버가 제공해주는 텍스트를 받아온다

public class ImageRequestTest : MonoBehaviour
{
    [FormerlySerializedAs("url")]
    [SerializeField] private string _url = "https://www.google.com/";     // 특정 데이터가 있는 주소
    [SerializeField] private RawImage _rawImage;

    private void Start()
    {
        StartCoroutine(GetTexture());
    }
    private IEnumerator GetTexture()
    {
        // HTTP (Hyper Text Transfer Protocol, 문자열 전송 약속) 웹서버는
        // 요청(Request)을 보내면
        // 응답(Response)을 주는 약속을 가지고 있다

        // 1. 주소로 보낼 요청 객체를 만든다
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url);

        // 2. 요청을 보낸다. 응답을 비동기로 기다린다
        yield return request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인한다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스쳐를 받지 못했습니다 : {request.error}, {request.error}");
            yield break;
        }

        // 응답의 데이터를 확인한다
        _rawImage.texture = DownloadHandlerTexture.GetContent(request);

        // 텍스쳐의 크기에 맞게 이미지 크기 변경
        _rawImage.SetNativeSize();
    }
}
