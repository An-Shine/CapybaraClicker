using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 보상 표를 들고 시작할 때 표를 검사하는 싱글톤 클래스
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    public IReadOnlyList<AttendanceReward> Rewards => throw new NotImplementedException();

    protected override void OnAwake()
    {
        throw new NotImplementedException();
    }
}
