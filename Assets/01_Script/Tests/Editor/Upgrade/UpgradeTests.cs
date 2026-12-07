using System;
using System.Reflection;
using NUnit.Framework;

// 업그레이드 엔티티가 정해 둔 규칙을 지키는지 확인하는 테스트
public class UpgradeTests
{
    private const double BaseCost = 10;
    private const double GrowthRate = 2;
    private const double EffectPerLevel = 3;
    private const int MaxLevel = 5;

    [Test]
    public void 레벨_0이면_비용은_기본_비용이다()
    {
        // 준비: 레벨 0 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 비용을 읽는다.
        double cost = upgrade.Cost.Amount;

        // 확인: 기본 비용이어야 한다.
        Assert.That(cost, Is.EqualTo(BaseCost));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 레벨 0 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 레벨을 하나 올린다.
        upgrade.TryLevelUp();

        // 확인: 비용이 기본 비용 × 증가율이어야 한다.
        Assert.That(upgrade.Cost.Amount, Is.EqualTo(BaseCost * GrowthRate));
    }

    [Test]
    public void 레벨_3이면_효과는_레벨당_효과의_3배이다()
    {
        // 준비: 레벨 3 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 3);

        // 실행: 효과를 읽는다.
        double effect = upgrade.Effect;

        // 확인: 레벨당 효과 × 3이어야 한다.
        Assert.That(effect, Is.EqualTo(EffectPerLevel * 3));
    }

    [Test]
    public void 최대_레벨이면_레벨업은_실패한다()
    {
        // 준비: 최대 레벨 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        bool result = upgrade.TryLevelUp();

        // 확인: 실패해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 최대_레벨이면_레벨은_오르지_않는다()
    {
        // 준비: 최대 레벨 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 그대로여야 한다.
        Assert.That(upgrade.Level, Is.EqualTo(MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 실행·확인: 레벨 -1로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(CreateSpec(), -1));
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 실행·확인: 최대 레벨 + 1로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(CreateSpec(), MaxLevel + 1));
    }

    // UpgradeSpec은 생성자가 없고 필드가 직렬화 전용이라 리플렉션으로 값을 넣음
    private static UpgradeSpec CreateSpec()
    {
        UpgradeSpec spec = new UpgradeSpec();
        SetField(spec, "_type", UpgradeType.ClickFlat);
        SetField(spec, "_costCurrencyType", CurrencyType.Gold);
        SetField(spec, "_baseCost", BaseCost);
        SetField(spec, "_costGrowthRate", GrowthRate);
        SetField(spec, "_effectPerLevel", EffectPerLevel);
        SetField(spec, "_maxLevel", MaxLevel);
        return spec;
    }

    private static void SetField(UpgradeSpec spec, string name, object value)
    {
        typeof(UpgradeSpec).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(spec, value);
    }
}
