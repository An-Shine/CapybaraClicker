using UnityEngine;
using UnityEngine.Pool;

// 맞은 자리 근처에 대미지 숫자(DamageFloater)를 풀에서 꺼내 띄우는 연출 컴포넌트.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("위치 흩뿌리기")]
    [SerializeField] private float _offsetX = 0.3f;
    [SerializeField] private float _offsetY = 0.15f;

    [Header("풀")]
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 30;

    private ObjectPool<DamageFloater> _pool;

    private void Awake()
    {
        // 필수 프리팹 칸이 비어 있으면 시작할 때 알린다.
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloater 프리팹이 연결되지 않았다.", this);
            return;
        }

        // 플로터를 만들고, 꺼내고, 돌려받고, 버리는 방법을 정해 풀을 만든다.
        _pool = new ObjectPool<DamageFloater>(
            CreateFloater,
            floater => floater.gameObject.SetActive(true),
            floater => floater.gameObject.SetActive(false),
            DestroyFloater,
            false,
            _defaultCapacity,
            _maxSize);
    }

    private void OnDestroy()
    {
        // 풀에 남은 플로터를 모두 정리한다.
        _pool?.Dispose();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 풀이 없으면(프리팹이 없으면) 오류를 남기고 끝낸다.
        if (_pool == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloater 프리팹이 없어 숫자를 띄우지 못했다.", this);
            return;
        }

        // 맞은 자리에 작은 랜덤 오프셋을 더한다.
        Vector2 offset = new Vector2(Random.Range(-_offsetX, _offsetX), Random.Range(-_offsetY, _offsetY));
        Vector2 position = clickInfo.HitPosition + offset;

        // 바뀐 위치를 담은 ClickInfo로 풀에서 꺼낸 플로터를 띄운다.
        ClickInfo shifted = new ClickInfo(clickInfo.Damage, position, clickInfo.ClickType);
        DamageFloater floater = _pool.Get();
        floater.Show(shifted);
    }

    // 풀이 플로터를 버린다. 씬 종료로 이미 파괴된 것은 건드리지 않는다.
    private void DestroyFloater(DamageFloater floater)
    {
        if (floater != null)
        {
            Destroy(floater.gameObject);
        }
    }

    // 새 플로터를 만들고, 연출이 끝나면 풀로 돌아오도록 이어 둔다.
    private DamageFloater CreateFloater()
    {
        // 카피바라의 움찔(ScaleFeedback)에 딸려 가지 않도록 부모 없이 만든다.
        DamageFloater floater = Instantiate(_damageFloaterPrefab);
        floater.Finished += _pool.Release;
        return floater;
    }
}
