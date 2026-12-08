using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 표를 들고 시작할 때 표를 검사하는 싱글톤 클래스
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private AttendanceRecord _record;
    private IDateProvider _dateProvider;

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

        // 바뀜 알림
        OnAttendanceChanged?.Invoke();
        return true;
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

        // 날짜 제공자와 빈 기록 만들기, 저장은 이슈 3
        _dateProvider = new DeviceDateProvider();
        _record = new AttendanceRecord(0, null);

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬을 엶
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 연다.");
            SceneManager.LoadScene("LoginScene");
        }
    }
}
