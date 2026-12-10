// 검사, 칸 뽑기, 횟수 기록, 재화 지급 순서로 룰렛을 한 번 돌리는 유스케이스
public class SpinRouletteUseCase
{
    private readonly IRandomProvider _randomProvider;

    public SpinRouletteUseCase(IRandomProvider randomProvider)
    {
        _randomProvider = randomProvider;
    }

    public bool Execute(out int slotIndex)
    {
        // 돌릴 수 없으면 실패
        slotIndex = -1;
        RouletteManager manager = RouletteManager.Instance;
        if (!manager.CanSpin())
        {
            return false;
        }

        // 기록 전에 뽑을 칸 정하기
        int picked = RouletteSlotPicker.Pick(manager.Slots, _randomProvider.NextDouble());

        // 기록 먼저 갱신, 중복 지급 방지
        if (!manager.TrySpin())
        {
            return false;
        }

        // 재화 지급
        RouletteSlot slot = manager.Slots[picked];
        CurrencyManager.Instance.Add(new Currency(slot.CurrencyType, slot.Amount));
        slotIndex = picked;
        return true;
    }
}
