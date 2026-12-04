using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 정수로 저장하고 읽는 저장소 클래스.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    public int LoadLevel(UpgradeType type)
    {
        // 저장된 레벨을 가져온다. 없으면 0이다.
        return PlayerPrefs.GetInt(GetKey(type), 0);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 레벨을 정수로 저장한다.
        PlayerPrefs.SetInt(GetKey(type), level);

        // 앱이 갑자기 꺼져도 남도록 디스크에 쓴다.
        PlayerPrefs.Save();
    }

    // 업그레이드 종류마다 다른 PlayerPrefs 키를 만드는 유일한 곳.
    private static string GetKey(UpgradeType type)
    {
        return $"Upgrade_{type}";
    }
}
