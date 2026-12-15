using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerAuthService : IAuthService
{
    public async UniTask<AuthResult> LogIn(Account account)
    {
        // Todo: 내 서버를 이용한 로그인
        string json = JsonUtility.ToJson(new AccountRequest(account.Email, account.Password));
        ServerResponse response = await ServerApi.PostAsync("/auth/login", json);

        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.AccountNotFound);
        }

        if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        return new AuthResult(true, null);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // Todo: 내 서버를 이용한 로그인
        string json = JsonUtility.ToJson(new AccountRequest(account.Email, account.Password));
        ServerResponse response = await ServerApi.PostAsync("/auth/register", json);

        if (response.StatusCode == 400)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        return await LogIn(account);
    }

    public void LogOut()
    {
        return;
    }
}