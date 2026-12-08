using System;

// 피버 게이지와 피버 상태를 가진 엔티티
public class Fever : IReadOnlyFever
{
    private readonly int _clicksToFever;
    private int _charge;

    public Fever(int clicksToFever, float duration, float damageMultiplier)
    {
        // 생성 값 검사
        if (clicksToFever <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clicksToFever), clicksToFever, "클릭 수는 1 이상이어야 한다.");
        }

        if (!float.IsFinite(duration) || duration <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), duration, "피버 시간은 0보다 큰 유한한 값이어야 한다.");
        }

        if (!float.IsFinite(damageMultiplier) || damageMultiplier <= 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(damageMultiplier), damageMultiplier, "배율은 1보다 큰 유한한 값이어야 한다.");
        }

        _clicksToFever = clicksToFever;
    }

    public int Charge => _charge;

    public float ChargeRatio => (float)_charge / _clicksToFever;

    // 이슈 2에서 피버 발동을 더할 때까지 항상 꺼짐
    public bool IsActive => false;

    public bool AddClick()
    {
        // 꽉 찬 게이지는 그대로 둠
        if (_charge >= _clicksToFever)
        {
            return false;
        }

        // 한 칸 채움
        _charge++;
        return true;
    }
}
