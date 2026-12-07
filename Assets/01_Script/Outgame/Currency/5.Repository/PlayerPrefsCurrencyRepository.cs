using System.Globalization;
using UnityEngine;

// 재화 잔액을 계정(이메일)별로 PlayerPrefs에 문자열로 저장하고 읽는 저장소 클래스
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private readonly string _email;

    public PlayerPrefsCurrencyRepository(string email)
    {
        // 모든 키 앞에 붙일 이메일을 들고 있음
        _email = email;
    }

    public Currency Load(CurrencyType type)
    {
        // 저장된 문자열을 가져옴, 없으면 빈 문자열임
        string saved = PlayerPrefs.GetString(GetKey(type), string.Empty);

        // 숫자로 읽히고 Currency로 만들 수 있는 값이면 그 값을 돌려줌
        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)
            && double.IsFinite(amount) && amount >= 0)
        {
            return new Currency(type, amount);
        }

        // 아니면 그 종류의 0을 돌려줌
        return new Currency(type, 0);
    }

    public void Save(Currency balance)
    {
        // 문화권에 상관없이 같은 형식의 문자열로 바꿔 저장
        PlayerPrefs.SetString(GetKey(balance.Type), balance.Amount.ToString("R", CultureInfo.InvariantCulture));

        // 앱이 갑자기 꺼져도 남도록 디스크에 씀
        PlayerPrefs.Save();
    }

    // 계정과 재화 종류마다 다른 PlayerPrefs 키를 만드는 유일한 곳
    private string GetKey(CurrencyType type)
    {
        return $"{_email}_Currency_{type}";
    }
}
