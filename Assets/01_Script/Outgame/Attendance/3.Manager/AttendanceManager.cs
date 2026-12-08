using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 표를 들고 시작할 때 표를 검사하는 싱글톤 클래스
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    public IReadOnlyList<AttendanceReward> Rewards => _rewardTable.Rewards;

    protected override void OnAwake()
    {
        // 표가 없으면 시작할 수 없음
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았다.");
        }

        // 표가 틀리면 무엇이 틀렸는지 예외로 알림
        if (!_rewardTable.TryValidate(out string error))
        {
            throw new InvalidOperationException($"출석 보상 표가 틀렸다. {error}");
        }

        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬을 엶
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 연다.");
            SceneManager.LoadScene("LoginScene");
        }
    }
}
