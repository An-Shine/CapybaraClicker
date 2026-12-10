using System;

// 룰렛을 쓴 횟수와 마지막 날짜 기록과 돌리기 규칙
public class RouletteRecord : IReadOnlyRouletteRecord
{
    private int _usedCount;
    private DateTime? _lastSpinDate;

    public RouletteRecord(int usedCount, DateTime? lastSpinDate)
    {
        // 쓴 횟수 검사
        if (usedCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(usedCount));
        }

        _usedCount = usedCount;
        _lastSpinDate = lastSpinDate;
    }

    public int UsedCount => _usedCount;

    public DateTime? LastSpinDate => _lastSpinDate;

    public int GetRemainingCount(DateTime today, int dailySpinCount)
    {
        // 오늘이 마지막 날짜보다 뒤이면 쓴 횟수 0으로 계산
        int used = IsNewDay(today) ? 0 : _usedCount;

        // 음수가 되지 않게 남은 횟수 계산
        return Math.Max(0, dailySpinCount - used);
    }

    public bool CanSpin(DateTime today, int dailySpinCount)
    {
        // 남은 횟수 확인
        return GetRemainingCount(today, dailySpinCount) > 0;
    }

    public bool TrySpin(DateTime today, int dailySpinCount)
    {
        // 남은 횟수가 없으면 상태 그대로 실패
        if (!CanSpin(today, dailySpinCount))
        {
            return false;
        }

        // 날짜가 바뀌었으면 쓴 횟수 초기화
        if (IsNewDay(today))
        {
            _usedCount = 0;
        }

        // 횟수와 날짜(시각 제거, 되돌린 날짜는 유지) 기록
        _usedCount++;
        _lastSpinDate = _lastSpinDate.HasValue && _lastSpinDate.Value.Date > today.Date ? _lastSpinDate.Value.Date : today.Date;
        return true;
    }

    private bool IsNewDay(DateTime today)
    {
        // 마지막 날짜가 있고 오늘이 그보다 뒤인지 확인
        return _lastSpinDate.HasValue && today.Date > _lastSpinDate.Value.Date;
    }
}
