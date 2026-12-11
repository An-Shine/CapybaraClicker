using System;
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
    [SerializeField] private Button _claimButton;

    // 팝업을 닫은 뒤 한 번 호출되는 이벤트
    public event Action OnClosed;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    private void Awake()
    {
        // 닫기 버튼 연결
        _closeButton.onClick.AddListener(Close);

        // 받기 버튼 연결
        _claimButton.onClick.AddListener(OnClaimClicked);
    }

    private void OnEnable()
    {
        // 출석 변경 이벤트 구독
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
    }

    private void OnDisable()
    {
        // 출석 변경 이벤트 구독 해제
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    private void OnDestroy()
    {
        // 닫기 버튼 연결 해제
        _closeButton.onClick.RemoveListener(Close);

        // 받기 버튼 연결 해제
        _claimButton.onClick.RemoveListener(OnClaimClicked);
    }

    private void OnClaimClicked()
    {
        // 유스케이스로 받기, 실패하면 연출 없이 끝냄
        if (!_claimUseCase.Execute())
        {
            return;
        }

        // 받기에 성공했을 때만 연출 켜기
        ShowClaimEffect();
    }

    private void ShowClaimEffect()
    {
        // 받기 연출 켜기
        _confetti.SetActive(true);
        _fxGlow.SetActive(true);
        _fxRays.SetActive(true);
    }

    private void Refresh()
    {
        // 보상 표는 서버에서 늦게 올 수 있어 다시 그릴 때마다 칸 채우기
        DrawRewards();

        // 받은 칸 수, 받은 직후 7일째까지 끝낸 경우는 7칸 모두
        IReadOnlyAttendanceRecord record = AttendanceManager.Instance.Record;
        bool canClaim = AttendanceManager.Instance.CanClaim();
        int checkedCount = record.ClaimCount % _checks.Length;
        if (checkedCount == 0 && record.ClaimCount > 0 && !canClaim)
        {
            checkedCount = _checks.Length;
        }

        // 칸마다 Check와 Highlight 갱신, 강조는 받을 수 있을 때 다음 칸만
        for (int i = 0; i < _checks.Length; i++)
        {
            _checks[i].SetActive(i < checkedCount);
            _highlights[i].SetActive(canClaim && i == record.NextDay - 1);
        }

        // 받을 수 있을 때만 받기 버튼 켜기
        _claimButton.gameObject.SetActive(canClaim);
    }

    public void Open()
    {
        // 팝업 켜기
        gameObject.SetActive(true);

        // 프리팹에 켜져 있는 연출과 예시 상태 끄기
        HideExampleState();

        // 보상 표와 기록대로 칸, Check, Highlight, 받기 버튼 그리기
        Refresh();
    }

    public void Close()
    {
        // 받기 연출 끄기
        HideClaimEffect();

        // 팝업 끄기
        gameObject.SetActive(false);

        // 닫힘 알림
        OnClosed?.Invoke();
    }

    private void HideExampleState()
    {
        // 받기 연출 끄기
        HideClaimEffect();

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

    private void HideClaimEffect()
    {
        // 연출 오브젝트 끄기
        _confetti.SetActive(false);
        _fxGlow.SetActive(false);
        _fxRays.SetActive(false);
    }

    private void DrawRewards()
    {
        // 칸마다 재화 아이콘, 원래 색, 금액 넣기
        IReadOnlyList<AttendanceReward> rewards = AttendanceManager.Instance.Rewards;
        for (int i = 0; i < rewards.Count; i++)
        {
            AttendanceReward reward = rewards[i];
            _coinImages[i].sprite = reward.CurrencyType == CurrencyType.Gem ? _gemIcon : _goldIcon;

            // 프리팹 1일째 예시의 흐린 아이콘을 원래 색으로 되돌림
            _coinImages[i].color = Color.white;
            _amountTexts[i].text = reward.Amount.ToFormattedString();
        }
    }
}
