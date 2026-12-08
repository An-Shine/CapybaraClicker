// 검사, 출석 기록, 재화 지급 순서로 오늘 보상을 받는 유스케이스
public class ClaimAttendanceUseCase
{
    public bool CanClaim()
    {
        // 오늘 받을 수 있는지 매니저에 물음
        return AttendanceManager.Instance.CanClaim();
    }

    public bool Execute()
    {
        // 받을 수 없으면 실패
        if (!CanClaim())
        {
            return false;
        }

        // 기록 전에 받을 칸의 보상 확인
        AttendanceManager manager = AttendanceManager.Instance;
        AttendanceReward reward = manager.Rewards[manager.Record.NextDay - 1];

        // 기록 먼저 갱신, 중복 지급 방지
        if (!manager.TryClaim())
        {
            return false;
        }

        // 재화 지급
        CurrencyManager.Instance.Add(new Currency(reward.CurrencyType, reward.Amount));
        return true;
    }
}
