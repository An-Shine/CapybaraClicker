using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 표와 출석 기록을 들고, 받기에 성공하면 저장하고 알리는 싱글톤 클래스
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private string _rewardTableUrl = "http://127.0.0.1:8000/tables/attendance_reward";

    private AttendanceRewardTable _rewardTable;
    private AttendanceRecord _record;
    private IDateProvider _dateProvider;
    private IAttendanceRepository _repository;
    private IAttendanceRewardRepository _rewardRepository;

    // 받기에 성공할 때마다 한 번 호출되는 이벤트
    public event Action OnAttendanceChanged;

    // 서버에서 표를 받기 전에는 빈 목록
    public IReadOnlyList<AttendanceReward> Rewards => _rewardTable != null ? _rewardTable.Rewards : Array.Empty<AttendanceReward>();

    public bool IsRewardTableLoaded => _rewardTable != null;

    public IReadOnlyAttendanceRecord Record => _record;

    public bool CanClaim()
    {
        // 보상 표를 받기 전에는 받을 수 없음, 받은 뒤에는 오늘 날짜로 판정
        return _rewardTable != null && _record.CanClaim(_dateProvider.Today);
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
        // 서버에서 보상 표 받기 시작, 받는 동안 받기는 막힘
        _rewardRepository = new HttpAttendanceRewardRepository(_rewardTableUrl);
        LoadRewardTableAsync();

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

    private async void LoadRewardTableAsync()
    {
        // CSV 받기, 실패하면 표 없이 남아 받기가 막힌 채로 둠
        string csv;
        try
        {
            csv = await _rewardRepository.LoadCsvAsync();
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message);
            return;
        }

        // 받는 사이 씬을 떠났으면 그만둠
        if (this == null)
        {
            return;
        }

        // CSV가 틀리면 무엇이 틀렸는지 남기고 표 없이 둠
        if (!AttendanceRewardTable.TryParseCsv(csv, out AttendanceRewardTable table, out string error))
        {
            Debug.LogError($"출석 보상 표가 틀렸다. {error}");
            return;
        }

        // 표 적용 후 구독자가 다시 그리도록 알림
        _rewardTable = table;
        OnAttendanceChanged?.Invoke();
    }
}
