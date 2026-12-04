using System;

// 재화 종류와 금액을 한 값으로 묶는 불변 값 객체.
public readonly struct Currency : IEquatable<Currency>
{
    public CurrencyType Type { get; }
    public double Amount { get; }

    public Currency(CurrencyType type, double amount)
    {
        // 정의되지 않은 종류와 Count는 재화가 아니므로 막는다.
        if (!Enum.IsDefined(typeof(CurrencyType), type) || type == CurrencyType.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "유효한 재화 종류가 아니다.");
        }

        // 음수, NaN, 무한대는 금액으로 쓸 수 없다.
        if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 0 이상의 유한한 수여야 한다.");
        }

        Type = type;
        Amount = amount;
    }

    public bool IsZero => Amount == 0;

    public static Currency operator +(Currency left, Currency right)
    {
        // 같은 종류끼리만 더한다.
        EnsureSameType(left, right);
        return new Currency(left.Type, left.Amount + right.Amount);
    }

    public static Currency operator -(Currency left, Currency right)
    {
        // 같은 종류끼리만 빼고, 음수가 되면 0에서 멈춘다.
        EnsureSameType(left, right);
        return new Currency(left.Type, Math.Max(0, left.Amount - right.Amount));
    }

    public static bool operator >(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount > right.Amount;
    }

    public static bool operator <(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount < right.Amount;
    }

    public static bool operator >=(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount >= right.Amount;
    }

    public static bool operator <=(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount <= right.Amount;
    }

    public static bool operator ==(Currency left, Currency right) => left.Equals(right);

    public static bool operator !=(Currency left, Currency right) => !left.Equals(right);

    // 배율을 곱한 새 재화를 돌려준다. 음수·NaN 배율은 생성자가 막는다.
    public Currency Multiply(double multiplier) => new Currency(Type, Amount * multiplier);

    // 화면에 적는 글자는 이 형식 하나로 정한다. 예: 1.50K
    public string ToFormattedString() => Amount.ToFormattedString();

    public bool Equals(Currency other) => Type == other.Type && Amount.Equals(other.Amount);

    public override bool Equals(object obj) => obj is Currency other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(Type, Amount);

    public override string ToString() => $"{Type} {ToFormattedString()}";

    private static void EnsureSameType(Currency left, Currency right)
    {
        // 종류가 다르면 연산하지 않는다.
        if (left.Type != right.Type)
        {
            throw new InvalidOperationException($"재화 종류가 다르다: {left.Type}, {right.Type}");
        }
    }
}
