using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerAuthService : IAuthService
{
    public async UniTask<AuthResult> LogIn(Account account)
    {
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

        LoginResponse login = JsonUtility.FromJson<LoginResponse>(response.Body);
        if (login == null || string.IsNullOrEmpty(login.email) || string.IsNullOrEmpty(login.access_token))
        {
            return new AuthResult(false, null);
        }
        return new AuthResult(true, null, login.email, login.access_token);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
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
        LoginResponse login = JsonUtility.FromJson<LoginResponse>(response.Body);

        return await LogIn(account);
    }

    public void LogOut()
    {
        return;
    }
}