using System.Collections.Generic;
using UnityEngine;

// 룰렛 하루 횟수와 휠 6칸 표, 표 검사를 들고 있는 ScriptableObject
[CreateAssetMenu(fileName = "RouletteSpecTable", menuName = "CapybaraClicker/Roulette Spec Table")]
public class RouletteSpecTableSO : ScriptableObject
{
    public const int SlotCount = 6;

    [SerializeField] private int _dailySpinCount = 3;
    [SerializeField] private List<RouletteSlot> _slots;

    public int DailySpinCount => _dailySpinCount;
    public IReadOnlyList<RouletteSlot> Slots => _slots;

    public bool TryValidate(out string error)
    {
        // 줄 수 확인
        int count = _slots == null ? 0 : _slots.Count;
        if (count != SlotCount)
        {
            error = $"보상 표의 줄 수가 {count}이다. {SlotCount}줄이어야 한다.";
            return false;
        }

        // 하루 횟수 확인
        if (_dailySpinCount <= 0)
        {
            error = $"하루 횟수가 {_dailySpinCount}이다. 1 이상이어야 한다.";
            return false;
        }

        // 칸마다 확인
        for (int i = 0; i < count; i++)
        {
            RouletteSlot slot = _slots[i];
            if (slot == null)
            {
                error = $"{i}번 칸이 비어 있다.";
                return false;
            }

            if (slot.CurrencyType != CurrencyType.Gold && slot.CurrencyType != CurrencyType.Gem)
            {
                error = $"{i}번 칸의 재화가 {(int)slot.CurrencyType}이다. 골드나 젬이어야 한다.";
                return false;
            }

            if (double.IsNaN(slot.Amount) || double.IsInfinity(slot.Amount) || slot.Amount <= 0)
            {
                error = $"{i}번 칸의 개수가 {slot.Amount}이다. 0보다 큰 유한한 수여야 한다.";
                return false;
            }

            if (slot.Weight <= 0)
            {
                error = $"{i}번 칸의 가중치가 {slot.Weight}이다. 1 이상이어야 한다.";
                return false;
            }
        }

        // 통과
        error = null;
        return true;
    }
}
