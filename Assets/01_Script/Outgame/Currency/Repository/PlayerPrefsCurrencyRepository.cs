using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하고 읽는 저장소 클래스.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    public Currency Load(CurrencyType type)
    {
        // 저장된 문자열을 가져온다. 없으면 빈 문자열이다.
        string saved = PlayerPrefs.GetString(GetKey(type), string.Empty);

        // 숫자로 읽히고 Currency로 만들 수 있는 값이면 그 값을 돌려준다.
        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)
            && double.IsFinite(amount) && amount >= 0)
        {
            return new Currency(type, amount);
        }

        // 아니면 그 종류의 0을 돌려준다.
        return new Currency(type, 0);
    }

    public void Save(Currency balance)
    {
        // 문화권에 상관없이 같은 형식의 문자열로 바꿔 저장한다.
        PlayerPrefs.SetString(GetKey(balance.Type), balance.Amount.ToString("R", CultureInfo.InvariantCulture));

        // 앱이 갑자기 꺼져도 남도록 디스크에 쓴다.
        PlayerPrefs.Save();
    }

    // 재화 종류마다 다른 PlayerPrefs 키를 만드는 유일한 곳.
    private static string GetKey(CurrencyType type)
    {
        return $"Currency_{type}";
    }
}
