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

    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player");

        if (response.IsSuccess)
        {
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
        }
        else
        {
            // 실패한다면
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }
    }

    public async UniTask SaveAsync()
    {
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json);
        if (response.IsSuccess)
        {
            Debug.Log("서버 저장 완료!");
        }
        else
        {
            Debug.LogError("서버 저장 실패!");
        }
    }

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency balance)
    {
        Debug.Log("저장");
        _data.currencies[balance.Type] = balance.Amount;

        SaveAsync().Forget();
    }

    public int LoadLevel(UpgradeType type)
    {
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        Debug.Log("저장");
        _data.upgrades[type] = level;

        SaveAsync().Forget();
    }
}
