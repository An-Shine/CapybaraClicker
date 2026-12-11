using System.Collections;
using TMPro;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;
using System.Threading.Tasks;

// 목표 : 웹(HTTP) 서버가 제공해주는 텍스트를 받아온다

public class UI_Calculate : MonoBehaviour
{
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }
    [FormerlySerializedAs("url")]
    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";     // 특정 데이터가 있는 주소
    [FormerlySerializedAs("number1Input")]
    [SerializeField] private TMP_InputField _number1Input;
    [FormerlySerializedAs("number2Input")]
    [SerializeField] private TMP_InputField _number2Input;
    [FormerlySerializedAs("addButton")]
    [SerializeField] private Button _addButton;
    [FormerlySerializedAs("subButton")]
    [SerializeField] private Button _subButton;
    [FormerlySerializedAs("mulButton")]
    [SerializeField] private Button _mulButton;
    [FormerlySerializedAs("divButton")]
    [SerializeField] private Button _divButton;
    [FormerlySerializedAs("resultText")]
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start()
    {
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));
    }

    private async void OnOperationButtonClick(OperationType type)
    {
        int number1 = int.Parse(_number1Input.text);
        int number2 = int.Parse(_number2Input.text);

        // 1. 결과값을 네트워크로 받아오고
        string result = await GetCalculate(number1, number2, type);

        // 2. 그 결과값을 UI에 적용하고싶다.
        _resultText.text = result;
    }
    private async Task<string> GetCalculate(int number1, int number2, OperationType type)
    {
        // HTTP (Hyper Text Transfer Protocol, 문자열 전송 약속) 웹서버는
        // 요청(Request)을 보내면
        // 응답(Response)을 주는 약속을 가지고 있다

        // 매개변수 파라미터
        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 1. 주소로 보낼 요청 객체를 만든다
        UnityWebRequest request = UnityWebRequest.Get(finalUrl);

        // 2. 요청을 보낸다. 응답을 비동기로 기다린다
        await request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인한다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다 : {request.error}, {request.error}");
            return null;
        }

        // HTTP 요청에 대한 응답코드 확인
        // 성공 : 200번대
        // 나의 실패 : 400번대
        // 너의 실패 : 500번대
        Debug.Log(request.responseCode);

        // 응답의 데이터를 확인한다
        Debug.Log(request.downloadHandler.text);

        return request.downloadHandler.text;
    }
}