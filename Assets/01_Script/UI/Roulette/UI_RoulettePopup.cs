using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 팝업의 휠 6칸에 재화 아이콘과 개수를 그리고 돌리기 버튼, 남은 횟수, 결과 문구를 다루는 UI 클래스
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

    private readonly SpinRouletteUseCase _spinUseCase = new SpinRouletteUseCase(new SystemRandomProvider());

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

        // 남은 횟수와 버튼 그리기, 문구 비우기
        _messageText.text = string.Empty;
        Refresh();
    }

    public void Close()
    {
        // 팝업 끄기
        gameObject.SetActive(false);
    }

    private void OnSpinClicked()
    {
        // 돌리기, 실패하면 아무것도 하지 않음
        if (!_spinUseCase.Execute(out int slotIndex))
        {
            return;
        }

        // 뽑힌 칸의 보상 문구
        RouletteSlot slot = RouletteManager.Instance.Slots[slotIndex];
        string currencyName = slot.CurrencyType == CurrencyType.Gem ? "젬" : "골드";
        _messageText.text = $"{currencyName} {slot.Amount.ToFormattedString()}개 획득!";

        // 횟수를 다 썼으면 안내 문구로 덮음
        if (!RouletteManager.Instance.CanSpin())
        {
            _messageText.text = "내일 다시 돌릴 수 있어요";
        }
    }

    private void Refresh()
    {
        // 남은 횟수 문구와 버튼 막기
        RouletteManager manager = RouletteManager.Instance;
        _remainingText.text = $"남은 횟수: {manager.GetRemainingCount()}/{manager.DailySpinCount}";
        _spinButton.interactable = manager.CanSpin();
    }
}
