using System;
using NUnit.Framework;

// 재화 값 객체가 정해 둔 규칙을 지키는지 확인하는 테스트
public class CurrencyTests
{
    [Test]
    public void 음수_금액이면_만들_수_없다()
    {
        // 실행·확인: 음수 금액으로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Currency(CurrencyType.Gold, -1));
    }

    [Test]
    public void 같은_종류끼리_더하면_금액이_합쳐진다()
    {
        // 준비: 골드 두 개를 만든다.
        Currency left = new Currency(CurrencyType.Gold, 30);
        Currency right = new Currency(CurrencyType.Gold, 12);

        // 실행: 더한다.
        Currency result = left + right;

        // 확인: 금액이 42여야 한다.
        Assert.That(result.Amount, Is.EqualTo(42));
    }

    [Test]
    public void 같은_종류끼리_빼면_금액이_줄어든다()
    {
        // 준비: 골드 두 개를 만든다.
        Currency left = new Currency(CurrencyType.Gold, 30);
        Currency right = new Currency(CurrencyType.Gold, 12);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 금액이 18이어야 한다.
        Assert.That(result.Amount, Is.EqualTo(18));
    }

    [Test]
    public void 빼서_0보다_작아지면_0에서_멈춘다()
    {
        // 준비: 가진 것보다 큰 금액을 준비한다.
        Currency left = new Currency(CurrencyType.Gold, 5);
        Currency right = new Currency(CurrencyType.Gold, 12);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 금액이 0이어야 한다.
        Assert.That(result.Amount, Is.EqualTo(0));
    }

    [Test]
    public void 종류가_다르면_더할_수_없다()
    {
        // 준비: 골드와 젬을 만든다.
        Currency gold = new Currency(CurrencyType.Gold, 1);
        Currency gem = new Currency(CurrencyType.Gem, 1);

        // 실행·확인: 더하면 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(() => { Currency _ = gold + gem; });
    }

    [Test]
    public void 종류와_금액이_같으면_같은_값이다()
    {
        // 준비: 종류와 금액이 같은 재화 두 개를 만든다.
        Currency left = new Currency(CurrencyType.Gem, 7);
        Currency right = new Currency(CurrencyType.Gem, 7);

        // 실행: 같은지 묻는다.
        bool result = left == right;

        // 확인: 같아야 한다.
        Assert.That(result, Is.True);
    }
}
