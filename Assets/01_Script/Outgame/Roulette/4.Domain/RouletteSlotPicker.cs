using System;
using System.Collections.Generic;

// 가중치와 0 이상 1 미만의 값으로 룰렛 칸 번호를 고르는 클래스
public static class RouletteSlotPicker
{
    public static int Pick(IReadOnlyList<RouletteSlot> slots, double roll)
    {
        // 입력 검사
        if (slots == null)
        {
            throw new ArgumentNullException(nameof(slots));
        }

        if (slots.Count == 0)
        {
            throw new ArgumentException("칸 목록이 비어 있다.", nameof(slots));
        }

        if (roll < 0 || roll >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(roll));
        }

        // 가중치 합 계산
        double total = 0;
        foreach (RouletteSlot slot in slots)
        {
            total += slot.Weight;
        }

        // 누적 가중치가 목표값을 넘는 칸 찾기
        double target = roll * total;
        double accumulated = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            accumulated += slots[i].Weight;
            if (target < accumulated)
            {
                return i;
            }
        }

        // 부동소수점 오차 대비 마지막 칸
        return slots.Count - 1;
    }
}
