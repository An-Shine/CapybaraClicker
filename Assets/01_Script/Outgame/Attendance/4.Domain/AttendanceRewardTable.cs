using System;
using System.Collections.Generic;

// 7일 출석 보상 표와 표 검사를 맡는 클래스
public class AttendanceRewardTable
{
    public const int DayCount = 7;

    private readonly List<AttendanceReward> _rewards;

    public AttendanceRewardTable(IEnumerable<AttendanceReward> rewards)
    {
        // 바깥 목록이 바뀌어도 표가 그대로이도록 복사
        _rewards = new List<AttendanceReward>(rewards ?? throw new ArgumentNullException(nameof(rewards)));
    }

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public bool TryValidate(out string error)
    {
        // 오류 문구 비움
        error = null;

        // 줄 수 확인
        if (_rewards.Count != DayCount)
        {
            error = $"보상 표의 줄 수가 {_rewards.Count}이다. {DayCount}줄이어야 한다.";
            return false;
        }

        // 줄마다 재화 종류와 금액 확인
        for (int i = 0; i < _rewards.Count; i++)
        {
            AttendanceReward reward = _rewards[i];
            int day = i + 1;

            if (reward == null)
            {
                error = $"{day}일째 줄이 비어 있다. 재화와 금액을 넣어야 한다.";
                return false;
            }

            if (reward.CurrencyType != CurrencyType.Gold && reward.CurrencyType != CurrencyType.Gem)
            {
                error = $"{day}일째 재화가 {reward.CurrencyType}이다. 골드나 젬이어야 한다.";
                return false;
            }

            if (!double.IsFinite(reward.Amount) || reward.Amount <= 0)
            {
                error = $"{day}일째 금액이 {reward.Amount}이다. 0보다 큰 유한한 수여야 한다.";
                return false;
            }
        }

        // 통과로 돌려줌
        return true;
    }
}
