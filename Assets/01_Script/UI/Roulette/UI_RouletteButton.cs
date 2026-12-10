using UnityEngine;
using UnityEngine.UI;

// HUD 룰렛 버튼을 눌러 룰렛 팝업을 여는 UI 클래스
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_RoulettePopup _popup;
    [SerializeField] private GameObject _redDot;

    private bool _started;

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
        // 중복 구독을 막고 룰렛 변경과 팝업 닫힘 구독
        Unsubscribe();
        RouletteManager.Instance.OnRouletteChanged += Refresh;
        _popup.OnClosed += Refresh;
    }

    private void Unsubscribe()
    {
        // 매니저가 있을 때만 룰렛 변경 구독 해제
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= Refresh;
        }

        // 팝업 닫힘 구독 해제
        _popup.OnClosed -= Refresh;
    }

    private void Refresh()
    {
        // 돌릴 수 있을 때만 RedDot 켜기
        _redDot.SetActive(RouletteManager.Instance.CanSpin());
    }
}
