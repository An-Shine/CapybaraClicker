using System;
using UnityEngine;

// 업그레이드 한 줄의 기획 값, 서버에서 받은 값으로 만들고 코드에서는 읽기만 함
[Serializable]
public class UpgradeSpec
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _name;
    [SerializeField] private string _descriptionFormat;
    [SerializeField] private CurrencyType _costCurrencyType;
    [SerializeField] private double _baseCost;
    [SerializeField] private double _costGrowthRate;
    [SerializeField] private double _effectPerLevel;
    [SerializeField] private int _maxLevel;

    public UpgradeType Type => _type;
    public string Name => _name;

    // 설명 형식, 효과 값 자리는 {0}으로 적음
    public string DescriptionFormat => _descriptionFormat;
    public CurrencyType CostCurrencyType => _costCurrencyType;
    public double BaseCost => _baseCost;

    // 레벨이 오를 때마다 비용에 곱해지는 배율
    public double CostGrowthRate => _costGrowthRate;
    public double EffectPerLevel => _effectPerLevel;
    public int MaxLevel => _maxLevel;

    // 테스트용 빈 생성자
    public UpgradeSpec()
    {
    }

    // 서버에서 받은 값으로 만드는 생성자, 값 검사는 Upgrade 생성자가 맡음
    public UpgradeSpec(UpgradeType type, string name, string descriptionFormat, CurrencyType costCurrencyType,
        double baseCost, double costGrowthRate, double effectPerLevel, int maxLevel)
    {
        // 받은 값을 그대로 보관
        _type = type;
        _name = name;
        _descriptionFormat = descriptionFormat;
        _costCurrencyType = costCurrencyType;
        _baseCost = baseCost;
        _costGrowthRate = costGrowthRate;
        _effectPerLevel = effectPerLevel;
        _maxLevel = maxLevel;
    }
}
