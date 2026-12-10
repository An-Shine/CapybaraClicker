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
        // 음수가 되지 않게 남은 횟수 계산
        return Math.Max(0, dailySpinCount - _usedCount);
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

        // 횟수와 날짜(시각 제거) 기록
        _usedCount++;
        _lastSpinDate = today.Date;
        return true;
    }
}
