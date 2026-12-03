using System;
using UnityEngine;

// 파티클 재생이 끝나면 풀이 거둬 가도록 알리는 이펙트 컴포넌트. 루트 ParticleSystem의 Stop Action은 Callback이어야 한다.
[RequireComponent(typeof(ParticleSystem))]
public class PooledEffect : MonoBehaviour
{
    private ParticleSystem _particleSystem;

    // 재생이 끝났을 때 호출되는 이벤트. 풀이 구독해 이 이펙트를 되돌려 받는다.
    public event Action<PooledEffect> Finished;

    private void Awake()
    {
        // 루트 ParticleSystem을 찾아 둔다.
        _particleSystem = GetComponent<ParticleSystem>();
    }

    // 지금 자리에서 처음부터 다시 재생한다.
    public void Play()
    {
        _particleSystem.Clear(true);
        _particleSystem.Play(true);
    }

    private void OnParticleSystemStopped()
    {
        // 재생이 끝났음을 풀에 알린다.
        Finished?.Invoke(this);
    }
}
