using System;
using System.Collections.Generic;
using UnityEngine;

// 룰렛 보상 표를 검사하고 휠 칸, 하루 횟수, 쓴 기록을 들고 돌리면 알리는 싱글톤 클래스
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private RouletteSpecTableSO _specTable;

    private RouletteRecord _record;
    private IDateProvider _dateProvider;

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

        // 바뀜 알림
        OnRouletteChanged?.Invoke();
        return true;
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

        // 날짜 제공자와 빈 기록 만들기, 저장은 이슈 4
        _dateProvider = new DeviceDateProvider();
        _record = new RouletteRecord(0, null);
    }
}
