using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// 룰렛 칸과 룰렛 표 검사가 정해 둔 규칙을 지키는지 확인하는 테스트
public class RouletteSpecTableTests
{
    private readonly List<RouletteSpecTableSO> _tables = new List<RouletteSpecTableSO>();

    [TearDown]
    public void TearDown()
    {
        // 테스트에서 만든 표 정리
        foreach (RouletteSpecTableSO table in _tables)
        {
            Object.DestroyImmediate(table);
        }

        _tables.Clear();
    }

    [Test]
    public void 하루_횟수_3에_맞는_6칸이면_true를_돌려준다()
    {
        // 준비: 맞는 표 생성
        RouletteSpecTableSO table = CreateTable(3, CreateCorrectSlots());

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 통과인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 맞는_표를_통과하면_error는_null이다()
    {
        // 준비: 맞는 표 생성
        RouletteSpecTableSO table = CreateTable(3, CreateCorrectSlots());

        // 실행: 표 검사
        table.TryValidate(out string error);

        // 확인: 오류 문구가 비었는지 확인
        Assert.That(error, Is.Null);
    }

    [Test]
    public void 첫_칸만_골드_100인_6칸_표이면_true를_돌려준다()
    {
        // 준비: 0번 칸을 골드 100으로 바꾼 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[0] = CreateSlot(CurrencyType.Gold, 100, 40);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 통과인지 확인
        Assert.That(result, Is.True);
    }

    [Test]
    public void 줄_수가_5이면_false를_돌려주고_error에_5가_들어간다()
    {
        // 준비: 5칸 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots.RemoveAt(5);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 줄 수 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("5"));
    }

    [Test]
    public void 줄_수가_7이면_false를_돌려주고_error에_7이_들어간다()
    {
        // 준비: 7칸 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots.Add(CreateSlot(CurrencyType.Gem, 1, 1));
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 줄 수 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("7"));
    }

