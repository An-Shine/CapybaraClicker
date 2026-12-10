using System;
using UnityEngine;

// 룰렛 휠 한 칸의 재화 종류, 개수, 가중치
[Serializable]
public class RouletteSlot
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;
    [SerializeField] private int _weight;

    public CurrencyType CurrencyType => _currencyType;
    public double Amount => _amount;
    public int Weight => _weight;
}
