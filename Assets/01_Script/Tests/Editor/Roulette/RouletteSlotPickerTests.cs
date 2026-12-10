using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;

// 가중치와 roll로 칸을 고르는 규칙과 잘못된 입력 거부를 확인하는 테스트
public class RouletteSlotPickerTests
{
    [Test]
    public void 가중치_40_25_15_10_7_3인_6칸에서_roll_0이면_0번_칸을_돌려준다()
    {
        // 준비: 가중치 6칸 생성
        List<RouletteSlot> slots = CreateSlots(40, 25, 15, 10, 7, 3);

        // 실행: roll 0으로 뽑기
        int index = RouletteSlotPicker.Pick(slots, 0);

        // 확인: 0번 칸인지 확인
        Assert.That(index, Is.EqualTo(0));
    }

    [Test]
    public void 같은_6칸에서_roll_0_39이면_0번_칸을_돌려준다()
    {
        // 준비: 가중치 6칸 생성
        List<RouletteSlot> slots = CreateSlots(40, 25, 15, 10, 7, 3);

        // 실행: roll 0.39로 뽑기
        int index = RouletteSlotPicker.Pick(slots, 0.39);

        // 확인: 0번 칸인지 확인
        Assert.That(index, Is.EqualTo(0));
    }

    [Test]
    public void 같은_6칸에서_roll_0_40이면_1번_칸을_돌려준다()
    {
        // 준비: 가중치 6칸 생성
        List<RouletteSlot> slots = CreateSlots(40, 25, 15, 10, 7, 3);

        // 실행: roll 0.40으로 뽑기
        int index = RouletteSlotPicker.Pick(slots, 0.40);

        // 확인: 1번 칸인지 확인
        Assert.That(index, Is.EqualTo(1));
    }

    [Test]
    public void 같은_6칸에서_roll_0_9999이면_5번_칸을_돌려준다()
    {
        // 준비: 가중치 6칸 생성
        List<RouletteSlot> slots = CreateSlots(40, 25, 15, 10, 7, 3);

        // 실행: roll 0.9999로 뽑기
        int index = RouletteSlotPicker.Pick(slots, 0.9999);

        // 확인: 5번 칸인지 확인
        Assert.That(index, Is.EqualTo(5));
    }

    [Test]
    public void 가중치가_모두_1인_6칸에서_roll_0_5이면_3번_칸을_돌려준다()
    {
        // 준비: 가중치 모두 1인 6칸 생성
        List<RouletteSlot> slots = CreateSlots(1, 1, 1, 1, 1, 1);

        // 실행: roll 0.5로 뽑기
        int index = RouletteSlotPicker.Pick(slots, 0.5);

        // 확인: 3번 칸인지 확인
        Assert.That(index, Is.EqualTo(3));
    }

    [Test]
    public void roll_1_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 가중치 6칸 생성
        List<RouletteSlot> slots = CreateSlots(40, 25, 15, 10, 7, 3);

        // 실행·확인: roll 1.0으로 뽑으면 예외
        Assert.Throws<ArgumentOutOfRangeException>(() => RouletteSlotPicker.Pick(slots, 1.0));
    }

    [Test]
    public void roll_음수_0_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 가중치 6칸 생성
        List<RouletteSlot> slots = CreateSlots(40, 25, 15, 10, 7, 3);

        // 실행·확인: roll -0.1로 뽑으면 예외
        Assert.Throws<ArgumentOutOfRangeException>(() => RouletteSlotPicker.Pick(slots, -0.1));
    }

    [Test]
    public void slots가_null이면_ArgumentNullException을_던진다()
    {
        // 실행·확인: null 목록으로 뽑으면 예외
        Assert.Throws<ArgumentNullException>(() => RouletteSlotPicker.Pick(null, 0.5));
    }

    [Test]
    public void slots가_빈_목록이면_ArgumentException을_던진다()
    {
        // 준비: 빈 목록 생성
        List<RouletteSlot> slots = new List<RouletteSlot>();

        // 실행·확인: 빈 목록으로 뽑으면 예외
        Assert.Throws<ArgumentException>(() => RouletteSlotPicker.Pick(slots, 0.5));
    }

    private static List<RouletteSlot> CreateSlots(params int[] weights)
    {
        List<RouletteSlot> slots = new List<RouletteSlot>();
        foreach (int weight in weights)
        {
            slots.Add(CreateSlot(weight));
        }

        return slots;
    }

    // RouletteSlot은 필드가 직렬화 전용이라 리플렉션으로 값을 넣음
    private static RouletteSlot CreateSlot(int weight)
    {
        RouletteSlot slot = new RouletteSlot();
        SetField(slot, "_currencyType", CurrencyType.Gem);
        SetField(slot, "_amount", 1d);
        SetField(slot, "_weight", weight);
        return slot;
    }

    private static void SetField(object target, string name, object value)
    {
        target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);
    }
}
