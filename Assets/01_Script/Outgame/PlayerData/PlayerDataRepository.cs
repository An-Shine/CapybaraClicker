using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Newtonsoft.Json;

// 플레이어 데이터들(재화, 업그레이드 레벨 등)을 통합 저장/로드하는 저장소
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 아직 서버에 저장하지 않은 변경이 있는지 여부
    private bool _isDirty;

    private readonly string _accessToken;

    public PlayerDataRepository(string accessToken)
    {
        _accessToken = accessToken;
    }

    public async UniTask LoadAsync()
    {
        // 서버에 저장된 플레이어 데이터 요청
        ServerResponse response = await ServerApi.GetAsync("/player", _accessToken);

        if (response.IsSuccess)
        {
            // 받은 JSON을 캐시에 저장
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
        }
        else
        {
            // 실패를 예외로 알려 재시도하게 함
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }
    }

    public async UniTask SaveAsync()
    {
        // 보내는 동안 생긴 변경을 놓치지 않도록 요청 전에 표시 해제
        _isDirty = false;

        // 캐시 전체를 JSON으로 바꿔 서버에 저장
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json, _accessToken);
        if (response.IsSuccess)
        {
            Debug.Log("서버 저장 완료!");
        }
        else
        {
            // 다음 자동 저장 때 다시 보내도록 표시 복구
            _isDirty = true;
            Debug.LogError("서버 저장 실패!");
        }
    }

    public void SaveIfDirty()
    {
        // 저장할 변경이 있을 때만 서버에 저장
        if (_isDirty)
        {
            SaveAsync().Forget();
        }
    }

    public Currency Load(CurrencyType type)
    {
        // 캐시의 잔액 반환, 없으면 0
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency balance)
    {
        // 캐시를 갱신하고 저장할 변경이 있다고 표시
        _data.currencies[balance.Type] = balance.Amount;
        _isDirty = true;

        // 젬은 자동 저장을 기다리지 않고 즉시 저장
        if (balance.Type == CurrencyType.Gem)
        {
            SaveAsync().Forget();
        }
    }

    public int LoadLevel(UpgradeType type)
    {
        // 캐시의 레벨 반환, 없으면 0
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 캐시를 갱신하고 저장할 변경이 있다고 표시
        _data.upgrades[type] = level;
        _isDirty = true;
    }
}
