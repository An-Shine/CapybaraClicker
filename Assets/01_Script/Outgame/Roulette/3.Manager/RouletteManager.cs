using System;
using System.Collections.Generic;
using UnityEngine;

// 룰렛 보상 표를 시작할 때 검사하고 휠 칸과 하루 횟수를 내보내는 싱글톤 클래스
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private RouletteSpecTableSO _specTable;

    public IReadOnlyList<RouletteSlot> Slots => _specTable.Slots;

    public int DailySpinCount => _specTable.DailySpinCount;

    protected override void OnAwake()
    {
        // 표가 없으면 시작할 수 없음
        if (_specTable == null)
        {
            throw new InvalidOperationException("RouletteSpecTableSO가 연결되지 않았다.");
        }

        // 표가 틀리면 무엇이 틀렸는지 예외로 알림
        if (!_specTable.TryValidate(out string error))
        {
            throw new InvalidOperationException($"룰렛 보상 표가 틀렸다. {error}");
        }
    }
}
