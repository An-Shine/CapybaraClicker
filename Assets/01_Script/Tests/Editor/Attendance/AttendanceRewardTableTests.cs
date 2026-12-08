using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// 출석 보상 한 줄과 보상 표 검사가 정해 둔 규칙을 지키는지 확인하는 테스트
public class AttendanceRewardTableTests
{
    private readonly List<AttendanceRewardTableSO> _tables = new List<AttendanceRewardTableSO>();

    [TearDown]
    public void TearDown()
    {
        // 테스트에서 만든 표 정리
        foreach (AttendanceRewardTableSO table in _tables)
        {
            Object.DestroyImmediate(table);
        }

        _tables.Clear();
    }

    [Test]
    public void 재화를_젬으로_넣은_줄이면_CurrencyType은_Gem이다()
    {
        // 준비: 젬 5 줄 생성
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 5);

        // 실행: 재화 종류 읽기
        CurrencyType type = reward.CurrencyType;

        // 확인: 젬인지 확인
        Assert.That(type, Is.EqualTo(CurrencyType.Gem));
    }

    [Test]
    public void 금액을_5로_넣은_줄이면_Amount는_5이다()
    {
        // 준비: 젬 5 줄 생성
        AttendanceReward reward = CreateReward(CurrencyType.Gem, 5);

        // 실행: 금액 읽기
        double amount = reward.Amount;

        // 확인: 5인지 확인
        Assert.That(amount, Is.EqualTo(5));
    }

    [Test]
    public void 맞는_표이면_true를_돌려준다()
    {
        // 준비: 맞는 표 생성
        AttendanceRewardTableSO table = CreateTable(CreateCorrectRewards());

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 통과인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 맞는_표이면_error는_null이다()
    {
        // 준비: 맞는 표 생성
        AttendanceRewardTableSO table = CreateTable(CreateCorrectRewards());

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 오류 문구가 없는지 확인
        Assert.That(error, Is.Null);
    }

    [Test]
    public void 맞는_표이면_Rewards의_3번째_줄은_젬_5이다()
    {
        // 준비: 맞는 표 생성, 3번째 줄은 젬 5
        List<AttendanceReward> rewards = CreateCorrectRewards();
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 3번째 줄 읽기
        AttendanceReward third = table.Rewards[2];

        // 확인: 넣은 젬 5 줄과 같은지 확인
        Assert.That(third, Is.SameAs(rewards[2]));
    }

    [Test]
    public void 맞는_표에서_줄_하나를_뺀_6줄이면_false를_돌려준다()
    {
        // 준비: 맞는 표에서 마지막 줄을 뺀 6줄 표 생성
        List<AttendanceReward> rewards = CreateCorrectRewards();
        rewards.RemoveAt(6);
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 표가_6줄이면_error에_줄_수와_6이_들어_있다()
    {
        // 준비: 6줄 표 생성
        List<AttendanceReward> rewards = CreateCorrectRewards();
        rewards.RemoveAt(6);
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 오류 문구에 줄 수와 6이 있는지 확인
        Assert.That(error, Does.Contain("줄 수").And.Contain("6"));
    }

    [Test]
    public void 맞는_표에_100_골드_줄을_더한_8줄이면_false를_돌려준다()
    {
        // 준비: 맞는 표에 100 골드 줄을 더한 8줄 표 생성
        List<AttendanceReward> rewards = CreateCorrectRewards();
        rewards.Add(CreateReward(CurrencyType.Gold, 100));
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 표가_8줄이면_error에_줄_수와_8이_들어_있다()
    {
        // 준비: 8줄 표 생성
        List<AttendanceReward> rewards = CreateCorrectRewards();
        rewards.Add(CreateReward(CurrencyType.Gold, 100));
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 오류 문구에 줄 수와 8이 있는지 확인
        Assert.That(error, Does.Contain("줄 수").And.Contain("8"));
    }

    [Test]
    public void 표가_0줄이면_false를_돌려준다()
    {
        // 준비: 빈 표 생성
        AttendanceRewardTableSO table = CreateTable(new List<AttendanceReward>());

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 표의_3일째_금액이_0이면_false를_돌려준다()
    {
        // 준비: 3일째를 젬 0으로 바꾼 표 생성
        List<AttendanceReward> rewards = CreateCorrectRewards();
        rewards[2] = CreateReward(CurrencyType.Gem, 0);
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 표의_3일째_금액이_0이면_error에_3일째가_들어_있다()
    {
        // 준비: 3일째를 젬 0으로 바꾼 표 생성
        List<AttendanceReward> rewards = CreateCorrectRewards();
        rewards[2] = CreateReward(CurrencyType.Gem, 0);
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 오류 문구에 3일째가 있는지 확인
        Assert.That(error, Does.Contain("3일째"));
    }

    [Test]
    public void 모든_줄_금액이_0점01이면_true를_돌려준다()
    {
        // 준비: 모든 줄이 골드 0.01인 7줄 표 생성
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        for (int i = 0; i < AttendanceRewardTableSO.DayCount; i++)
        {
            rewards.Add(CreateReward(CurrencyType.Gold, 0.01));
        }

        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 통과인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 표의_5일째_금액이_마이너스_100이면_false를_돌려준다()
    {
        // 준비: 5일째를 골드 -100으로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(5, CreateReward(CurrencyType.Gold, -100));

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 표의_5일째_금액이_NaN이면_false를_돌려준다()
    {
        // 준비: 5일째를 골드 NaN으로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(5, CreateReward(CurrencyType.Gold, double.NaN));

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 표의_5일째_금액이_무한대이면_false를_돌려준다()
    {
        // 준비: 5일째를 골드 무한대로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(5, CreateReward(CurrencyType.Gold, double.PositiveInfinity));

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 표의_2일째_재화가_CurrencyType_Count이면_false를_돌려준다()
    {
        // 준비: 2일째 재화를 Count로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(2, CreateReward(CurrencyType.Count, 100));

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 표의_2일째_재화가_CurrencyType_Count이면_error에_2일째가_들어_있다()
    {
        // 준비: 2일째 재화를 Count로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(2, CreateReward(CurrencyType.Count, 100));

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 오류 문구에 2일째가 있는지 확인
        Assert.That(error, Does.Contain("2일째"));
    }

    [Test]
    public void 표의_4일째_줄이_null이면_false를_돌려준다()
    {
        // 준비: 4일째 줄을 null로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(4, null);

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 표의_4일째_줄이_null이면_error에_4일째가_들어_있다()
    {
        // 준비: 4일째 줄을 null로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(4, null);

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 오류 문구에 4일째가 있는지 확인
        Assert.That(error, Does.Contain("4일째"));
    }

    [Test]
    public void 표의_5일째_금액이_마이너스_100이면_error에_5일째가_들어_있다()
    {
        // 준비: 5일째를 골드 -100으로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(5, CreateReward(CurrencyType.Gold, -100));

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 오류 문구에 5일째가 있는지 확인
        Assert.That(error, Does.Contain("5일째"));
    }

    [Test]
    public void 표의_5일째_금액이_NaN이면_error에_5일째가_들어_있다()
    {
        // 준비: 5일째를 골드 NaN으로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(5, CreateReward(CurrencyType.Gold, double.NaN));

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 오류 문구에 5일째가 있는지 확인
        Assert.That(error, Does.Contain("5일째"));
    }

    [Test]
    public void 표의_5일째_금액이_무한대이면_error에_5일째가_들어_있다()
    {
        // 준비: 5일째를 골드 무한대로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(5, CreateReward(CurrencyType.Gold, double.PositiveInfinity));

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 오류 문구에 5일째가 있는지 확인
        Assert.That(error, Does.Contain("5일째"));
    }

    [Test]
    public void 표의_2일째_금액이_0이고_5일째_금액이_마이너스_1이면_error에_2일째가_들어_있다()
    {
        // 준비: 2일째를 골드 0, 5일째를 골드 -1로 바꾼 표 생성
        List<AttendanceReward> rewards = CreateCorrectRewards();
        rewards[1] = CreateReward(CurrencyType.Gold, 0);
        rewards[4] = CreateReward(CurrencyType.Gold, -1);
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 첫 번째로 틀린 2일째를 알리는지 확인
        Assert.That(error, Does.Contain("2일째"));
    }

    [Test]
    public void 표의_2일째_재화가_CurrencyType_범위_밖_값_99이면_false를_돌려준다()
    {
        // 준비: 2일째 재화를 범위 밖 값 99로 바꾼 표 생성
        AttendanceRewardTableSO table = CreateTableWithDay(2, CreateReward((CurrencyType)99, 100));

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 표가_6줄_3일째_금액_0_2일째_재화_Count_4일째_null_가운데_어느_경우든_실패하면_error는_비어_있지_않다()
    {
        // 준비: 6줄 표, 3일째 금액 0 표, 2일째 재화 Count 표, 4일째 null 표 생성
        List<AttendanceReward> sixRows = CreateCorrectRewards();
        sixRows.RemoveAt(6);
        AttendanceRewardTableSO[] tables =
        {
            CreateTable(sixRows),
            CreateTableWithDay(3, CreateReward(CurrencyType.Gem, 0)),
            CreateTableWithDay(2, CreateReward(CurrencyType.Count, 100)),
            CreateTableWithDay(4, null),
        };

        // 실행: 표마다 검사해 오류 문구 모으기
        List<string> errors = new List<string>();
        foreach (AttendanceRewardTableSO table in tables)
        {
            table.TryValidate(out string error);
            errors.Add(error);
        }

        // 확인: 비어 있는 오류 문구가 없는지 확인
        Assert.That(errors, Has.None.Null.And.None.EqualTo(string.Empty));
    }

    // 100 골드 / 100 골드 / 젬 5 / 100 골드 / 100 골드 / 젬 5 / 젬 5의 맞는 7줄
    private static List<AttendanceReward> CreateCorrectRewards()
    {
        return new List<AttendanceReward>
        {
            CreateReward(CurrencyType.Gold, 100),
            CreateReward(CurrencyType.Gold, 100),
            CreateReward(CurrencyType.Gem, 5),
            CreateReward(CurrencyType.Gold, 100),
            CreateReward(CurrencyType.Gold, 100),
            CreateReward(CurrencyType.Gem, 5),
            CreateReward(CurrencyType.Gem, 5),
        };
    }

    // 맞는 표에서 한 일째 줄만 바꾼 표
    private AttendanceRewardTableSO CreateTableWithDay(int day, AttendanceReward reward)
    {
        List<AttendanceReward> rewards = CreateCorrectRewards();
        rewards[day - 1] = reward;
        return CreateTable(rewards);
    }

    // AttendanceRewardTableSO는 목록 필드가 직렬화 전용이라 리플렉션으로 값을 넣음
    private AttendanceRewardTableSO CreateTable(List<AttendanceReward> rewards)
    {
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        SetField(table, "_rewards", rewards);
        _tables.Add(table);
        return table;
    }

    // AttendanceReward는 생성자가 없고 필드가 직렬화 전용이라 리플렉션으로 값을 넣음
    private static AttendanceReward CreateReward(CurrencyType type, double amount)
    {
        AttendanceReward reward = new AttendanceReward();
        SetField(reward, "_currencyType", type);
        SetField(reward, "_amount", amount);
        return reward;
    }

    private static void SetField(object target, string name, object value)
    {
        target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);
    }
}
