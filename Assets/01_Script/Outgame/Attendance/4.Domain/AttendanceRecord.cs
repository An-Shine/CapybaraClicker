using System;

// 총 받은 횟수와 마지막으로 받은 날짜를 들고 날짜 규칙을 판정하는 엔티티
public class AttendanceRecord : IReadOnlyAttendanceRecord
{
    private const int DayCount = 7;

    private int _claimCount;
    private DateTime? _lastClaimDate;

    public AttendanceRecord(int claimCount, DateTime? lastClaimDate)
    {
        // 음수 횟수 거부
        if (claimCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(claimCount), "총 받은 횟수는 0 이상이어야 한다.");
        }

        // 값 저장
        _claimCount = claimCount;
        _lastClaimDate = lastClaimDate;
    }

    public int ClaimCount => _claimCount;

    public DateTime? LastClaimDate => _lastClaimDate;

    public int NextDay => _claimCount % DayCount + 1;

    public bool CanClaim(DateTime today)
    {
        // 날짜(시각 제외)가 마지막 날짜보다 뒤인지 판정
        return _lastClaimDate == null || today.Date > _lastClaimDate.Value.Date;
    }

    public bool TryClaim(DateTime today)
    {
        // 받을 수 없으면 그대로 실패
        if (!CanClaim(today))
        {
            return false;
        }

        // 횟수와 날짜 갱신
        _claimCount++;
        _lastClaimDate = today.Date;
        return true;
    }
}
