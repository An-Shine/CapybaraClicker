using UnityEngine;

// 손으로 누른 자리에 Inspector로 정한 이펙트 프리팹을 생성하는 연출 컴포넌트.
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private GameObject _effectPrefab;

    private void Awake()
    {
        // 필수 프리팹 칸이 비어 있으면 시작할 때 알린다.
        if (_effectPrefab == null)
        {
            Debug.LogError("EffectFeedback: 이펙트 프리팹이 연결되지 않았다.", this);
        }
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 오리의 자동 공격에는 이펙트를 내지 않는다.
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 프리팹이 없으면 오류를 남기고 끝낸다.
        if (_effectPrefab == null)
        {
            Debug.LogError("EffectFeedback: 이펙트 프리팹이 없어 이펙트를 내지 못했다.", this);
            return;
        }

        // 누른 자리에 이펙트를 만든다. 사라지는 일은 프리팹이 맡는다.
        Instantiate(_effectPrefab, clickInfo.HitPosition, Quaternion.identity);
    }
}
