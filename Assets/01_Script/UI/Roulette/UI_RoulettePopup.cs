using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 팝업의 휠 6칸에 재화 아이콘과 개수를 그리고 돌리기 버튼, 휠 회전 연출, 남은 횟수, 결과 문구를 다루는 UI 클래스
public class UI_RoulettePopup : MonoBehaviour
{
    [SerializeField] private Image[] _gemIcons;
    [SerializeField] private TextMeshProUGUI[] _amountTexts;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _spinButton;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private RectTransform _wheel;
    [SerializeField] private float _spinDuration = 3f;
    [SerializeField] private int _spinTurns = 5;
    [SerializeField] private Ease _spinEase = Ease.OutQuart;
    [SerializeField] private float _angleOffset;

    // 팝업을 닫은 뒤 한 번 호출되는 이벤트
    public event Action OnClosed;

    private const string NoSpinMessage = "내일 다시 돌릴 수 있어요";
    private const float SlotAngle = 60f;

    private readonly SpinRouletteUseCase _spinUseCase = new SpinRouletteUseCase(new SystemRandomProvider());
    private Tween _spinTween;
    private bool _isSpinning;

    private void Awake()
    {
        // 닫기와 돌리기 버튼 연결
        _closeButton.onClick.AddListener(Close);
        _spinButton.onClick.AddListener(OnSpinClicked);
    }

    private void OnEnable()
    {
        // 바뀔 때만 다시 그리도록 구독
        RouletteManager.Instance.OnRouletteChanged += Refresh;
    }

    private void OnDisable()
    {
        // 연출 중 닫히면 트윈 중단, 휠은 그 자리에 멈춤
        _spinTween?.Kill();
        _spinTween = null;
        _isSpinning = false;

        // 구독 해제
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= Refresh;
        }
    }

    private void OnDestroy()
    {
        // 닫기와 돌리기 버튼 연결 해제
        _closeButton.onClick.RemoveListener(Close);
        _spinButton.onClick.RemoveListener(OnSpinClicked);
    }

    public void Open()
    {
        // 팝업 켜기
        gameObject.SetActive(true);

        // 표대로 칸마다 아이콘과 개수 그리기
        IReadOnlyList<RouletteSlot> slots = RouletteManager.Instance.Slots;
        for (int i = 0; i < slots.Count; i++)
        {
            RouletteSlot slot = slots[i];
            _gemIcons[i].sprite = slot.CurrencyType == CurrencyType.Gem ? _gemIcon : _goldIcon;
            _amountTexts[i].text = slot.Amount.ToFormattedString();
        }

        // 남은 횟수와 버튼 그리기, 문구 비우기(0회면 안내 문구)
        _messageText.text = RouletteManager.Instance.CanSpin() ? string.Empty : NoSpinMessage;
        Refresh();
    }

    public void Close()
    {
        // 팝업 끄기
        gameObject.SetActive(false);

        // 닫힘 알림
        OnClosed?.Invoke();
    }

    private void OnSpinClicked()
    {
        // 돌리기, 실패하면 아무것도 하지 않음
        if (!_spinUseCase.Execute(out int slotIndex))
        {
            return;
        }

        // 보상과 횟수는 이미 끝났으니 휠만 돌림
        PlaySpin(slotIndex);
    }

    private void PlaySpin(int slotIndex)
    {
        // 도는 동안 버튼 막기
        _isSpinning = true;
        _spinButton.interactable = false;

        // 뽑힌 칸이 핀 아래에 서도록 돌리고, 멈추면 결과 처리
        _spinTween?.Kill();
        float angle = -(_spinTurns * 360f + slotIndex * SlotAngle + _angleOffset);
        _spinTween = _wheel.DORotate(new Vector3(0f, 0f, angle), _spinDuration, RotateMode.FastBeyond360)
            .SetEase(_spinEase)
            .OnComplete(() => OnSpinFinished(slotIndex));
    }

    private void OnSpinFinished(int slotIndex)
    {
        // 연출 끝
        _isSpinning = false;

        // 횟수를 다 썼으면 안내 문구, 남았으면 뽑힌 칸의 보상 문구
        if (RouletteManager.Instance.CanSpin())
        {
            RouletteSlot slot = RouletteManager.Instance.Slots[slotIndex];
            string currencyName = slot.CurrencyType == CurrencyType.Gem ? "젬" : "골드";
            _messageText.text = $"{currencyName} {slot.Amount.ToFormattedString()}개 획득!";
        }
        else
        {
            _messageText.text = NoSpinMessage;
        }

        // 남은 횟수에 맞춰 버튼 켜기
        Refresh();
    }

    private void Refresh()
    {
        // 남은 횟수 문구와 버튼 막기
        RouletteManager manager = RouletteManager.Instance;
        _remainingText.text = $"남은 횟수: {manager.GetRemainingCount()}/{manager.DailySpinCount}";
        bool canSpin = manager.CanSpin();
        _spinButton.interactable = !_isSpinning && canSpin;

        // 날짜가 바뀌어 다시 돌릴 수 있으면 남아 있는 안내 문구 비우기
        if (!_isSpinning && canSpin && _messageText.text == NoSpinMessage)
        {
            _messageText.text = string.Empty;
        }
    }
}
