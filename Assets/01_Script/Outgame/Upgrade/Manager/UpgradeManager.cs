using System;
using System.Collections.Generic;
using UnityEngine;

// 업그레이드 다섯 종류의 지금 레벨을 들고 레벨 올리기와 저장을 맡는 싱글톤 클래스. 구매는 하지 않는다.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Upgrade[] _upgrades = new Upgrade[Enum.GetValues(typeof(UpgradeType)).Length];
    private IUpgradeRepository _repository;

    // 레벨이 오를 때마다 오른 업그레이드를 담아 한 번 호출되는 이벤트.
    public event Action<Upgrade> OnUpgradeChanged;

    protected override void OnAwake()
    {
        // 테이블이 없으면 만들 수 없다.
        if (_specTable == null)
        {
            throw new InvalidOperationException("UpgradeSpecTableSO가 연결되지 않았다.");
        }

        // 레벨을 저장하고 불러올 저장소를 만든다.
        _repository = new PlayerPrefsUpgradeRepository();

        // 테이블 줄마다 저장된 레벨의 Upgrade를 종류 자리에 넣는다.
        List<UpgradeType> duplicated = new List<UpgradeType>();
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            int index = (int)spec.Type;
            if (index >= 0 && index < _upgrades.Length && _upgrades[index] != null)
            {
                duplicated.Add(spec.Type);
                continue;
            }

            // 저장된 레벨은 0~MaxLevel로 맞춘다. 잘못된 기획 값은 Upgrade 생성자가 예외로 알린다.
            int level = Mathf.Clamp(_repository.LoadLevel(spec.Type), 0, Mathf.Max(spec.MaxLevel, 0));
            _upgrades[index] = new Upgrade(spec, level);
        }

        // 겹친 종류와 빠진 종류를 모아 예외로 알린다.
        List<UpgradeType> missing = new List<UpgradeType>();
        for (int i = 0; i < _upgrades.Length; i++)
        {
            if (_upgrades[i] == null)
            {
                missing.Add((UpgradeType)i);
            }
        }

        if (duplicated.Count > 0 || missing.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 테이블은 다섯 종류가 한 번씩 있어야 한다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }
    }

    public Upgrade Get(UpgradeType type)
    {
        // 해당 종류의 업그레이드를 돌려준다.
        return _upgrades[(int)type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이면 올리지 않고 실패로 돌려준다.
        Upgrade upgrade = Get(type);
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 바뀐 종류의 레벨만 저장한다.
        _repository.SaveLevel(type, upgrade.Level);

        // 오른 업그레이드를 구독자에게 알린다.
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