    [Test]
    public void 하루_횟수_0이면_false를_돌려주고_error에_0이_들어간다()
    {
        // 준비: 하루 횟수 0 표 생성
        RouletteSpecTableSO table = CreateTable(0, CreateCorrectSlots());

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 횟수 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("0"));
    }

    [Test]
    public void 하루_횟수_음수_1이면_false를_돌려주고_error에_음수_1이_들어간다()
    {
        // 준비: 하루 횟수 -1 표 생성
        RouletteSpecTableSO table = CreateTable(-1, CreateCorrectSlots());

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 횟수 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("-1"));
    }

    [Test]
    public void 한_칸의_개수가_0이면_false를_돌려주고_error에_0이_들어간다()
    {
        // 준비: 개수 0 칸이 있는 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot(CurrencyType.Gem, 0, 25);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 개수 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("0"));
    }

    [Test]
    public void 한_칸의_개수가_음수_1이면_false를_돌려주고_error에_음수_1이_들어간다()
    {
        // 준비: 개수 -1 칸이 있는 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot(CurrencyType.Gem, -1, 25);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 개수 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("-1"));
    }

    [Test]
    public void 한_칸의_개수가_무한대이면_false를_돌려주고_error에_무한대_값_문구가_들어간다()
    {
        // 준비: 개수 무한대 칸이 있는 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot(CurrencyType.Gem, double.PositiveInfinity, 25);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 무한대 값 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain(double.PositiveInfinity.ToString()));
    }

    [Test]
    public void 한_칸의_개수가_NaN이면_false를_돌려주고_error에_NaN이_들어간다()
    {
        // 준비: 개수 NaN 칸이 있는 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot(CurrencyType.Gem, double.NaN, 25);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 NaN 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("NaN"));
    }

    [Test]
    public void 한_칸의_가중치가_0이면_false를_돌려주고_error에_0이_들어간다()
    {
        // 준비: 가중치 0 칸이 있는 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot(CurrencyType.Gem, 2, 0);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 가중치 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("0"));
    }

    [Test]
    public void 한_칸의_가중치가_음수_1이면_false를_돌려주고_error에_음수_1이_들어간다()
    {
        // 준비: 가중치 -1 칸이 있는 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot(CurrencyType.Gem, 2, -1);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 가중치 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("-1"));
    }

    [Test]
    public void 한_칸의_재화가_99이면_false를_돌려주고_error에_99가_들어간다()
    {
        // 준비: 재화 99 칸이 있는 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot((CurrencyType)99, 2, 25);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 재화 값 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("99"));
    }

    [Test]
    public void 칸_2가_빈_줄이면_false를_돌려주고_error에_2번_칸이_들어간다()
    {
        // 준비: 2번 칸이 null인 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[2] = null;
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 칸 번호 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("2번 칸"));
    }

    [Test]
    public void 하루_횟수를_3으로_넣으면_DailySpinCount는_3이다()
    {
        // 준비: 하루 횟수 3 표 생성
        RouletteSpecTableSO table = CreateTable(3, CreateCorrectSlots());

        // 실행: 하루 횟수 읽기
        int count = table.DailySpinCount;

        // 확인: 3인지 확인
        Assert.That(count, Is.EqualTo(3));
    }

    [Test]
    public void 여섯_칸을_넣으면_Slots의_Count는_6이다()
    {
        // 준비: 6칸 표 생성
        RouletteSpecTableSO table = CreateTable(3, CreateCorrectSlots());

        // 실행: 칸 목록 읽기
        int count = table.Slots.Count;

        // 확인: 6인지 확인
        Assert.That(count, Is.EqualTo(6));
    }

    [Test]
    public void 재화를_젬으로_넣은_칸이면_CurrencyType은_Gem이다()
    {
        // 준비: 젬 칸 생성
        RouletteSlot slot = CreateSlot(CurrencyType.Gem, 5, 40);

        // 실행: 재화 종류 읽기
        CurrencyType type = slot.CurrencyType;

        // 확인: 젬인지 확인
        Assert.That(type, Is.EqualTo(CurrencyType.Gem));
    }

    [Test]
    public void 개수를_5로_넣은_칸이면_Amount는_5이다()
    {
        // 준비: 개수 5 칸 생성
        RouletteSlot slot = CreateSlot(CurrencyType.Gem, 5, 40);

        // 실행: 개수 읽기
        double amount = slot.Amount;

        // 확인: 5인지 확인
        Assert.That(amount, Is.EqualTo(5));
    }

    [Test]
    public void 가중치를_40으로_넣은_칸이면_Weight는_40이다()
    {
        // 준비: 가중치 40 칸 생성
        RouletteSlot slot = CreateSlot(CurrencyType.Gem, 5, 40);

        // 실행: 가중치 읽기
        int weight = slot.Weight;

        // 확인: 40인지 확인
        Assert.That(weight, Is.EqualTo(40));
    }

    [Test]
    public void 칸_1의_개수가_0이면_false를_돌려주고_error에_1번_칸이_들어간다()
    {
        // 준비: 1번 칸의 개수가 0인 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot(CurrencyType.Gem, 0, 25);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 칸 번호 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("1번 칸"));
    }

    [Test]
    public void 한_칸의_개수가_음의_무한대이면_false를_돌려주고_error에_음의_무한대_값_문구가_들어간다()
    {
        // 준비: 개수 음의 무한대 칸이 있는 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot(CurrencyType.Gem, double.NegativeInfinity, 25);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 음의 무한대 값 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain(double.NegativeInfinity.ToString()));
    }

    [Test]
    public void 칸_0이_빈_줄이면_false를_돌려주고_error에_0번_칸이_들어간다()
    {
        // 준비: 0번 칸이 null인 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[0] = null;
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 칸 번호 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("0번 칸"));
    }

    [Test]
    public void 칸_5가_빈_줄이면_false를_돌려주고_error에_5번_칸이_들어간다()
    {
        // 준비: 5번 칸이 null인 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[5] = null;
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 칸 번호 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("5번 칸"));
    }

    [Test]
    public void 칸_목록이_null이면_false를_돌려준다()
    {
        // 준비: 칸 목록이 null인 표 생성
        RouletteSpecTableSO table = CreateTable(3, null);

        // 실행: 표 검사
        bool result = table.TryValidate(out _);

        // 확인: 실패인지 확인
        Assert.That(result, Is.False);
    }

    [Test]
    public void 한_칸의_재화가_음수_1이면_false를_돌려주고_error에_음수_1이_들어간다()
    {
        // 준비: 재화 -1 칸이 있는 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot((CurrencyType)(-1), 2, 25);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 재화 값 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("-1"));
    }

    [Test]
    public void 칸_3의_가중치가_0이면_false를_돌려주고_error에_3번_칸이_들어간다()
    {
        // 준비: 3번 칸의 가중치가 0인 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[3] = CreateSlot(CurrencyType.Gem, 5, 0);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 칸 번호 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("3번 칸"));
    }

    [Test]
    public void 칸_1의_개수가_0이면_false를_돌려주고_error에_개수가_0이다가_들어간다()
    {
        // 준비: 1번 칸의 개수가 0인 표 생성
        List<RouletteSlot> slots = CreateCorrectSlots();
        slots[1] = CreateSlot(CurrencyType.Gem, 0, 25);
        RouletteSpecTableSO table = CreateTable(3, slots);

        // 실행: 표 검사
        bool result = table.TryValidate(out string error);

        // 확인: 실패와 개수 값 문구 확인
        Assert.That(result, Is.False);
        Assert.That(error, Does.Contain("개수가 0이다"));
    }

    private static List<RouletteSlot> CreateCorrectSlots()
    {
        return new List<RouletteSlot>
        {
            CreateSlot(CurrencyType.Gem, 1, 40),
            CreateSlot(CurrencyType.Gem, 2, 25),
            CreateSlot(CurrencyType.Gem, 3, 15),
            CreateSlot(CurrencyType.Gem, 5, 10),
            CreateSlot(CurrencyType.Gem, 10, 7),
            CreateSlot(CurrencyType.Gem, 30, 3),
        };
    }

    private RouletteSpecTableSO CreateTable(int dailySpinCount, List<RouletteSlot> slots)
    {
        RouletteSpecTableSO table = ScriptableObject.CreateInstance<RouletteSpecTableSO>();
        SetField(table, "_dailySpinCount", dailySpinCount);
        SetField(table, "_slots", slots);
        _tables.Add(table);
        return table;
    }

    // RouletteSlot은 생성자가 없고 필드가 직렬화 전용이라 리플렉션으로 값을 넣음
    private static RouletteSlot CreateSlot(CurrencyType type, double amount, int weight)
    {
        RouletteSlot slot = new RouletteSlot();
        SetField(slot, "_currencyType", type);
        SetField(slot, "_amount", amount);
        SetField(slot, "_weight", weight);
        return slot;
    }

    private static void SetField(object target, string name, object value)
    {
        target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);
    }
}
