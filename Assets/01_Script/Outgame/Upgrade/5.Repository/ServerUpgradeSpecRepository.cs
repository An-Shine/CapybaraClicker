using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

// 게임 서버에서 업그레이드 기획 값 표를 받아 UpgradeSpec 목록으로 바꾸는 저장소 클래스
public class ServerUpgradeSpecRepository : IUpgradeSpecRepository
{
    public async UniTask<IReadOnlyList<UpgradeSpec>> LoadAsync()
    {
        // 서버에 표 요청
        ServerResponse response = await ServerApi.GetAsync("/tables/upgrade_specs");

        // 실패를 예외로 알려 재시도하게 함
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException($"업그레이드 표를 받지 못했다. 상태 코드: {response.StatusCode}");
        }

        // 받은 JSON을 기획 값 목록으로 바꿈
        return Parse(response.Body);
    }

    // 틀린 JSON이나 없는 종류 이름이면 예외
    public static IReadOnlyList<UpgradeSpec> Parse(string json)
    {
        // JSON 배열을 전송용 클래스로 읽음
        List<UpgradeSpecDto> dtos;
        try
        {
            dtos = JsonConvert.DeserializeObject<List<UpgradeSpecDto>>(json);
        }
        catch (JsonException e)
        {
            throw new InvalidOperationException($"업그레이드 표 JSON을 읽지 못했다. {e.Message}");
        }

        // 빈 응답 확인
        if (dtos == null)
        {
            throw new InvalidOperationException("업그레이드 표 JSON이 비어 있다.");
        }

        // 줄마다 종류와 재화 이름을 enum으로 바꿔 기획 값 생성
        List<UpgradeSpec> specs = new List<UpgradeSpec>();
        foreach (UpgradeSpecDto dto in dtos)
        {
            UpgradeType type = ParseEnum<UpgradeType>(dto.Type);
            CurrencyType currency = ParseEnum<CurrencyType>(dto.CostCurrencyType);
            specs.Add(new UpgradeSpec(type, dto.Name, dto.DescriptionFormat, currency,
                dto.BaseCost, dto.CostGrowthRate, dto.EffectPerLevel, dto.MaxLevel));
        }

        // 목록 돌려줌, 빠지거나 겹친 종류는 UpgradeManager가 검사
        return specs;
    }

    private static T ParseEnum<T>(string name) where T : struct, Enum
    {
        // 이름이 enum에 있는지 확인
        if (!Enum.TryParse(name, out T value) || !Enum.IsDefined(typeof(T), value))
        {
            throw new InvalidOperationException($"업그레이드 표의 \"{name}\"은 {typeof(T).Name}에 없는 이름이다.");
        }

        // 바꾼 값 돌려줌
        return value;
    }
}
