using System;
using System.Collections.Generic;
using UnityEngine;

// 서버가 주는 출석 보상 JSON 배열을 보상 표로 바꾸는 파서 클래스
public static class AttendanceRewardJsonParser
{
    // 틀리면 false와 이유
    public static bool TryParse(string json, out AttendanceRewardTable table, out string error)
    {
        table = null;
        error = null;

        // 빈 응답 확인
        if (string.IsNullOrWhiteSpace(json))
        {
            error = "JSON이 비어 있다.";
            return false;
        }

        // 최상위가 배열인지 확인
        if (!json.TrimStart().StartsWith("["))
        {
            error = "JSON이 배열이 아니다. [ ... ] 모양이어야 한다.";
            return false;
        }

        // 배열을 객체로 감싸 읽기, 틀린 JSON이면 이유를 담아 실패
        AttendanceRewardListDto list;
        try
        {
            list = JsonUtility.FromJson<AttendanceRewardListDto>("{\"rewards\":" + json + "}");
        }
        catch (ArgumentException e)
        {
            error = $"JSON을 읽지 못했다. {e.Message}";
            return false;
        }

        // 줄마다 일째 순서와 재화 확인 후 보상으로 바꾸기
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        foreach (AttendanceRewardDto dto in list.rewards)
        {
            int expectedDay = rewards.Count + 1;

            if (dto.day != expectedDay)
            {
                error = $"{expectedDay}번째 줄의 day가 {dto.day}이다. {expectedDay}여야 한다.";
                return false;
            }

            if (!Enum.TryParse(dto.type, true, out CurrencyType type) || (type != CurrencyType.Gold && type != CurrencyType.Gem))
            {
                error = $"{dto.day}일째 재화가 \"{dto.type}\"이다. Gold나 Gem이어야 한다.";
                return false;
            }

            rewards.Add(new AttendanceReward(type, dto.amount));
        }

        // 표 만들기, 줄 수와 금액 범위는 표 검사가 맡음
        table = new AttendanceRewardTable(rewards);
        return true;
    }
}
