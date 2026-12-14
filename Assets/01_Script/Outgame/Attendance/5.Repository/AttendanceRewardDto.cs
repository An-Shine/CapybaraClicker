using System;
using System.Collections.Generic;

// 서버 JSON의 보상 한 줄을 JsonUtility로 읽기 위한 전송용 클래스
[Serializable]
public class AttendanceRewardDto
{
    public int day;
    public string type;
    public int amount;
}

// JsonUtility가 최상위 배열을 못 읽어 배열을 감싸 읽기 위한 전송용 클래스
[Serializable]
public class AttendanceRewardListDto
{
    public List<AttendanceRewardDto> rewards;
}
