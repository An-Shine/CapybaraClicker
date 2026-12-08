using System;
using UnityEngine;

// 출석 보상 표 한 줄의 기획 값, Inspector에서 넣고 코드에서는 읽기만 함
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType => _currencyType;
    public double Amount => _amount;
}
