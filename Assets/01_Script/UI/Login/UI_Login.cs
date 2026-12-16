using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면의 입력 칸과 안내 글을 들고 로그인 버튼을 이어 주는 UI 클래스
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private UI_LoginFailPopup _loginFailPopup;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private const string GameSceneName = "GameScene";

    // 로딩이 시작됐는지 나타내 중복 로드를 막음
    private bool _isLoading;

    private readonly LogInOrRegisterUseCase _logInOrRegister = new LogInOrRegisterUseCase();
    private readonly ISpecification<string> _emailSpec = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpec = new PasswordSpecification();

    private void Start()
    {
        // 안내 글을 비워 둠
        _messageText.text = string.Empty;

        // 입력 전에는 로그인 버튼을 꺼 둠
        _loginButton.interactable = false;

        // 두 입력 칸의 값 변경과 로그인 버튼 클릭을 구독
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 입력 칸 값 변경과 로그인 버튼 클릭 구독을 해제
        _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private void OnInputChanged(string _)
    {
        // 이메일부터 차례로 명세를 검사해 처음 틀린 쪽의 이유를 안내 글에 보임
        bool isEmailValid = _emailSpec.IsSatisfiedBy(_emailInput.text);
        bool isPasswordValid = _passwordSpec.IsSatisfiedBy(_passwordInput.text);
        if (!isEmailValid)
        {
            _messageText.text = _emailSpec.ErrorMessage;
        }
        else if (!isPasswordValid)
        {
            _messageText.text = _passwordSpec.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 둘 다 맞을 때만 로그인 버튼을 켬
        _loginButton.interactable = isEmailValid && isPasswordValid;
    }

    private async void OnLoginButtonClicked()
    {
        // 이미 불러오는 중이면 끝냄
        if (_isLoading)
        {
            return;
        }

        // 로그인부터 데이터 로드가 끝날 때까지 입력 잠금
        SetLoading(true);

        // 두 칸의 글자를 유스케이스에 넘겨 가입이나 로그인을 처리
        string email = _emailInput.text;
        AuthResult result = await _logInOrRegister.Execute(email, _passwordInput.text);

        // 성공이면 안내 글과 Console에 남김
        if (result.IsSuccess)
        {
            _messageText.text = $"로그인 성공! {email}";
            Debug.Log(_messageText.text);
            try
            {
                // 서버에서 플레이어 데이터를 불러옴
                await PlayerDataManager.Instance.LoadAsync();

                // 로딩 화면을 보이며 게임 씬을 불러옴
                StartCoroutine(LoadGameScene());
            }
            catch (Exception e)
            {
                // 실패 원인을 Console에 남김
                Debug.LogException(e);

                // 실패를 안내하고 재시작 팝업을 띄움, 입력은 잠근 채 유지
                _messageText.text = "데이터를 불러오지 못했습니다. 다시 시도해주세요.";
                _loginFailPopup.Open();
            }
            return;
        }

        // 실패면 이유를 한국어로 안내 글에 보여 줌
        _messageText.text = result.FailReason switch
        {
            AuthFailReason.AccountNotFound => "가입되지 않은 계정입니다.",
            AuthFailReason.WrongPassword => "비밀번호가 맞지 않습니다.",
            AuthFailReason.EmailAlreadyExists => "이미 가입된 이메일입니다.",
            _ => "로그인에 실패했습니다.",
        };

        // 다시 시도할 수 있게 입력 잠금 해제
        SetLoading(false);
    }

    private IEnumerator LoadGameScene()
    {
        // 로그인 패널을 끄고 로딩 패널을 켬
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // 게임 씬을 비동기로 불러오기 시작
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 끝날 때까지 매 프레임 진행률을 슬라이더와 글자로 보임, progress는 0.9에서 멈추므로 0.9를 100%로 환산
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            _progressSlider.value = progress;
            _progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
            yield return null;
        }
    }

    private void SetLoading(bool isLoading)
    {
        // 처리 중인지 기억해 중복 클릭 방지
        _isLoading = isLoading;

        // 처리 중에는 입력 칸과 로그인 버튼 잠금
        _emailInput.interactable = !isLoading;
        _passwordInput.interactable = !isLoading;
        _loginButton.interactable = !isLoading;
    }
}
