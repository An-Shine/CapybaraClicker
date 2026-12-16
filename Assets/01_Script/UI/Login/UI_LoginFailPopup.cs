using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 데이터 로드에 끝까지 실패했을 때 재시작을 안내하는 팝업 UI 클래스
public class UI_LoginFailPopup : MonoBehaviour
{
    [SerializeField] private Button _restartButton;

    private void Awake()
    {
        // 다시 시작 버튼 연결
        _restartButton.onClick.AddListener(OnRestartClicked);
    }

    private void OnDestroy()
    {
        // 다시 시작 버튼 연결 해제
        _restartButton.onClick.RemoveListener(OnRestartClicked);
    }

    public void Open()
    {
        // 팝업 켜기
        gameObject.SetActive(true);
    }

    private void OnRestartClicked()
    {
        // 로그인 씬을 다시 열어 처음부터 시작
        SceneManager.LoadScene("LoginScene");
    }
}
