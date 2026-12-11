using UnityEngine;
using UnityEngine.UI;

// HUD 출석 버튼을 눌러 출석 팝업을 여는 UI 클래스
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;

    private bool _started;
    private bool _autoOpenChecked;

    private void Awake()
    {
        // 버튼을 누르면 팝업 열기
        _button.onClick.AddListener(_popup.Open);
    }

    private void Start()
    {
        // 모든 Awake가 끝난 뒤 첫 구독과 씬 진입 때 그리기
        _started = true;
        Subscribe();
        Refresh();
    }

    private void OnEnable()
    {
        // Start 전에는 매니저가 준비되지 않았을 수 있어 건너뜀, 다시 켜질 때만 구독하고 그리기
        if (_started)
        {
            Subscribe();
            Refresh();
        }
    }

    private void OnDisable()
    {
        // 구독 해제
        Unsubscribe();
    }

    private void OnDestroy()
    {
        // 버튼 연결 해제
        _button.onClick.RemoveListener(_popup.Open);
    }

    private void Subscribe()
    {
        // 중복 구독을 막고 출석 변경과 팝업 닫힘 구독
        Unsubscribe();
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        _popup.OnClosed += Refresh;
    }

    private void Unsubscribe()
    {
        // 매니저가 있을 때만 출석 변경 구독 해제
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }

        // 팝업 닫힘 구독 해제
        _popup.OnClosed -= Refresh;
    }

    private void Refresh()
    {
        // 오늘 받을 수 있을 때만 RedDot 켜기
        _redDot.SetActive(AttendanceManager.Instance.CanClaim());

        // 서버 보상 표가 처음 도착한 뒤 한 번만, 받을 보상이 있으면 팝업 열기
        if (!_autoOpenChecked && AttendanceManager.Instance.IsRewardTableLoaded)
        {
            _autoOpenChecked = true;
            if (AttendanceManager.Instance.CanClaim())
            {
                _popup.Open();
            }
        }
    }
}
