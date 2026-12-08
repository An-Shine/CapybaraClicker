using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 표와 출석 기록을 들고, 받기에 성공하면 저장하고 알리는 싱글톤 클래스
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private AttendanceRecord _record;
    private IDateProvider _dateProvider;
    private IAttendanceRepository _repository;

    // 받기에 성공할 때마다 한 번 호출되는 이벤트
    public event Action OnAttendanceChanged;

    public IReadOnlyList<AttendanceReward> Rewards => _rewardTable.Rewards;

    public IReadOnlyAttendanceRecord Record => _record;

    public bool CanClaim()
    {
        // 오늘 날짜로 판정
        return _record.CanClaim(_dateProvider.Today);
    }

    public bool TryClaim()
    {
        // 기록 갱신에 실패하면 이벤트 없이 실패
        if (!_record.TryClaim(_dateProvider.Today))
        {
            return false;
        }

        // 기록 저장, 재화 지급보다 먼저
        _repository.Save(_record.ClaimCount, _record.LastClaimDate.Value);

        // 바뀜 알림
        OnAttendanceChanged?.Invoke();
        return true;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱에서 벗어날 때는 아무것도 하지 않음
        if (!hasFocus)
        {
            return;
        }

        // 복귀하면 날짜가 바뀌었을 수 있어 구독자가 다시 판정하도록 알림
        OnAttendanceChanged?.Invoke();
    }

    protected override void OnAwake()
    {
        // 표가 없으면 시작할 수 없음
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았다.");
        }

        // 표가 틀리면 무엇이 틀렸는지 예외로 알림
        if (!_rewardTable.TryValidate(out string error))
        {
            throw new InvalidOperationException($"출석 보상 표가 틀렸다. {error}");
        }

        // 날짜 제공자 만들기
        _dateProvider = new DeviceDateProvider();

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬을 엶
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 연다.");
            SceneManager.LoadScene("LoginScene");
            _record = new AttendanceRecord(0, null);
            return;
        }

        // 로그인한 이메일로 저장소 만들기
        _repository = new PlayerPrefsAttendanceRepository(AccountManager.Instance.Email);

        // 저장된 값으로 기록 만들기, 엔티티가 막는 값이면 한 번도 받지 않은 상태로 시작
        try
        {
            _record = new AttendanceRecord(_repository.LoadClaimCount(), _repository.LoadLastClaimDate());
        }
        catch (ArgumentOutOfRangeException)
        {
            _record = new AttendanceRecord(0, null);
        }
    }
}
