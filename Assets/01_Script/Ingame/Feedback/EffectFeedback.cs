using UnityEngine;
using UnityEngine.Pool;

// 손으로 누른 자리에 Inspector로 정한 이펙트 프리팹을 풀에서 꺼내 재생하는 연출 컴포넌트.
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private PooledEffect _effectPrefab;

    [Header("풀")]
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 30;

    private ObjectPool<PooledEffect> _pool;

    private void Awake()
    {
        // 필수 프리팹 칸이 비어 있으면 시작할 때 알린다.
        if (_effectPrefab == null)
        {
            Debug.LogError("EffectFeedback: 이펙트 프리팹이 연결되지 않았다.", this);
            return;
        }

        // 이펙트를 만들고, 꺼내고, 돌려받고, 버리는 방법을 정해 풀을 만든다.
        _pool = new ObjectPool<PooledEffect>(
            CreateEffect,
            effect => effect.gameObject.SetActive(true),
            effect => effect.gameObject.SetActive(false),
            DestroyEffect,
            false,
            _defaultCapacity,
            _maxSize);
    }

    private void OnDestroy()
    {
        // 풀에 남은 이펙트를 모두 정리한다.
        _pool?.Dispose();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 오리의 자동 공격에는 이펙트를 내지 않는다.
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 풀이 없으면(프리팹이 없으면) 오류를 남기고 끝낸다.
        if (_pool == null)
        {
            Debug.LogError("EffectFeedback: 이펙트 프리팹이 없어 이펙트를 내지 못했다.", this);
            return;
        }

        // 풀에서 꺼내 누른 자리에 놓고 처음부터 재생한다. 끝나면 스스로 풀로 돌아간다.
        PooledEffect effect = _pool.Get();
        effect.transform.position = clickInfo.HitPosition;
        effect.Play();
    }

    // 풀이 이펙트를 버린다. 씬 종료로 이미 파괴된 것은 건드리지 않는다.
    private void DestroyEffect(PooledEffect effect)
    {
        if (effect != null)
        {
            Destroy(effect.gameObject);
        }
    }

    // 새 이펙트를 만들고, 재생이 끝나면 풀로 돌아오도록 이어 둔다.
    private PooledEffect CreateEffect()
    {
        // 카피바라의 움찔(ScaleFeedback)에 딸려 가지 않도록 부모 없이 만든다.
        PooledEffect effect = Instantiate(_effectPrefab);
        effect.Finished += _pool.Release;
        return effect;
    }
}
