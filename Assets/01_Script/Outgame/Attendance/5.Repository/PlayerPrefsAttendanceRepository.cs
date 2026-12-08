using System;
using System.Globalization;
using UnityEngine;

// 출석 값을 계정(이메일)별로 PlayerPrefs에 저장하고 읽는 저장소 클래스
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _claimCountKey;
    private readonly string _lastClaimDateKey;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일을 붙인 저장 키를 한 번만 만들어 둠
        _claimCountKey = $"{email}_Attendance_ClaimCount";
        _lastClaimDateKey = $"{email}_Attendance_LastClaimDate";
    }

    public int LoadClaimCount()
    {
        // 문자열로 읽어 정수로 바꿈, 없거나 숫자가 아니면 0
        string raw = PlayerPrefs.GetString(_claimCountKey, string.Empty);
        return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) ? count : 0;
    }

    public DateTime? LoadLastClaimDate()
    {
        // 문자열로 읽어 날짜로 바꿈, 없거나 형식이 틀리면 null
        string raw = PlayerPrefs.GetString(_lastClaimDateKey, string.Empty);
        if (DateTime.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }

        return null;
    }

    public void Save(int claimCount, DateTime lastClaimDate)
    {
        // 두 값을 문자열로 저장
        PlayerPrefs.SetString(_claimCountKey, claimCount.ToString(CultureInfo.InvariantCulture));
        PlayerPrefs.SetString(_lastClaimDateKey, lastClaimDate.ToString(DateFormat, CultureInfo.InvariantCulture));

        // 앱이 갑자기 꺼져도 남도록 디스크에 씀
        PlayerPrefs.Save();
    }
}
