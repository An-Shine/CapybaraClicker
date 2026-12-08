using System;
using UnityEngine;

// 피버 표와 피버 상태를 들고, 상태가 바뀌면 알리는 싱글톤 클래스
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecTableSO _specTable;

    private Fever _fever;

    // 피버 상태가 바뀔 때마다 한 번 호출되는 이벤트
    public event Action<IReadOnlyFever> OnFeverChanged;

    public IReadOnlyFever Fever => _fever;

    // 피버 중이면 배율, 아니면 1
    public float DamageMultiplier => _fever.DamageMultiplier;

    public void AddClick()
    {
        // 상태가 바뀌었을 때만 알림
        if (_fever.AddClick())
        {
            OnFeverChanged?.Invoke(_fever);
        }
    }

    private void Update()
    {
        // 게임 시간으로 피버를 줄이고 바뀐 상태를 알림
        if (_fever.Tick(Time.deltaTime))
        {
            OnFeverChanged?.Invoke(_fever);
        }
    }

    protected override void OnAwake()
    {
        // 표가 없으면 시작할 수 없음
        if (_specTable == null)
        {
            throw new InvalidOperationException("FeverSpecTableSO가 연결되지 않았다.");
        }

        // 표가 틀리면 무엇이 틀렸는지 예외로 알림
        if (!_specTable.TryValidate(out string error))
        {
            throw new InvalidOperationException($"피버 표가 틀렸다. {error}");
        }

        // 표 값으로 피버 만들기
        _fever = new Fever(_specTable.ClicksToFever, _specTable.Duration, _specTable.DamageMultiplier);
    }
}
