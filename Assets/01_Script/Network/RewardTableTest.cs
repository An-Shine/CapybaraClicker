using System.Collections.Generic;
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
        using UnityWebRequest request = UnityWebRequest.Get("http://localhost:8000/tables/attendance_reward");
        await request.SendWebRequest();

        string jsonText = request.downloadHandler.text;
        Debug.Log(jsonText);

        // JsonUtility는 최상위 배열을 못 읽으므로 객체로 감쌈
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>("{\"rewards\":" + jsonText + "}");
        foreach (AttendanceRewards reward in table.rewards)
        {
            Debug.Log("-------------------");
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}
