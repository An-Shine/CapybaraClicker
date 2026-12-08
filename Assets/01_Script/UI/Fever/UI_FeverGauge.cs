using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 게이지와 퍼센트를 그리는 UI 클래스
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _percent;
    [SerializeField] private GameObject _banner;
    [SerializeField] private Sprite _normalFillSprite;
    [SerializeField] private Sprite _feverFillSprite;

    private bool _started;

    private void Start()
    {
        // 모든 Awake가 끝난 뒤 첫 구독과 그리기
        _started = true;
        Subscribe();
    }

    private void OnEnable()
    {
        // Start 전에는 매니저가 준비되지 않았을 수 있어 건너뜀
        if (_started)
        {
            Subscribe();
        }
    }

    private void OnDisable()
    {
        // 매니저가 있을 때만 구독 해제
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverChanged -= Refresh;
        }
    }

    private void Subscribe()
    {
        // 이벤트를 구독하고 지금 상태를 그림
        FeverManager.Instance.OnFeverChanged += Refresh;
        Refresh(FeverManager.Instance.Fever);
    }

    private void Refresh(IReadOnlyFever fever)
    {
        // 피버 중이면 배너와 피버 그림, 남은 시간 비율, MAX! 표시
        if (fever.IsActive)
        {
            _banner.SetActive(true);
            _fill.sprite = _feverFillSprite;
            _fill.fillAmount = fever.RemainingRatio;
            _percent.text = "MAX!";
            return;
        }

        // 평소 그림과 채움 비율
        _fill.sprite = _normalFillSprite;
        _fill.fillAmount = fever.ChargeRatio;

        // 퍼센트는 내림
        _percent.text = $"{Mathf.FloorToInt(fever.ChargeRatio * 100f)}%";

        // 배너는 꺼 둠
        _banner.SetActive(false);
    }
}
