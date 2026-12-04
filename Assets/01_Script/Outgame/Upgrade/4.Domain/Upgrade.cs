using System;

// 업그레이드 기획 값 하나와 지금 레벨을 들고 있는 엔티티, 종류(Type)로 서로를 구별
public class Upgrade : IReadOnlyUpgrade
{
    private readonly UpgradeSpec _spec;

    public Upgrade(UpgradeSpec spec, int level = 0)
    {
        // 기획 값이 없으면 만들 수 없음
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        // 기획 값이 말이 되는지 확인, NaN과 무한대도 걸러짐
        if (!Enum.IsDefined(typeof(UpgradeType), spec.Type))
        {
            throw new ArgumentException($"{spec.Type}: 유효한 업그레이드 종류가 아니다.", nameof(spec));
        }

        if (!(spec.BaseCost > 0) || double.IsInfinity(spec.BaseCost))
        {
            throw new ArgumentException($"{spec.Type}: 기본 비용은 0보다 큰 유한한 수여야 한다. 값: {spec.BaseCost}", nameof(spec));
        }

        if (!(spec.CostGrowthRate > 1) || double.IsInfinity(spec.CostGrowthRate))
        {
            throw new ArgumentException($"{spec.Type}: 비용 증가율은 1보다 큰 유한한 수여야 한다. 값: {spec.CostGrowthRate}", nameof(spec));
        }

        if (!(spec.EffectPerLevel > 0) || double.IsInfinity(spec.EffectPerLevel))
        {
            throw new ArgumentException($"{spec.Type}: 레벨당 효과는 0보다 큰 유한한 수여야 한다. 값: {spec.EffectPerLevel}", nameof(spec));
        }

        if (spec.MaxLevel <= 0)
        {
            throw new ArgumentException($"{spec.Type}: 최대 레벨은 0보다 커야 한다. 값: {spec.MaxLevel}", nameof(spec));
        }

        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, $"{spec.Type}: 레벨은 0부터 최대 레벨 {spec.MaxLevel}까지여야 한다.");
        }

        _spec = spec;
        Level = level;
    }

    public UpgradeSpec Spec => _spec;
    public UpgradeType Type => _spec.Type;
    public int Level { get; private set; }
    public bool IsMaxLevel => Level >= _spec.MaxLevel;

    // 지금 레벨에서 다음 레벨로 오르는 비용, 기본 비용 × 비용 증가율^레벨
    public Currency Cost => new Currency(_spec.CostCurrencyType, _spec.BaseCost * Math.Pow(_spec.CostGrowthRate, Level));

    // 지금 효과, 레벨당 효과 × 레벨
    public double Effect => _spec.EffectPerLevel * Level;

    public bool TryLevelUp()
    {
        // 최대 레벨이면 올리지 않고 실패로 돌려줌
        if (IsMaxLevel)
        {
            return false;
        }

        // 레벨을 하나 올림
        Level++;
        return true;
    }
}
