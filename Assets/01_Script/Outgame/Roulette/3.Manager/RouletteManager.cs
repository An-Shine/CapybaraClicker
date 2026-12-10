using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 룰렛 보상 표를 검사하고 휠 칸, 하루 횟수, 쓴 기록을 들고 돌리면 알리는 싱글톤 클래스
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private RouletteSpecTableSO _specTable;

    private RouletteRecord _record;
    private IDateProvider _dateProvider;
    private IRouletteRepository _repository;

    // 돌리기에 성공할 때마다 한 번 호출되는 이벤트
    public event Action OnRouletteChanged;

    public IReadOnlyRouletteRecord Record => _record;

    public IReadOnlyList<RouletteSlot> Slots => _specTable.Slots;

    public int DailySpinCount => _specTable.DailySpinCount;

    public int GetRemainingCount()
    {
        // 오늘 날짜로 남은 횟수 계산
        return _record.GetRemainingCount(_dateProvider.Today, DailySpinCount);
    }

    public bool CanSpin()
    {
        // 오늘 날짜로 판정
        return _record.CanSpin(_dateProvider.Today, DailySpinCount);
    }

    public bool TrySpin()
    {
        // 기록 갱신에 실패하면 이벤트 없이 실패
        if (!_record.TrySpin(_dateProvider.Today, DailySpinCount))
        {
            return false;
        }

        // 기록 저장
        _repository.Save(_record.UsedCount, _record.LastSpinDate.Value);

        // 바뀜 알림
        OnRouletteChanged?.Invoke();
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
        OnRouletteChanged?.Invoke();
    }

    protected override void OnAwake()
    {
        // 표가 없으면 시작할 수 없음
        if (_specTable == null)
        {
            throw new InvalidOperationException("RouletteSpecTableSO가 연결되지 않았다.");
        }

        // 표가 틀리면 무엇이 틀렸는지 예외로 알림
        if (!_specTable.TryValidate(out string error))
        {
            throw new InvalidOperationException($"룰렛 보상 표가 틀렸다. {error}");
        }

        // 날짜 제공자 만들기
        _dateProvider = new DeviceDateProvider();

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬을 엶
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 연다.");
            SceneManager.LoadScene("LoginScene");
            _record = new RouletteRecord(0, null);
            return;
        }

        // 로그인한 이메일로 저장소 만들기
        _repository = new PlayerPrefsRouletteRepository(AccountManager.Instance.Email);

        // 저장된 값으로 기록 만들기, 엔티티가 막는 값이면 한 번도 돌리지 않은 상태로 시작
        try
        {
            _record = new RouletteRecord(_repository.LoadUsedCount(), _repository.LoadLastSpinDate());
        }
        catch (ArgumentOutOfRangeException)
        {
            _record = new RouletteRecord(0, null);
        }
    }
}
