using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 종류별 재화 잔액을 배열 하나에 들고 더하기와 빼기를 맡는 싱글톤 클래스
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    private ICurrencyRepository _repository;

    // 재화가 바뀔 때마다 바뀐 뒤의 잔액을 담아 한 번 호출되는 이벤트
    public event Action<Currency> OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 로그인한 이메일이 없으면 경고를 남기고 로그인 씬을 염
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 연다.");
            SceneManager.LoadScene("LoginScene");
            return;
        }

        // 로그인한 이메일로 잔액을 저장하고 불러올 저장소를 만듦
        _repository = new PlayerPrefsCurrencyRepository(AccountManager.Instance.Email);

        // 저장된 잔액을 배열에 채움
        LoadBalances();
    }

    private void LoadBalances()
    {
        // 재화 종류마다 저장소에서 잔액을 불러옴
        for (int i = 0; i < _balances.Length; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public Currency Get(CurrencyType type)
    {
        // 해당 종류의 잔액을 돌려줌
        return _balances[(int)type];
    }

    public void Add(Currency amount)
    {
        // 0이면 아무것도 하지 않음
        if (amount.IsZero)
        {
            return;
        }

        // 해당 종류의 잔액을 더함
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 종류의 잔액만 저장
        _repository.Save(_balances[index]);

        // 바뀐 뒤의 잔액을 구독자에게 알림
        OnCurrencyChanged?.Invoke(_balances[index]);
    }

    public bool TrySpend(Currency amount)
    {
        // 0이거나 잔액이 모자라면 빼지 않고 실패로 돌려줌
        int index = (int)amount.Type;
        if (amount.IsZero || _balances[index] < amount)
        {
            return false;
        }

        // 해당 종류의 잔액을 뺌
        _balances[index] -= amount;

        // 바뀐 종류의 잔액만 저장
        _repository.Save(_balances[index]);

        // 바뀐 뒤의 잔액을 구독자에게 알림
        OnCurrencyChanged?.Invoke(_balances[index]);

        return true;
    }
}
