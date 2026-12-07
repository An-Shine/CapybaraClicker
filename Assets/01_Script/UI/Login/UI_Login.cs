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
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private const string GameSceneName = "GameScene";

    // 로딩이 시작됐는지 나타내 중복 로드를 막음
    private bool _isLoading;

    private readonly LogInOrRegisterUseCase _logInOrRegister = new LogInOrRegisterUseCase();

    private void Start()
    {
        // 안내 글을 비워 둠
        _messageText.text = string.Empty;

        // 로그인 버튼 클릭을 구독
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 로그인 버튼 클릭 구독을 해제
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private void OnLoginButtonClicked()
    {
        // 이미 불러오는 중이면 끝냄
        if (_isLoading)
        {
            return;
        }

        // 두 칸의 글자를 유스케이스에 넘겨 가입이나 로그인을 처리
        string email = _emailInput.text;
        AuthResult result = _logInOrRegister.Execute(email, _passwordInput.text);

        // 성공이면 안내 글과 Console에 남김
        if (result.IsSuccess)
        {
            _messageText.text = $"로그인 성공! {email}";
            Debug.Log(_messageText.text);

            // 로딩 화면을 보이며 게임 씬을 불러옴
            _isLoading = true;
            StartCoroutine(LoadGameScene());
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
}
