using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 통합 저장소를 들고 로그인 뒤 플레이어 데이터를 불러오는 싱글톤 클래스
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 재시도 전에 기다릴 시간(초), 칸 수가 곧 재시도 횟수
    private static readonly int[] RetryDelaySeconds = { 1, 2, 3 };

    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void OnAwake()
    {
        // 씬이 바뀌어도 남도록 루트로 꺼내 파괴 방지
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        // 재화와 업그레이드가 함께 쓸 저장소 생성
        _repository = new PlayerDataRepository();

        // 성공하거나 재시도를 다 쓸 때까지 반복
        for (int retry = 0; ; retry++)
        {
            try
            {
                await _repository.LoadAsync();
                return;
            }
            catch (Exception e) when (retry < RetryDelaySeconds.Length)
            {
                // 횟수에 맞는 시간만큼 기다린 뒤 다시 시도, 마지막 실패는 호출한 쪽으로 전달
                int delay = RetryDelaySeconds[retry];
                Debug.LogWarning($"데이터 로드 실패, {delay}초 뒤 재시도 ({retry + 1}/{RetryDelaySeconds.Length}): {e.Message}");
                await UniTask.Delay(TimeSpan.FromSeconds(delay));
            }
        }
    }
}
