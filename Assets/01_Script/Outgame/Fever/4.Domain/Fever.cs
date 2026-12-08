using System;

// 피버 게이지와 피버 상태를 가진 엔티티
public class Fever : IReadOnlyFever
{
    private readonly int _clicksToFever;
    private readonly float _damageMultiplier;
    private int _charge;
    private bool _isActive;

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
        _damageMultiplier = damageMultiplier;
    }

    public int Charge => _charge;

    public float ChargeRatio => (float)_charge / _clicksToFever;

    public bool IsActive => _isActive;

    // 피버 중이면 배율, 아니면 1
    public float DamageMultiplier => _isActive ? _damageMultiplier : 1f;

    public bool AddClick()
    {
        // 피버 중에는 채우지 않음
        if (_isActive)
        {
            return false;
        }

        // 한 칸 채움
        _charge++;

        // 클릭 수에 닿으면 피버를 켜고 게이지 비움
        if (_charge >= _clicksToFever)
        {
            _isActive = true;
            _charge = 0;
        }

        return true;
    }
}
