using System;

// 출석 기록을 읽기만 하는 약속, 받기는 AttendanceManager.TryClaim으로만
public interface IReadOnlyAttendanceRecord
{
    int ClaimCount { get; }
    DateTime? LastClaimDate { get; }
    int NextDay { get; }
    bool CanClaim(DateTime today);
}
