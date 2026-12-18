using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using System.Collections.Generic;

// 통합 저장소를 들고 플레이어 데이터 로드와 자동 저장을 맡는 싱글톤 클래스
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 재시도 전에 기다릴 시간(초), 칸 수가 곧 재시도 횟수
    private static readonly int[] RetryDelaySeconds = { 1, 2, 3 };

    // 자동 저장 간격(초)
    private const float AutoSaveInterval = 3f;

    private PlayerDataRepository _repository;
    private IUpgradeSpecRepository _upgradeSpecRepository;
    private IReadOnlyList<UpgradeSpec> _upgradeSpecs;

    // 마지막 자동 저장 확인 뒤 흐른 시간
    private float _elapsed;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;
    public IReadOnlyList<UpgradeSpec> UpgradeSpecs => _upgradeSpecs;

    protected override void OnAwake()
    {
        // 씬이 바뀌어도 남도록 루트로 꺼내 파괴 방지
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        // 업그레이드 기획 값 표를 받을 저장소 생성
        _upgradeSpecRepository = new ServerUpgradeSpecRepository();
    }

    private void Update()
    {
        // 로그인 전이라 저장소가 없으면 아무것도 하지 않음
        if (_repository == null)
        {
            return;
        }

        // 흐른 시간을 모으고 간격에 닿지 않았으면 끝냄
        _elapsed += Time.unscaledDeltaTime;
        if (_elapsed < AutoSaveInterval)
        {
            return;
        }

        // 시간을 0으로 돌리고 바뀐 데이터가 있으면 저장
        _elapsed = 0f;
        _repository.SaveIfDirty();
    }

    private void OnApplicationPause(bool isPaused)
    {
        // 게임이 백그라운드로 갈 때 아직 저장하지 않은 변경 저장
        if (isPaused)
        {
            _repository?.SaveIfDirty();
        }
    }

    private void OnApplicationQuit()
    {
        // 게임이 꺼질 때 아직 저장하지 않은 변경 저장
        _repository?.SaveIfDirty();
    }

    public async UniTask LoadAsync()
    {
        // 재화와 업그레이드가 함께 쓸 저장소 생성
        _repository = new PlayerDataRepository(AccountManager.Instance.AccessToken);

        // 성공하거나 재시도를 다 쓸 때까지 반복
        for (int retry = 0; ; retry++)
        {
            try
            {
                await _repository.LoadAsync();

                // 게임 씬이 열리기 전에 업그레이드 표도 받아 둠
                _upgradeSpecs = await _upgradeSpecRepository.LoadAsync();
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
