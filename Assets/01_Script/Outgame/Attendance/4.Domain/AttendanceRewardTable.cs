using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;

// 7일 출석 보상 표와 표 검사, 서버 CSV 파싱을 맡는 클래스
public class AttendanceRewardTable
{
    public const int DayCount = 7;

    private const string Header = "day,type,amount";

    private readonly List<AttendanceReward> _rewards;

    public AttendanceRewardTable(IEnumerable<AttendanceReward> rewards)
    {
        // 바깥 목록이 바뀌어도 표가 그대로이도록 복사
        _rewards = new List<AttendanceReward>(rewards ?? throw new ArgumentNullException(nameof(rewards)));
    }

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    // "day,type,amount" 머리줄 아래 일째 순서로 7줄, type은 Gold 또는 Gem
    public static bool TryParseCsv(string csv, out AttendanceRewardTable table, out string error)
    {
        table = null;

        // 빈 응답 확인
        if (string.IsNullOrWhiteSpace(csv))
        {
            error = "CSV가 비어 있다.";
            return false;
        }

        // CsvHelper로 읽기, 칸 앞뒤 공백 제거, 빈 줄은 건너뜀
        CsvConfiguration config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            TrimOptions = TrimOptions.Trim,
        };
        using StringReader reader = new StringReader(csv);
        using CsvReader csvReader = new CsvReader(reader, config);

        // 머리줄 확인
        csvReader.Read();
        csvReader.ReadHeader();
        string header = string.Join(",", csvReader.HeaderRecord);
        if (!string.Equals(header, Header, StringComparison.OrdinalIgnoreCase))
        {
            error = $"CSV 머리줄이 \"{header}\"이다. \"{Header}\"여야 한다.";
            return false;
        }

        // 줄마다 일째, 재화, 금액 읽기
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        while (csvReader.Read())
        {
            int expectedDay = rewards.Count + 1;
            string[] cells = csvReader.Parser.Record;

            if (cells.Length != 3)
            {
                error = $"CSV {expectedDay}일째 줄 \"{csvReader.Parser.RawRecord.Trim()}\"의 칸 수가 {cells.Length}이다. 3칸이어야 한다.";
                return false;
            }

            if (!csvReader.TryGetField(0, out int day) || day != expectedDay)
            {
                error = $"CSV {expectedDay}번째 줄의 day가 \"{cells[0]}\"이다. {expectedDay}여야 한다.";
                return false;
            }

            if (!Enum.TryParse(cells[1], true, out CurrencyType type) || !Enum.IsDefined(typeof(CurrencyType), type))
            {
                error = $"CSV {day}일째 재화가 \"{cells[1]}\"이다. Gold나 Gem이어야 한다.";
                return false;
            }

            if (!csvReader.TryGetField(2, out double amount))
            {
                error = $"CSV {day}일째 금액이 \"{cells[2]}\"이다. 숫자여야 한다.";
                return false;
            }

            rewards.Add(new AttendanceReward(type, amount));
        }

        // 줄 수, 재화 종류, 금액 범위는 표 검사로 확인
        AttendanceRewardTable parsed = new AttendanceRewardTable(rewards);
        if (!parsed.TryValidate(out error))
        {
            return false;
        }

        table = parsed;
        return true;
    }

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
