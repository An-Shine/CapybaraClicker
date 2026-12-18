using System;
using System.Collections.Generic;
using NUnit.Framework;

// 서버 JSON을 업그레이드 기획 값 목록으로 바꾸는 Parse가 정해 둔 규칙을 지키는지 확인하는 테스트
public class ServerUpgradeSpecRepositoryTests
{
    private const string ClickFlatJson =
        "{\"type\":\"ClickFlat\",\"name\":\"클릭 강화\",\"description_format\":\"클릭 파워 +{0}\",\"cost_currency_type\":\"Gold\",\"base_cost\":10,\"cost_growth_rate\":1.15,\"effect_per_level\":1,\"max_level\":100}";

    private const string AutoFlatJson =
        "{\"type\":\"AutoFlat\",\"name\":\"오리 강화\",\"description_format\":\"자동 파워 +{0}\",\"cost_currency_type\":\"Gold\",\"base_cost\":25,\"cost_growth_rate\":1.15,\"effect_per_level\":1,\"max_level\":100}";

    [Test]
    public void 두_줄_JSON이면_두_개를_돌려준다()
    {
        // 실행: 두 줄짜리 배열 파싱
        IReadOnlyList<UpgradeSpec> specs = ServerUpgradeSpecRepository.Parse($"[{ClickFlatJson},{AutoFlatJson}]");

        // 확인: 개수 확인
        Assert.That(specs.Count, Is.EqualTo(2));
    }

    [Test]
    public void 종류_글자는_UpgradeType으로_바뀐다()
    {
        // 실행: 한 줄 파싱
        IReadOnlyList<UpgradeSpec> specs = ServerUpgradeSpecRepository.Parse($"[{ClickFlatJson}]");

        // 확인: 종류 확인
        Assert.That(specs[0].Type, Is.EqualTo(UpgradeType.ClickFlat));
    }

    [Test]
    public void snake_case_이름의_값이_제자리에_들어간다()
    {
        // 실행: 한 줄 파싱
        IReadOnlyList<UpgradeSpec> specs = ServerUpgradeSpecRepository.Parse($"[{ClickFlatJson}]");

        // 확인: base_cost가 BaseCost로 들어갔는지 확인
        Assert.That(specs[0].BaseCost, Is.EqualTo(10));
    }

    [TestCase("ClickFlat", "Gld")]
    [TestCase("clickflat", "Gold")]
    [TestCase("7", "Gold")]
    public void 없는_enum_이름이면_예외(string type, string currency)
    {
        // 준비: 종류나 재화 이름만 바꾼 JSON
        string json = $"[{ClickFlatJson.Replace("\"ClickFlat\"", $"\"{type}\"").Replace("\"Gold\"", $"\"{currency}\"")}]";

        // 실행·확인: 예외 확인
        Assert.Throws<InvalidOperationException>(() => ServerUpgradeSpecRepository.Parse(json));
    }

    [TestCase("")]
    [TestCase("null")]
    [TestCase("[{\"type\":")]
    public void 비었거나_깨진_JSON이면_예외(string json)
    {
        // 실행·확인: 예외 확인
        Assert.Throws<InvalidOperationException>(() => ServerUpgradeSpecRepository.Parse(json));
    }
}
