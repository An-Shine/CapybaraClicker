// 업그레이드를 읽기만 하는 약속, 레벨 올리기는 UpgradeManager.TryLevelUp으로만
public interface IReadOnlyUpgrade
{
    UpgradeType Type { get; }
    UpgradeSpec Spec { get; }
    int Level { get; }
    bool IsMaxLevel { get; }
    Currency Cost { get; }
    double Effect { get; }
}
