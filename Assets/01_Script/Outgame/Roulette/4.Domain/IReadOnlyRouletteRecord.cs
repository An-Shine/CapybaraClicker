using System;

// 룰렛 기록을 읽기만 하는 약속
public interface IReadOnlyRouletteRecord
{
    int UsedCount { get; }
    DateTime? LastSpinDate { get; }
    int GetRemainingCount(DateTime today, int dailySpinCount);
    bool CanSpin(DateTime today, int dailySpinCount);
}
