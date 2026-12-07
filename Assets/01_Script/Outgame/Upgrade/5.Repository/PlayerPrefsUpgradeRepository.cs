using UnityEngine;

// 업그레이드 레벨을 계정(이메일)별로 PlayerPrefs에 정수로 저장하고 읽는 저장소 클래스
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private readonly string _email;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 모든 키 앞에 붙일 이메일을 들고 있음
        _email = email;
    }

    public int LoadLevel(UpgradeType type)
    {
        // 저장된 레벨을 가져옴, 없으면 0임
        return PlayerPrefs.GetInt(GetKey(type), 0);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 레벨을 정수로 저장
        PlayerPrefs.SetInt(GetKey(type), level);

        // 앱이 갑자기 꺼져도 남도록 디스크에 씀
        PlayerPrefs.Save();
    }

    // 계정과 업그레이드 종류마다 다른 PlayerPrefs 키를 만드는 유일한 곳
    private string GetKey(UpgradeType type)
    {
        return $"{_email}_Upgrade_{type}";
    }
}
