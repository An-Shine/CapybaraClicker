using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private static readonly int[] RetryDelaySeconds = { 1, 2, 3 };
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void OnAwake()
    {
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        _repository = new PlayerDataRepository();
        for (int retry = 0; ; retry++)
        {
            try
            {
                await _repository.LoadAsync();
                return;
            }
            catch (Exception e) when (retry < RetryDelaySeconds.Length)
            {
                int delay = RetryDelaySeconds[retry];
                Debug.LogWarning($"데이터 로드 실패, {delay}초 뒤 재시도 ({retry + 1}/{RetryDelaySeconds.Length}): {e.Message}");
                await UniTask.Delay(TimeSpan.FromSeconds(delay));
            }
        }
    }
}
