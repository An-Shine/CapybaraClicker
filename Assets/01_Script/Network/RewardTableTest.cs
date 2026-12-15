using System.Collections.Generic;
using System.Threading.Tasks;
using _01_Script.Core.Server;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class AttendanceRewards
{
    public int day;
    public string type;
    public int amount;
}

[System.Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewards> rewards;
}

public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        ServerResponse response = await ServerApi.Get("/tables/attendance_reward");
        if (response.IsSuccess)
        {
            Debug.Log("성공");
        }
        else
        {
            Debug.Log("실패");
            // 실패 응답은 JSON이 아니므로 파싱하지 않음
            return;
        }

        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>("{\"rewards\":" + response.Body + "}"); // JsonUtility는 최상위 배열을 못 읽어서 객체로 감쌈
        foreach (AttendanceRewards reward in table.rewards)
        {
            Debug.Log("-------------------");
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}
