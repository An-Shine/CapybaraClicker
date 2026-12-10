using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 팝업의 휠 6칸에 재화 아이콘과 개수를 그리고 열고 닫는 UI 클래스
public class UI_RoulettePopup : MonoBehaviour
{
    [SerializeField] private Image[] _gemIcons;
    [SerializeField] private TextMeshProUGUI[] _amountTexts;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private Button _closeButton;

    private void Awake()
    {
        // 닫기 버튼 연결
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        // 닫기 버튼 연결 해제
        _closeButton.onClick.RemoveListener(Close);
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
    }

    public void Close()
    {
        // 팝업 끄기
        gameObject.SetActive(false);
    }
}
