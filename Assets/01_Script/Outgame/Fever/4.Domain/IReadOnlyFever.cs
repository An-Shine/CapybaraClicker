// 피버 상태를 읽기만 하는 인터페이스
public interface IReadOnlyFever
{
    int Charge { get; }
    float ChargeRatio { get; }
    bool IsActive { get; }
    float DamageMultiplier { get; }
    float RemainingRatio { get; }
}
