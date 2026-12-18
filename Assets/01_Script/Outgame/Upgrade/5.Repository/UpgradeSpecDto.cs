using Newtonsoft.Json;

// 서버 JSON의 업그레이드 기획 값 한 줄을 읽기 위한 전송용 클래스
public class UpgradeSpecDto
{
    [JsonProperty("type")] public string Type;
    [JsonProperty("name")] public string Name;
    [JsonProperty("description_format")] public string DescriptionFormat;
    [JsonProperty("cost_currency_type")] public string CostCurrencyType;
    [JsonProperty("base_cost")] public double BaseCost;
    [JsonProperty("cost_growth_rate")] public double CostGrowthRate;
    [JsonProperty("effect_per_level")] public double EffectPerLevel;
    [JsonProperty("max_level")] public int MaxLevel;
}
