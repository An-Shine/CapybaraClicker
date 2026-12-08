using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업의 7칸에 보상 아이콘과 금액을 그리고 열고 닫는 UI 클래스
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Image[] _coinImages;
    [SerializeField] private TextMeshProUGUI[] _amountTexts;
    [SerializeField] private GameObject[] _checks;
    [SerializeField] private GameObject[] _highlights;
    [SerializeField] private GameObject _confetti;
    [SerializeField] private GameObject _fxGlow;
    [SerializeField] private GameObject _fxRays;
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

        // 프리팹에 켜져 있는 연출과 예시 상태 끄기
        HideExampleState();

        // 보상 표대로 칸마다 아이콘과 금액 그리기
        DrawRewards();
    }

    public void Close()
    {
        // 팝업 끄기
        gameObject.SetActive(false);
    }

    private void HideExampleState()
    {
        // 받기 연출 끄기
        _confetti.SetActive(false);
        _fxGlow.SetActive(false);
        _fxRays.SetActive(false);

        // 칸마다 받은 표시와 강조 끄기
        foreach (GameObject check in _checks)
        {
            check.SetActive(false);
        }

        foreach (GameObject highlight in _highlights)
        {
            highlight.SetActive(false);
        }
    }

    private void DrawRewards()
    {
        // 칸마다 재화 아이콘, 원래 색, 금액 넣기
        IReadOnlyList<AttendanceReward> rewards = AttendanceManager.Instance.Rewards;
        for (int i = 0; i < rewards.Count; i++)
        {
            _coinImages[i].sprite = rewards[i].CurrencyType == CurrencyType.Gem ? _gemIcon : _goldIcon;

            // 프리팹 1일째 예시의 흐린 아이콘을 원래 색으로 되돌림
            _coinImages[i].color = Color.white;
            _amountTexts[i].text = rewards[i].Amount.ToFormattedString();
        }
    }
}
