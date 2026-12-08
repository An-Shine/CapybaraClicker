using System;
using System.Collections.Generic;
using UnityEngine;

// 7일 출석 보상 표와 표 검사를 들고 있는 ScriptableObject
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public bool TryValidate(out string error)
    {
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
            if (_rewards[i] == null)
            {
                return false;
            }

            if (_rewards[i].CurrencyType != CurrencyType.Gold && _rewards[i].CurrencyType != CurrencyType.Gem)
            {
                error = $"{i + 1}일째 재화가 {_rewards[i].CurrencyType}이다. 골드나 젬이어야 한다.";
                return false;
            }

            if (double.IsNaN(_rewards[i].Amount) || double.IsInfinity(_rewards[i].Amount) || _rewards[i].Amount <= 0)
            {
                error = $"{i + 1}일째 금액이 {_rewards[i].Amount}이다. 0보다 큰 유한한 수여야 한다.";
                return false;
            }
        }

        // 통과로 돌려줌
        return true;
    }
}
