// 업그레이드 레벨을 읽고 쓰는 저장소의 약속. 저장 방법은 구현이 정한다.
public interface IUpgradeRepository
{
    int LoadLevel(UpgradeType type);

    void SaveLevel(UpgradeType type, int level);
}
